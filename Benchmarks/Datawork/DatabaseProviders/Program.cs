using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text.Json;
using Monsajem_Incs.Database;
using Monsajem_Incs.Database.Base;
using Monsajem_Incs.Database.CDN;
using Monsajem_Incs.Database.DirectoryTable;
using Monsajem_Incs.Database.Register;
using Monsajem_Incs.Database.Stream;

internal static class Program
{
    private const string InitialPayload = "Incs database benchmark payload 000000000000000000000000";
    private const string UpdatedPayload = "Incs database benchmark updated payload 000000000000000000";
    private const int MaximumSamples = 100;
    private const int MinimumWindow = 20;
    private const int WarmupRecords = 16;

    private static int Main(string[] args)
    {
        var provider = GetOption(args, "--provider");
        var operation = GetOption(args, "--operation");
        var countText = GetOption(args, "--count");
        var output = GetOption(args, "--output");

        if (!int.TryParse(countText, out var count) || count <= 0)
        {
            Console.Error.WriteLine("--count must be a positive integer.");
            return 2;
        }

        if (!IsValidOperation(operation))
        {
            Console.Error.WriteLine("--operation must be one of: insert, read, update, delete.");
            return 2;
        }

        var result = new BenchmarkResult
        {
            Provider = provider,
            Operation = operation,
            RecordCount = count,
            RequestedSamples = MaximumSamples,
            WindowSize = MinimumWindow,
            StartedUtc = DateTimeOffset.UtcNow,
            OperatingSystem = RuntimeInformation.OSDescription,
            Runtime = RuntimeInformation.FrameworkDescription,
            ProcessorCount = Environment.ProcessorCount,
            Machine = Environment.MachineName,
            Commit = Environment.GetEnvironmentVariable("GITHUB_SHA") ?? "local"
        };

        SaveResult(output, result);

        try
        {
            RunBenchmark(result, output);
            result.Status = "Passed";
        }
        catch (Exception exception)
        {
            result.Status = "Failed";
            result.Error = exception.ToString();
            Console.Error.WriteLine(exception);
        }
        finally
        {
            result.CompletedUtc = DateTimeOffset.UtcNow;
            SaveResult(output, result);
        }

        Console.WriteLine(
            $"{result.Provider} / {result.Operation} / {result.RecordCount:N0} | " +
            $"{result.Status} | samples {result.SampleCount} | " +
            $"best of last {result.SelectedSampleCount}: {result.MinimumMilliseconds:N2} ms");

        return result.Status == "Passed" ? 0 : 1;
    }

    private static string GetOption(string[] args, string name)
    {
        var index = Array.IndexOf(args, name);
        if (index < 0 || index + 1 >= args.Length)
            throw new ArgumentException($"Missing required option: {name}");
        return args[index + 1];
    }

    private static bool IsValidOperation(string operation) =>
        operation is "insert" or "read" or "update" or "delete";

    private static void RunBenchmark(BenchmarkResult result, string output)
    {
        ValidateProvider(result.Provider);

        var root = Path.Combine(
            Path.GetTempPath(),
            "Monsajem-Incs-DatabaseBenchmarks",
            Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);

        WarmUp(result.Provider, result.Operation, Path.Combine(root, "warmup"));
        SaveResult(output, result);

        for (var sampleIndex = 0; sampleIndex < MaximumSamples; sampleIndex++)
        {
            var sampleRoot = Path.Combine(root, $"sample-{sampleIndex:D3}");
            Directory.CreateDirectory(sampleRoot);

            try
            {
                using var lease = CreateTable(result.Provider, sampleRoot);
                var table = lease.Table;

                // For read/update/delete, prepare a fresh identical dataset for each
                // sample. Preparation is tracked separately and is not part of the
                // operation timing.
                if (result.Operation != "insert")
                {
                    var preparation = Stopwatch.StartNew();
                    InsertRecords(table, result.RecordCount);
                    preparation.Stop();
                    result.PreparationMillisecondsTotal += preparation.Elapsed.TotalMilliseconds;
                }

                var elapsed = MeasureOperation(result.Operation, table, result.RecordCount);

                switch (result.Operation)
                {
                    case "insert":
                    {
                        var last = table.GetItem(result.RecordCount - 1).Value;
                        if (last.Id != result.RecordCount - 1 || last.Payload != InitialPayload)
                            throw new InvalidOperationException("Insert verification failed.");
                        break;
                    }
                    case "update":
                    {
                        var last = table.GetItem(result.RecordCount - 1).Value;
                        if (last.Id != result.RecordCount - 1 || last.Payload != UpdatedPayload)
                            throw new InvalidOperationException("Update verification failed.");
                        break;
                    }
                    case "delete":
                        if (table.KeysInfo.Keys.Length != 0)
                            throw new InvalidOperationException("Delete verification failed: table is not empty.");
                        break;
                }

                result.SamplesMilliseconds.Add(elapsed);
                result.SampleCount = result.SamplesMilliseconds.Count;
                UpdateSummary(result);
                result.CompletedUtc = DateTimeOffset.UtcNow;
                SaveResult(output, result);
            }
            finally
            {
                // KeyValue.DirBased saves its key index from a background loop.
                // Keep its temporary directory alive until this isolated process exits.
                if (result.Provider != "keyvalue-dirbased")
                    TryDeleteDirectory(sampleRoot);
            }
        }
    }

