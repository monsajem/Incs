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
    private static readonly TimeSpan TestTimeLimit = TimeSpan.FromSeconds(120);

    private static int Main(string[] args)
    {
        var provider = GetOption(args, "--provider");
        var countText = GetOption(args, "--count");
        var output = GetOption(args, "--output");

        if (!int.TryParse(countText, out var count) || count <= 0)
        {
            Console.Error.WriteLine("--count must be a positive integer.");
            return 2;
        }

        var result = new BenchmarkResult
        {
            Provider = provider,
            RecordCount = count,
            StartedUtc = DateTimeOffset.UtcNow,
            OperatingSystem = RuntimeInformation.OSDescription,
            Runtime = RuntimeInformation.FrameworkDescription,
            ProcessorCount = Environment.ProcessorCount,
            Machine = Environment.MachineName,
            Commit = Environment.GetEnvironmentVariable("GITHUB_SHA") ?? "local"
        };
        var testTimer = Stopwatch.StartNew();

        try
        {
            RunBenchmark(result, testTimer);
            result.Status = "Passed";
        }
        catch (TimeoutException exception)
        {
            result.Status = "TimedOut";
            result.Error = exception.ToString();
            Console.Error.WriteLine(exception);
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
            var fullOutputPath = Path.GetFullPath(output);
            Directory.CreateDirectory(Path.GetDirectoryName(fullOutputPath)!);
            File.WriteAllText(
                fullOutputPath,
                JsonSerializer.Serialize(result, new JsonSerializerOptions
                {
                    WriteIndented = true,
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                }));
            Console.WriteLine($"Result written to: {fullOutputPath}");
        }

        Console.WriteLine(
            $"{result.Provider} | {result.RecordCount:N0} records | {result.Status} | " +
            $"insert {result.InsertMilliseconds:N2} ms | read {result.ReadMilliseconds:N2} ms | " +
            $"update {result.UpdateMilliseconds:N2} ms | delete {result.DeleteMilliseconds:N2}");

        return result.Status == "Passed" ? 0 : 1;
    }

    private static string GetOption(string[] args, string name)
    {
        var index = Array.IndexOf(args, name);
        if (index < 0 || index + 1 >= args.Length)
            throw new ArgumentException($"Missing required option: {name}");
        return args[index + 1];
    }

    private static void RunBenchmark(BenchmarkResult result, Stopwatch testTimer)
    {
        ValidateProvider(result.Provider);
        EnsureWithinTimeLimit(testTimer, result);

        var root = Path.Combine(Path.GetTempPath(), "Monsajem-Incs-DatabaseBenchmarks", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);

        if (result.Provider == "cdn-table")
        {
            // CDNTable uses a static register. This isolates it to this process and
            // measures local table operations, not network/CDN transfer.
            DataRegister.Register = new MemoryRegister<object>();
            DataRegister.AutoSave = true;
        }

        WarmUp(result.Provider, Path.Combine(root, "warmup"));
        EnsureWithinTimeLimit(testTimer, result);

        using var lease = CreateTable(result.Provider, Path.Combine(root, "measured"));
        var table = lease.Table;
        var count = result.RecordCount;

        result.InsertMilliseconds = Measure(() =>
        {
            for (var key = 0; key < count; key++)
            {
                if ((key & 255) == 0)
                    EnsureWithinTimeLimit(testTimer, result);

                var currentKey = key;
                table.Insert(value =>
                {
                    value.Id = currentKey;
                    value.Payload = InitialPayload;
                });
            }
        });
        EnsureWithinTimeLimit(testTimer, result);

        long checksum = 0;
        result.ReadMilliseconds = Measure(() =>
        {
            for (var key = 0; key < count; key++)
            {
                if ((key & 255) == 0)
                    EnsureWithinTimeLimit(testTimer, result);

                var value = table.GetItem(key).Value;
                if (value.Id != key || value.Payload != InitialPayload)
                    throw new InvalidOperationException($"Read verification failed for key {key}.");
                checksum += value.Id;
            }
        });
        EnsureWithinTimeLimit(testTimer, result);

        result.UpdateMilliseconds = Measure(() =>
        {
            for (var key = 0; key < count; key++)
            {
                if ((key & 255) == 0)
                    EnsureWithinTimeLimit(testTimer, result);

                table.Update(key, value => value.Payload = UpdatedPayload);
            }
        });
        EnsureWithinTimeLimit(testTimer, result);

        var lastValue = table.GetItem(count - 1).Value;
        if (lastValue.Id != count - 1 || lastValue.Payload != UpdatedPayload)
            throw new InvalidOperationException("Update verification failed.");

        // Descending deletes avoid unnecessary shifting in array-backed providers.
        result.DeleteMilliseconds = Measure(() =>
        {
            for (var key = count - 1; key >= 0; key--)
            {
                if ((key & 255) == 0)
                    EnsureWithinTimeLimit(testTimer, result);

                table.Delete(key);
            }
        });
        EnsureWithinTimeLimit(testTimer, result);

        if (table.KeysInfo.Keys.Length != 0)
            throw new InvalidOperationException("Delete verification failed: table is not empty.");

        result.Checksum = checksum;
        result.InsertOperationsPerSecond = OperationsPerSecond(count, result.InsertMilliseconds);
        result.ReadOperationsPerSecond = OperationsPerSecond(count, result.ReadMilliseconds);
        result.UpdateOperationsPerSecond = OperationsPerSecond(count, result.UpdateMilliseconds);
        result.DeleteOperationsPerSecond = OperationsPerSecond(count, result.DeleteMilliseconds);
        result.TotalMilliseconds = result.InsertMilliseconds + result.ReadMilliseconds +
                                   result.UpdateMilliseconds + result.DeleteMilliseconds;
    }

    private static void WarmUp(string provider, string root)
    {
        using var lease = CreateTable(provider, root);
        var table = lease.Table;
        const int warmupCount = 16;

        for (var key = 0; key < warmupCount; key++)
        {
            var currentKey = key;
            table.Insert(value =>
            {
                value.Id = currentKey;
                value.Payload = InitialPayload;
            });
        }
        for (var key = 0; key < warmupCount; key++)
            _ = table.GetItem(key).Value;
        for (var key = 0; key < warmupCount; key++)
            table.Update(key, value => value.Payload = UpdatedPayload);
        for (var key = warmupCount - 1; key >= 0; key--)
            table.Delete(key);
    }

    private static void EnsureWithinTimeLimit(Stopwatch testTimer, BenchmarkResult result)
    {
        if (testTimer.Elapsed >= TestTimeLimit)
        {
            throw new TimeoutException(
                $"{result.Provider} / {result.RecordCount:N0} exceeded the hard " +
                $"{TestTimeLimit.TotalSeconds:N0}-second test limit.");
        }
    }

    private static ProviderLease CreateTable(string provider, string root)
    {
        Directory.CreateDirectory(root);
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
                var stream = new FileStream(Path.Combine(root, uniqueName + ".stream"), FileMode.Create, FileAccess.ReadWrite, FileShare.None);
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

    private static double Measure(Action action)
    {
        var stopwatch = Stopwatch.StartNew();
        action();
        stopwatch.Stop();
        return stopwatch.Elapsed.TotalMilliseconds;
    }

    private static double OperationsPerSecond(int operations, double milliseconds)
    {
        var seconds = milliseconds / 1000d;
        return seconds <= 0 ? 0 : operations / seconds;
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
    public int RecordCount { get; set; }
    public string Status { get; set; } = "Running";
    public DateTimeOffset StartedUtc { get; set; }
    public DateTimeOffset CompletedUtc { get; set; }
    public string OperatingSystem { get; set; } = "";
    public string Runtime { get; set; } = "";
    public string Machine { get; set; } = "";
    public int ProcessorCount { get; set; }
    public string Commit { get; set; } = "";
    public long Checksum { get; set; }
    public double InsertMilliseconds { get; set; }
    public double ReadMilliseconds { get; set; }
    public double UpdateMilliseconds { get; set; }
    public double DeleteMilliseconds { get; set; }
    public double InsertOperationsPerSecond { get; set; }
    public double ReadOperationsPerSecond { get; set; }
    public double UpdateOperationsPerSecond { get; set; }
    public double DeleteOperationsPerSecond { get; set; }
    public double TotalMilliseconds { get; set; }
    public string? Error { get; set; }
}
