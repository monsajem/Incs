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
    private const int TailWindowSize = 20;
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
            WindowSize = TailWindowSize,
            StartedUtc = DateTimeOffset.UtcNow,
            OperatingSystem = RuntimeInformation.OSDescription,
            Runtime = RuntimeInformation.FrameworkDescription,
            ProcessorCount = Environment.ProcessorCount,
            CpuName = Environment.GetEnvironmentVariable("DB_BENCH_CPU")
                      ?? Environment.GetEnvironmentVariable("PROCESSOR_IDENTIFIER")
                      ?? "Not captured",
            RamGb = Environment.GetEnvironmentVariable("DB_BENCH_RAM_GB") ?? "Not captured",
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
            $"{result.Provider} / {result.RecordCount:N0} / {result.Operation} | " +
            $"{result.Status} | n={result.SampleCount} | " +
            $"best-tail={result.BestTailMilliseconds:N2} ms | " +
            $"mean={result.MeanMilliseconds:N2} ms | " +
            $"allocated={result.MeanAllocatedBytes / 1024d:N2} KB");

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

        try
        {
            WarmUp(result.Provider, result.Operation, Path.Combine(root, "warmup"));
            SaveResult(output, result);

            using (var lease = CreateTable(result.Provider, Path.Combine(root, "measured")))
            {
                var table = lease.Table;
                var count = result.RecordCount;

                if (result.Operation is "read" or "update" or "delete")
                    AddPreparationTime(result, () => InsertRecords(table, count));

                for (var sampleIndex = 0; sampleIndex < MaximumSamples; sampleIndex++)
                {
                    if (result.Operation == "delete" && sampleIndex > 0)
                        AddPreparationTime(result, () => InsertRecords(table, count));

                    var measurement = MeasureOperation(result.Operation, table, count);

                    VerifyAfterSample(result.Operation, table, count);

                    result.SamplesMilliseconds.Add(measurement.ElapsedMilliseconds);
                    result.SamplesAllocatedBytes.Add(measurement.AllocatedBytes);
                    result.SamplesGen0.Add(measurement.Gen0Collections);
                    result.SamplesGen1.Add(measurement.Gen1Collections);
                    result.SamplesGen2.Add(measurement.Gen2Collections);
                    result.SampleCount = result.SamplesMilliseconds.Count;

                    UpdateSummary(result);
                    result.CompletedUtc = DateTimeOffset.UtcNow;
                    SaveResult(output, result);

                    // Restore the exact initial state outside the timed section.
                    if (result.Operation == "insert")
                        AddPreparationTime(result, () => DeleteRecords(table, count));
                    else if (result.Operation == "update")
                        AddPreparationTime(result, () => RestoreRecords(table, count));
                }
            }
        }
        finally
        {
            // KeyValue.DirBased has an internal periodic index-save loop.
            // Let its final save cycle finish before removing this test's files.
            if (result.Provider == "keyvalue-dirbased")
                Thread.Sleep(1100);

            TryDeleteDirectory(root);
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
            if (provider == "keyvalue-dirbased")
                Thread.Sleep(1100);

            TryDeleteDirectory(root);
        }
    }

    private static void AddPreparationTime(BenchmarkResult result, Action action)
    {
        var stopwatch = Stopwatch.StartNew();
        action();
        stopwatch.Stop();
        result.PreparationMillisecondsTotal += stopwatch.Elapsed.TotalMilliseconds;
    }

    private static BenchmarkSample MeasureOperation(
        string operation,
        Table<BenchmarkRecord, int> table,
        int count)
    {
        // Allocate the timer and read counters before the measured interval.
        var stopwatch = new Stopwatch();
        var allocatedBefore = GC.GetAllocatedBytesForCurrentThread();
        var gen0Before = GC.CollectionCount(0);
        var gen1Before = GC.CollectionCount(1);
        var gen2Before = GC.CollectionCount(2);
        stopwatch.Start();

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

        return new BenchmarkSample
        {
            ElapsedMilliseconds = stopwatch.Elapsed.TotalMilliseconds,
            AllocatedBytes = GC.GetAllocatedBytesForCurrentThread() - allocatedBefore,
            Gen0Collections = GC.CollectionCount(0) - gen0Before,
            Gen1Collections = GC.CollectionCount(1) - gen1Before,
            Gen2Collections = GC.CollectionCount(2) - gen2Before
        };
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

    private static void RestoreRecords(Table<BenchmarkRecord, int> table, int count)
    {
        for (var key = 0; key < count; key++)
            table.Update(key, value => value.Payload = InitialPayload);
    }

    private static void DeleteRecords(Table<BenchmarkRecord, int> table, int count)
    {
        // Descending deletes avoid unnecessary shifting in array-backed providers.
        for (var key = count - 1; key >= 0; key--)
            table.Delete(key);
    }

    private static void VerifyAfterSample(
        string operation,
        Table<BenchmarkRecord, int> table,
        int count)
    {
        switch (operation)
        {
            case "insert":
            {
                var last = table.GetItem(count - 1).Value;
                if (last.Id != count - 1 || last.Payload != InitialPayload)
                    throw new InvalidOperationException("Insert verification failed.");
                break;
            }
            case "update":
            {
                var last = table.GetItem(count - 1).Value;
                if (last.Id != count - 1 || last.Payload != UpdatedPayload)
                    throw new InvalidOperationException("Update verification failed.");
                break;
            }
            case "delete":
                if (table.KeysInfo.Keys.Length != 0)
                    throw new InvalidOperationException("Delete verification failed: table is not empty.");
                break;
        }
    }

    private static void UpdateSummary(BenchmarkResult result)
    {
        var all = result.SamplesMilliseconds.ToArray();
        var tail = all.TakeLast(result.WindowSize).ToArray();

        result.SelectedSampleCount = tail.Length;
        result.BestTailMilliseconds = tail.Length == 0 ? 0 : tail.Min();
        result.MeanMilliseconds = all.Length == 0 ? 0 : all.Average();
        result.MedianMilliseconds = all.Length == 0 ? 0 : Median(all);
        result.StandardDeviationMilliseconds = StandardDeviation(all);
        result.Error95Milliseconds = all.Length < 2
            ? 0
            : 1.96 * result.StandardDeviationMilliseconds / Math.Sqrt(all.Length);

        result.MeanAllocatedBytes = Average(result.SamplesAllocatedBytes);
        result.MeanGen0 = Average(result.SamplesGen0);
        result.MeanGen1 = Average(result.SamplesGen1);
        result.MeanGen2 = Average(result.SamplesGen2);
        result.OperationsPerSecond = OperationsPerSecond(result.RecordCount, result.BestTailMilliseconds);
    }

    private static double Average(List<long> values) =>
        values.Count == 0 ? 0 : values.Average(value => (double)value);

    private static double Average(List<int> values) =>
        values.Count == 0 ? 0 : values.Average(value => (double)value);

    private static double Median(double[] values)
    {
        var ordered = values.OrderBy(value => value).ToArray();
        var middle = ordered.Length / 2;

        return ordered.Length % 2 == 0
            ? (ordered[middle - 1] + ordered[middle]) / 2d
            : ordered[middle];
    }

    private static double StandardDeviation(double[] values)
    {
        if (values.Length < 2)
            return 0;

        var mean = values.Average();
        var sumSquares = values.Sum(value => (value - mean) * (value - mean));
        return Math.Sqrt(sumSquares / (values.Length - 1));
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
            // One fresh register for each independent provider/count/operation test.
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

internal sealed class BenchmarkSample
{
    public double ElapsedMilliseconds { get; set; }
    public long AllocatedBytes { get; set; }
    public int Gen0Collections { get; set; }
    public int Gen1Collections { get; set; }
    public int Gen2Collections { get; set; }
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
    public string CpuName { get; set; } = "";
    public string RamGb { get; set; } = "";
    public int ProcessorCount { get; set; }
    public string Commit { get; set; } = "";
    public int RequestedSamples { get; set; }
    public int WindowSize { get; set; }
    public int SampleCount { get; set; }
    public int SelectedSampleCount { get; set; }
    public List<double> SamplesMilliseconds { get; set; } = [];
    public List<long> SamplesAllocatedBytes { get; set; } = [];
    public List<int> SamplesGen0 { get; set; } = [];
    public List<int> SamplesGen1 { get; set; } = [];
    public List<int> SamplesGen2 { get; set; } = [];
    public double MeanMilliseconds { get; set; }
    public double Error95Milliseconds { get; set; }
    public double StandardDeviationMilliseconds { get; set; }
    public double MedianMilliseconds { get; set; }
    public double BestTailMilliseconds { get; set; }
    public double OperationsPerSecond { get; set; }
    public double MeanAllocatedBytes { get; set; }
    public double MeanGen0 { get; set; }
    public double MeanGen1 { get; set; }
    public double MeanGen2 { get; set; }
    public double PreparationMillisecondsTotal { get; set; }
    public string? Error { get; set; }
}