    private static void WarmUp(string provider, string operation, string root)
    {
        Directory.CreateDirectory(root);
        try
        {
            using var lease = CreateTable(provider, root);
            var table = lease.Table;

            if (operation != "insert")
                InsertRecords(table, WarmupRecords);

            _ = MeasureOperation(operation, table, WarmupRecords);
        }
        finally
        {
            // KeyValue.DirBased owns a periodic background save loop; deleting this
            // directory here can race with its final index write.
            if (provider != "keyvalue-dirbased")
                TryDeleteDirectory(root);
        }
    }

    private static double MeasureOperation(string operation, Table<BenchmarkRecord, int> table, int count)
    {
        var stopwatch = Stopwatch.StartNew();

        switch (operation)
        {
            case "insert":
                InsertRecords(table, count);
                break;
            case "read":
                _ = ReadAndVerifyRecords(table, count);
                break;
            case "update":
                UpdateRecords(table, count);
                break;
            case "delete":
                DeleteRecords(table, count);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(operation), operation, "Unknown operation.");
        }

        stopwatch.Stop();
        return stopwatch.Elapsed.TotalMilliseconds;
    }

    private static void InsertRecords(Table<BenchmarkRecord, int> table, int count)
    {
        for (var key = 0; key < count; key++)
        {
            var currentKey = key;
            table.Insert(value =>
            {
                value.Id = currentKey;
                value.Payload = InitialPayload;
            });
        }
    }

    private static long ReadAndVerifyRecords(Table<BenchmarkRecord, int> table, int count)
    {
        long checksum = 0;

        for (var key = 0; key < count; key++)
        {
            var value = table.GetItem(key).Value;
            if (value.Id != key || value.Payload != InitialPayload)
                throw new InvalidOperationException($"Read verification failed for key {key}.");

            checksum += value.Id;
        }

        return checksum;
    }

    private static void UpdateRecords(Table<BenchmarkRecord, int> table, int count)
    {
        for (var key = 0; key < count; key++)
            table.Update(key, value => value.Payload = UpdatedPayload);
    }

    private static void DeleteRecords(Table<BenchmarkRecord, int> table, int count)
    {
        // Descending deletes avoid unnecessary shifting in array-backed providers.
        for (var key = count - 1; key >= 0; key--)
            table.Delete(key);
    }

    private static void UpdateSummary(BenchmarkResult result)
    {
        var selected = result.SamplesMilliseconds
            .TakeLast(result.WindowSize)
            .ToArray();

        result.SelectedSampleCount = selected.Length;
        result.MinimumMilliseconds = selected.Min();
        result.MedianMilliseconds = Median(selected);
        result.OperationsPerSecond = OperationsPerSecond(result.RecordCount, result.MinimumMilliseconds);
    }

    private static double Median(double[] values)
    {
        var ordered = values.OrderBy(value => value).ToArray();
        var middle = ordered.Length / 2;

        return ordered.Length % 2 == 0
            ? (ordered[middle - 1] + ordered[middle]) / 2d
            : ordered[middle];
    }

    private static double OperationsPerSecond(int operations, double milliseconds)
    {
        var seconds = milliseconds / 1000d;
        return seconds <= 0 ? 0 : operations / seconds;
    }

    private static ProviderLease CreateTable(string provider, string root)
    {
        Directory.CreateDirectory(root);

        if (provider == "cdn-table")
        {
            // A fresh in-memory register per sample prevents CDN samples accumulating
            // old records and distorting memory usage.
            DataRegister.Register = new MemoryRegister<object>();
            DataRegister.AutoSave = true;
        }
        var uniqueName = $"{provider}-{Guid.NewGuid():N}";
        var storagePath = Path.Combine(root, uniqueName);
        Func<BenchmarkRecord, int> getKey = value => value.Id;

        switch (provider)
        {
            case "array-table":
                return new ProviderLease(new ArrayTable<BenchmarkRecord, int>(getKey, IsUpdateAble: false));
            case "directory-table":
                Directory.CreateDirectory(storagePath);
                return new ProviderLease(new DirectoryTable<BenchmarkRecord, int>(storagePath, getKey, IsUpdateAble: false));
            case "keyvalue-dirbased":
                return new ProviderLease(new Monsajem_Incs.Database.KeyValue.DirBased.Table<BenchmarkRecord, int>(storagePath, getKey, IsUpdatAble: false));
            case "stream-table":
            {
                var stream = new FileStream(
                    Path.Combine(root, uniqueName + ".stream"),
                    FileMode.Create,
                    FileAccess.ReadWrite,
                    FileShare.None);
                var table = new StreamTable<BenchmarkRecord, int>(uniqueName, stream, getKey, IsUpdateAble: false);
                return new ProviderLease(table, stream);
            }
            case "cdn-table":
                return new ProviderLease(new CDNTable<BenchmarkRecord, int>(uniqueName, getKey));
            default:
                throw new ArgumentOutOfRangeException(nameof(provider), provider, "Unknown provider.");
        }
    }

    private static void ValidateProvider(string provider)
    {
        string[] allowed = ["array-table", "directory-table", "keyvalue-dirbased", "stream-table", "cdn-table"];
        if (!allowed.Contains(provider, StringComparer.Ordinal))
            throw new ArgumentException($"Unknown provider '{provider}'.");
    }

    private static void SaveResult(string output, BenchmarkResult result)
    {
        var fullOutputPath = Path.GetFullPath(output);
        Directory.CreateDirectory(Path.GetDirectoryName(fullOutputPath)!);
        var temporaryPath = fullOutputPath + ".tmp";
        File.WriteAllText(
            temporaryPath,
            JsonSerializer.Serialize(result, new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            }));
        File.Move(temporaryPath, fullOutputPath, overwrite: true);
    }

    private static void TryDeleteDirectory(string path)
    {
        try
        {
            if (Directory.Exists(path))
                Directory.Delete(path, recursive: true);
        }
        catch
        {
            // Cleanup is intentionally best-effort and is not part of a timed operation.
        }
    }

    private sealed class ProviderLease : IDisposable
    {
        private readonly IDisposable? owner;

        public ProviderLease(Table<BenchmarkRecord, int> table, IDisposable? owner = null)
        {
            Table = table;
            this.owner = owner;
        }

        public Table<BenchmarkRecord, int> Table { get; }

        public void Dispose()
        {
            if (Table is IDisposable tableDisposable)
                tableDisposable.Dispose();

            if (owner is not null && !ReferenceEquals(owner, Table))
                owner.Dispose();
        }
    }

    private sealed class BenchmarkRecord
    {
        public int Id;
        public string Payload;
    }
}

internal sealed class BenchmarkResult
{
    public string Provider { get; set; } = "";
    public string Operation { get; set; } = "";
    public int RecordCount { get; set; }
    public string Status { get; set; } = "Running";
    public DateTimeOffset StartedUtc { get; set; }
    public DateTimeOffset CompletedUtc { get; set; }
    public string OperatingSystem { get; set; } = "";
    public string Runtime { get; set; } = "";
    public string Machine { get; set; } = "";
    public int ProcessorCount { get; set; }
    public string Commit { get; set; } = "";
    public int RequestedSamples { get; set; }
    public int WindowSize { get; set; }
    public int SampleCount { get; set; }
    public int SelectedSampleCount { get; set; }
    public List<double> SamplesMilliseconds { get; set; } = [];
    public double MinimumMilliseconds { get; set; }
    public double MedianMilliseconds { get; set; }
    public double OperationsPerSecond { get; set; }
    public double PreparationMillisecondsTotal { get; set; }
    public string? Error { get; set; }
}
