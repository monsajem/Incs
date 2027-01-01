using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using MessagePack;
using Monsajem_Incs.Serialization;
using Monsajem_Incs.Serialization.Runtime;

[MessagePackObject]
public struct NumericSample
{
    [Key(0)] public int IntValue;
    [Key(1)] public long LongValue;
    [Key(2)] public double DoubleValue;
    [Key(3)] public decimal DecimalValue;
}

[MessagePackObject]
public sealed class ChildSample
{
    [Key(0)] public int Code;
    [Key(1)] public string Label;
    [Key(2)] public Guid Token;
}

[MessagePackObject]
public sealed class ComplexSample
{
    [Key(0)] public int Id;
    [Key(1)] public string Name;
    [Key(2)] public decimal Amount;
    [Key(3)] public DateTime CreatedAt;
    [Key(4)] public Guid Token;
    [Key(5)] public ChildSample Child;
    [Key(6)] public List<int> Values;
    [Key(7)] public byte[] Payload;
}

internal static class Program
{
    private static int Main(string[] args)
    {
        try
        {
            var outputDirectory = GetOutputDirectory(args);
            Directory.CreateDirectory(outputDirectory);

            var metadata = new BenchmarkMetadata
            {
                StartedUtc = DateTimeOffset.UtcNow,
                OperatingSystem = RuntimeInformation.OSDescription,
                Runtime = RuntimeInformation.FrameworkDescription,
                Architecture = RuntimeInformation.ProcessArchitecture.ToString(),
                ProcessorCount = Environment.ProcessorCount,
                Machine = Environment.MachineName,
                CpuName = Environment.GetEnvironmentVariable("DB_BENCH_CPU")
                          ?? Environment.GetEnvironmentVariable("PROCESSOR_IDENTIFIER")
                          ?? "Not captured",
                Commit = Environment.GetEnvironmentVariable("GITHUB_SHA") ?? "local",
                Branch = Environment.GetEnvironmentVariable("GITHUB_REF_NAME") ?? "local",
                MessagePackVersion = typeof(MessagePackSerializer).Assembly
                    .GetName().Version?.ToString() ?? "unknown"
            };

            Console.WriteLine("Legacy + RuntimeSerializer vs MessagePack");
            Console.WriteLine("Iterations per phase and operation: " + BenchmarkCase<int>.Iterations.ToString("N0"));
            Console.WriteLine("Runtime: " + metadata.Runtime);
            Console.WriteLine("Branch: " + metadata.Branch);
            Console.WriteLine("Commit: " + metadata.Commit);
            Console.WriteLine("OS: " + metadata.OperatingSystem);
            Console.WriteLine();

            var results = new List<Measurement>();
            var cases = CreateCases();

            for (var index = 0; index < cases.Count; index++)
            {
                Console.WriteLine($"[{index + 1}/{cases.Count}] {cases[index].Name}");
                cases[index].Run(results, orderSeed: index);
            }

            metadata.CompletedUtc = DateTimeOffset.UtcNow;

            var markdown = BuildMarkdown(metadata, results);
            var csv = BuildCsv(results);

            var markdownPath = Path.Combine(outputDirectory, "benchmark-results.md");
            var csvPath = Path.Combine(outputDirectory, "benchmark-results.csv");

            File.WriteAllText(markdownPath, markdown, new UTF8Encoding(false));
            File.WriteAllText(csvPath, csv, new UTF8Encoding(false));

            Console.WriteLine();
            Console.WriteLine(markdown);
            Console.WriteLine("Markdown report: " + markdownPath);
            Console.WriteLine("CSV report: " + csvPath);
            return 0;
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine("Benchmark failed:");
            Console.Error.WriteLine(exception);
            return 1;
        }
    }

    private static string GetOutputDirectory(string[] args)
    {
        if (args.Length == 0)
            return Path.Combine(Environment.CurrentDirectory, "benchmark-results");

        if (args.Length == 2 && args[0] == "--output-dir" && !string.IsNullOrWhiteSpace(args[1]))
            return Path.GetFullPath(args[1]);

        throw new ArgumentException("Usage: RuntimeVsMessagePack [--output-dir <directory>]");
    }

    private static List<IBenchmarkCase> CreateCases()
    {
        var text = string.Concat(Enumerable.Repeat("Incs-سریالایزر-", 12));
        var numeric = new NumericSample
        {
            IntValue = 123456,
            LongValue = 9876543210L,
            DoubleValue = 123.625,
            DecimalValue = 9876.543m
        };

        var intArray = Enumerable.Range(0, 32).Select(index => index * 17 - 9).ToArray();
        var intList = Enumerable.Range(0, 32).Select(index => index * 31 + 7).ToList();
        var largeIntList = Enumerable.Range(0, 64).Select(index => index * 31 + 7).ToList();

        var complex = new ComplexSample
        {
            Id = 4815,
            Name = "Benchmark payload / دادهٔ آزمایشی",
            Amount = 123456.789m,
            CreatedAt = new DateTime(2026, 12, 31, 12, 30, 0, DateTimeKind.Utc),
            Token = Guid.Parse("e5f63c42-3a82-4b91-a26f-7aee30c5ab71"),
            Child = new ChildSample
            {
                Code = 92,
                Label = "Nested child / فرزند",
                Token = Guid.Parse("6f2f3396-77d2-4e8e-82d7-658d55c10a35")
            },
            Values = Enumerable.Range(1, 8).Select(index => index * index).ToList(),
            Payload = Enumerable.Range(0, 32).Select(index => (byte)(index * 7)).ToArray()
        };

        return new List<IBenchmarkCase>
        {
            new BenchmarkCase<int>(
                "Int32",
                123456789,
                value => value.Serialize(),
                bytes => bytes.Deserialize<int>(),
                value => RuntimeSerializer.Serialize(value),
                bytes => RuntimeSerializer.Deserialize<int>(bytes),
                value => MessagePackSerializer.Serialize(value),
                bytes => MessagePackSerializer.Deserialize<int>(bytes),
                (left, right) => left == right),

            new BenchmarkCase<string>(
                "UTF-8 string (repeated Unicode text)",
                text,
                value => value.Serialize(),
                bytes => bytes.Deserialize<string>(),
                value => RuntimeSerializer.Serialize(value),
                bytes => RuntimeSerializer.Deserialize<string>(bytes),
                value => MessagePackSerializer.Serialize(value),
                bytes => MessagePackSerializer.Deserialize<string>(bytes),
                (left, right) => string.Equals(left, right, StringComparison.Ordinal)),

            new BenchmarkCase<NumericSample>(
                "Numeric struct (4 fields)",
                numeric,
                value => value.Serialize(),
                bytes => bytes.Deserialize<NumericSample>(),
                value => RuntimeSerializer.Serialize(value),
                bytes => RuntimeSerializer.Deserialize<NumericSample>(bytes),
                value => MessagePackSerializer.Serialize(value),
                bytes => MessagePackSerializer.Deserialize<NumericSample>(bytes),
                NumericEquals),

            new BenchmarkCase<int[]>(
                "Int32 array (32 items)",
                intArray,
                value => value.Serialize(),
                bytes => bytes.Deserialize<int[]>(),
                value => RuntimeSerializer.Serialize(value),
                bytes => RuntimeSerializer.Deserialize<int[]>(bytes),
                value => MessagePackSerializer.Serialize(value),
                bytes => MessagePackSerializer.Deserialize<int[]>(bytes),
                (left, right) => right != null && left.SequenceEqual(right)),

            new BenchmarkCase<List<int>>(
                "List<Int32> (32 items)",
                intList,
                value => value.Serialize(),
                bytes => bytes.Deserialize<List<int>>(),
                value => RuntimeSerializer.Serialize(value),
                bytes => RuntimeSerializer.Deserialize<List<int>>(bytes),
                value => MessagePackSerializer.Serialize(value),
                bytes => MessagePackSerializer.Deserialize<List<int>>(bytes),
                (left, right) => right != null && left.SequenceEqual(right)),

            new BenchmarkCase<List<int>>(
                "List<Int32> (64 items)",
                largeIntList,
                value => value.Serialize(),
                bytes => bytes.Deserialize<List<int>>(),
                value => RuntimeSerializer.Serialize(value),
                bytes => RuntimeSerializer.Deserialize<List<int>>(bytes),
                value => MessagePackSerializer.Serialize(value),
                bytes => MessagePackSerializer.Deserialize<List<int>>(bytes),
                (left, right) => right != null && left.SequenceEqual(right)),

            new BenchmarkCase<ComplexSample>(
                "Nested object graph",
                complex,
                value => value.Serialize(),
                bytes => bytes.Deserialize<ComplexSample>(),
                value => RuntimeSerializer.Serialize(value),
                bytes => RuntimeSerializer.Deserialize<ComplexSample>(bytes),
                value => MessagePackSerializer.Serialize(value),
                bytes => MessagePackSerializer.Deserialize<ComplexSample>(bytes),
                ComplexEquals)
        };
    }

    private static bool NumericEquals(NumericSample left, NumericSample right) =>
        left.IntValue == right.IntValue &&
        left.LongValue == right.LongValue &&
        left.DoubleValue.Equals(right.DoubleValue) &&
        left.DecimalValue == right.DecimalValue;

    private static bool ComplexEquals(ComplexSample left, ComplexSample right)
    {
        return left != null && right != null &&
               left.Id == right.Id &&
               left.Name == right.Name &&
               left.Amount == right.Amount &&
               left.CreatedAt == right.CreatedAt &&
               left.Token == right.Token &&
               left.Child != null && right.Child != null &&
               left.Child.Code == right.Child.Code &&
               left.Child.Label == right.Child.Label &&
               left.Child.Token == right.Child.Token &&
               right.Values != null && right.Payload != null &&
               left.Values.SequenceEqual(right.Values) &&
               left.Payload.SequenceEqual(right.Payload);
    }

    private static string BuildMarkdown(BenchmarkMetadata metadata, List<Measurement> rows)
    {
        var builder = new StringBuilder();
        builder.AppendLine("# Legacy + RuntimeSerializer vs MessagePack benchmark");
        builder.AppendLine();
        builder.AppendLine("## Run information");
        builder.AppendLine();
        builder.AppendLine("| Item | Value |");
        builder.AppendLine("|---|---|");
        builder.AppendLine($"| Started (UTC) | {metadata.StartedUtc:O} |");
        builder.AppendLine($"| Completed (UTC) | {metadata.CompletedUtc:O} |");
        builder.AppendLine($"| Branch | {EscapeTable(metadata.Branch)} |");
        builder.AppendLine($"| Commit | {metadata.Commit} |");
        builder.AppendLine($"| OS | {EscapeTable(metadata.OperatingSystem)} |");
        builder.AppendLine($"| Runtime | {EscapeTable(metadata.Runtime)} |");
        builder.AppendLine($"| Architecture | {metadata.Architecture} |");
        builder.AppendLine($"| CPU | {EscapeTable(metadata.CpuName)} |");
        builder.AppendLine($"| Logical processors | {metadata.ProcessorCount} |");
        builder.AppendLine($"| MessagePack assembly | {metadata.MessagePackVersion} |");
        builder.AppendLine($"| Iterations per phase and operation | {BenchmarkCase<int>.Iterations:N0} |");
        builder.AppendLine();

        builder.AppendLine("## Detailed results");
        builder.AppendLine();
        builder.AppendLine("| Dataset | Serializer | Phase | Operation | Iterations | Payload (B) | Elapsed (ms) | ns/op | ops/s | Allocated (B/op) | GC 0/1/2 |");
        builder.AppendLine("|---|---|---|---|---:|---:|---:|---:|---:|---:|---:|");

        foreach (var row in rows)
        {
            builder.AppendLine(
                $"| {EscapeTable(row.Dataset)} | {row.Serializer} | {row.Phase} | {row.Operation} | " +
                $"{row.Iterations:N0} | {row.PayloadBytes:N0} | {row.ElapsedMilliseconds:N2} | " +
                $"{row.NanosecondsPerOperation:N2} | {row.OperationsPerSecond:N0} | " +
                $"{row.AllocatedBytesPerOperation:N2} | {row.Gen0Collections}/{row.Gen1Collections}/{row.Gen2Collections} |");
        }

        builder.AppendLine();
        builder.AppendLine("## Warmed serializer comparison");
        builder.AppendLine();
        builder.AppendLine("The comparison below uses only the second (hot) phase. Lower ns/op is faster.");
        builder.AppendLine();
        builder.AppendLine("| Dataset | Operation | Legacy (ns/op) | RuntimeSerializer (ns/op) | MessagePack (ns/op) | Fastest | vs next |");
        builder.AppendLine("|---|---|---:|---:|---:|---|---:|");

        var datasets = rows.Select(row => row.Dataset).Distinct().ToArray();
        foreach (var dataset in datasets)
        {
            foreach (var operation in new[] { "Serialize", "Deserialize" })
            {
                var legacy = rows.Single(row =>
                    row.Dataset == dataset &&
                    row.Serializer == "Legacy Serializer" &&
                    row.Phase == "Hot" &&
                    row.Operation == operation);

                var runtime = rows.Single(row =>
                    row.Dataset == dataset &&
                    row.Serializer == "RuntimeSerializer" &&
                    row.Phase == "Hot" &&
                    row.Operation == operation);

                var messagePack = rows.Single(row =>
                    row.Dataset == dataset &&
                    row.Serializer == "MessagePack" &&
                    row.Phase == "Hot" &&
                    row.Operation == operation);

                var timings = new[]
                {
                    (Name: "Legacy Serializer", Ns: legacy.NanosecondsPerOperation),
                    (Name: "RuntimeSerializer", Ns: runtime.NanosecondsPerOperation),
                    (Name: "MessagePack", Ns: messagePack.NanosecondsPerOperation)
                }.OrderBy(item => item.Ns).ToArray();

                var ratio = timings[0].Ns <= 0 ? 0 : timings[1].Ns / timings[0].Ns;

                builder.AppendLine(
                    $"| {EscapeTable(dataset)} | {operation} | {legacy.NanosecondsPerOperation:N2} | " +
                    $"{runtime.NanosecondsPerOperation:N2} | {messagePack.NanosecondsPerOperation:N2} | " +
                    $"{timings[0].Name} | {ratio:N2}x |");
            }
        }

        builder.AppendLine();
        builder.AppendLine("## RuntimeSerializer output API comparison (hot)");
        builder.AppendLine();
        builder.AppendLine("| Dataset | API | ns/op | Allocated (B/op) | GC 0/1/2 |");
        builder.AppendLine("|---|---|---:|---:|---:|");

        foreach (var row in rows.Where(row =>
                     row.Phase == "Hot" &&
                     row.Operation == "Serialize" &&
                     (row.Serializer == "RuntimeSerializer" ||
                      row.Serializer == "RuntimeSerializer (Span)" ||
                      row.Serializer == "RuntimeSerializer (Reusable Writer)")))
        {
            var api = row.Serializer == "RuntimeSerializer"
                ? "byte[] return"
                : row.Serializer == "RuntimeSerializer (Span)"
                    ? "caller-owned Span"
                    : "reusable RuntimeWriter";

            builder.AppendLine(
                $"| {EscapeTable(row.Dataset)} | {api} | {row.NanosecondsPerOperation:N2} | " +
                $"{row.AllocatedBytesPerOperation:N2} | {row.Gen0Collections}/{row.Gen1Collections}/{row.Gen2Collections} |");
        }

        builder.AppendLine();
        builder.AppendLine("## Measurement method");
        builder.AppendLine();
        builder.AppendLine($"- Every one of the three serializers, dataset and operation executes exactly {BenchmarkCase<int>.Iterations:N0} loop iterations in the warm-up phase and another {BenchmarkCase<int>.Iterations:N0} iterations in the hot phase.");
        builder.AppendLine("- The warm-up phase includes first-use initialization for all three serializers; RuntimeSerializer additionally compiles its type plan with Roslyn. MessagePack's annotated formatters are generated at build time.");
        builder.AppendLine("- The measured loops retain only the last output/value; exact round-trip validation runs after the timer stops, avoiding per-iteration checksum work.");
        builder.AppendLine("- The hot phase runs after the warm-up pass. Serialize and Deserialize are measured separately using the same prebuilt input value and each serializer's own encoded bytes.");
        builder.AppendLine("- RuntimeSerializer additionally measures caller-owned Span output for fixed-size reference-free values and a preallocated reusable RuntimeWriter for every dataset. Buffer construction and one prewarming write are outside each measured loop.");
        builder.AppendLine("- Setup, correctness checks, explicit full garbage collections and report generation are outside measured intervals. Normal GC activity caused by the loop remains included.");
        builder.AppendLine("- The same datasets are tested by all three serializers. Serializer execution order rotates between datasets to reduce systematic order bias.");
        builder.AppendLine("- Payload sizes are reported separately because the three serializers use different wire formats.");
        builder.AppendLine("- This is a single fixed-iteration run, not a statistical BenchmarkDotNet study. Repeat manual runs on the same machine before drawing small-difference conclusions.");
        builder.AppendLine();

        return builder.ToString();
    }

    private static string BuildCsv(List<Measurement> rows)
    {
        var builder = new StringBuilder();
        builder.AppendLine("Dataset,Serializer,Phase,Operation,Iterations,PayloadBytes,ElapsedMilliseconds,NanosecondsPerOperation,OperationsPerSecond,AllocatedBytesPerOperation,Gen0Collections,Gen1Collections,Gen2Collections");
        foreach (var row in rows)
        {
            builder.AppendLine(string.Join(",",
                Csv(row.Dataset),
                Csv(row.Serializer),
                Csv(row.Phase),
                Csv(row.Operation),
                row.Iterations.ToString(CultureInfo.InvariantCulture),
                row.PayloadBytes.ToString(CultureInfo.InvariantCulture),
                row.ElapsedMilliseconds.ToString("R", CultureInfo.InvariantCulture),
                row.NanosecondsPerOperation.ToString("R", CultureInfo.InvariantCulture),
                row.OperationsPerSecond.ToString("R", CultureInfo.InvariantCulture),
                row.AllocatedBytesPerOperation.ToString("R", CultureInfo.InvariantCulture),
                row.Gen0Collections.ToString(CultureInfo.InvariantCulture),
                row.Gen1Collections.ToString(CultureInfo.InvariantCulture),
                row.Gen2Collections.ToString(CultureInfo.InvariantCulture)));
        }

        return builder.ToString();
    }

    private static string Csv(string value) =>
        "\"" + (value ?? string.Empty).Replace("\"", "\"\"") + "\"";

    private static string EscapeTable(string value) =>
        (value ?? string.Empty).Replace("|", "\\|").Replace("\r", " ").Replace("\n", " ");
}

internal interface IBenchmarkCase
{
    string Name { get; }
    void Run(List<Measurement> output, int orderSeed);
}

internal sealed class BenchmarkCase<T> : IBenchmarkCase
{
    public const int Iterations = 1_000_000;

    private readonly T _value;
    private readonly Func<T, byte[]> _legacySerialize;
    private readonly Func<byte[], T> _legacyDeserialize;
    private readonly Func<T, byte[]> _runtimeSerialize;
    private readonly Func<byte[], T> _runtimeDeserialize;
    private readonly Func<T, byte[]> _messagePackSerialize;
    private readonly Func<byte[], T> _messagePackDeserialize;
    private readonly Func<T, T, bool> _equivalent;

    public BenchmarkCase(
        string name,
        T value,
        Func<T, byte[]> legacySerialize,
        Func<byte[], T> legacyDeserialize,
        Func<T, byte[]> runtimeSerialize,
        Func<byte[], T> runtimeDeserialize,
        Func<T, byte[]> messagePackSerialize,
        Func<byte[], T> messagePackDeserialize,
        Func<T, T, bool> equivalent)
    {
        Name = name;
        _value = value;
        _legacySerialize = legacySerialize;
        _legacyDeserialize = legacyDeserialize;
        _runtimeSerialize = runtimeSerialize;
        _runtimeDeserialize = runtimeDeserialize;
        _messagePackSerialize = messagePackSerialize;
        _messagePackDeserialize = messagePackDeserialize;
        _equivalent = equivalent;
    }

    public string Name { get; }

    public void Run(List<Measurement> output, int orderSeed)
    {
        var adapters = new[]
        {
            new CodecAdapter<T>(
                "Legacy Serializer", _value, _legacySerialize, _legacyDeserialize, _equivalent),
            new CodecAdapter<T>(
                "RuntimeSerializer", _value, _runtimeSerialize, _runtimeDeserialize, _equivalent),
            new CodecAdapter<T>(
                "MessagePack", _value, _messagePackSerialize, _messagePackDeserialize, _equivalent)
        };

        var warmupOrder = Enumerable.Range(0, adapters.Length)
            .Select(index => adapters[(index + orderSeed) % adapters.Length])
            .ToArray();

        foreach (var adapter in warmupOrder)
            adapter.RunWarmup(output, Name);

        // Reverse the order for the measured pass. The starting adapter rotates
        // between datasets, reducing consistent first/last position bias.
        foreach (var adapter in warmupOrder.Reverse())
            adapter.RunHot(output, Name);
    }
}

internal sealed class CodecAdapter<T>
{
    private readonly string _serializerName;
    private readonly T _value;
    private readonly Func<T, byte[]> _serialize;
    private readonly Func<byte[], T> _deserialize;
    private readonly Func<T, T, bool> _equivalent;

    public CodecAdapter(
        string serializerName,
        T value,
        Func<T, byte[]> serialize,
        Func<byte[], T> deserialize,
        Func<T, T, bool> equivalent)
    {
        _serializerName = serializerName;
        _value = value;
        _serialize = serialize;
        _deserialize = deserialize;
        _equivalent = equivalent;
    }

    public void RunWarmup(List<Measurement> output, string dataset)
    {
        CollectGarbage();
        var serialized = RunSerialize(dataset, "Warm-up", _serialize, _value);
        output.Add(serialized.Measurement);

        CollectGarbage();
        var deserialized = RunDeserialize(dataset, "Warm-up", _deserialize, serialized.LastBuffer);
        output.Add(deserialized.Measurement);

        if (!_equivalent(_value, deserialized.LastValue))
            throw new InvalidOperationException(
                _serializerName + " failed warm-up round-trip validation for " + dataset + ".");

        RunAdditionalRuntimeOutputPaths(output, dataset, "Warm-up", serialized.LastBuffer);
    }

    public void RunHot(List<Measurement> output, string dataset)
    {
        CollectGarbage();
        var serialized = RunSerialize(dataset, "Hot", _serialize, _value);
        output.Add(serialized.Measurement);

        CollectGarbage();
        var deserialized = RunDeserialize(dataset, "Hot", _deserialize, serialized.LastBuffer);
        output.Add(deserialized.Measurement);

        if (!_equivalent(_value, deserialized.LastValue))
            throw new InvalidOperationException(
                _serializerName + " failed hot round-trip validation for " + dataset + ".");

        RunAdditionalRuntimeOutputPaths(output, dataset, "Hot", serialized.LastBuffer);
    }

    private void RunAdditionalRuntimeOutputPaths(
        List<Measurement> output,
        string dataset,
        string phase,
        byte[] expectedBuffer)
    {
        if (_serializerName != "RuntimeSerializer")
            return;

        var fixedSize = RuntimeSerializer.SizeOf<T>();
        if (fixedSize > 0)
        {
            CollectGarbage();
            output.Add(RunSpanSerialize(dataset, phase, expectedBuffer, fixedSize));
        }

        CollectGarbage();
        output.Add(RunReusableWriterSerialize(dataset, phase, expectedBuffer));

        if (fixedSize <= 0)
        {
            CollectGarbage();
            output.Add(RunOwnedBufferSerialize(dataset, phase, expectedBuffer));
        }
    }

    private Measurement RunSpanSerialize(
        string dataset,
        string phase,
        byte[] expectedBuffer,
        int size)
    {
        var destination = new byte[size];
        Func<T, byte[], int> serialize =
            static (value, buffer) => RuntimeSerializer.Serialize(value, buffer.AsSpan());

        var written = serialize(_value, destination);
        if (written != expectedBuffer.Length ||
            !destination.AsSpan(0, written).SequenceEqual(expectedBuffer))
            throw new InvalidOperationException("RuntimeSerializer Span output differs from byte[] output.");

        var allocatedBefore = GC.GetAllocatedBytesForCurrentThread();
        var gen0Before = GC.CollectionCount(0);
        var gen1Before = GC.CollectionCount(1);
        var gen2Before = GC.CollectionCount(2);
        var start = Stopwatch.GetTimestamp();

        for (var index = 0; index < BenchmarkCase<T>.Iterations; index++)
            written = serialize(_value, destination);

        var elapsedTicks = Stopwatch.GetTimestamp() - start;
        var allocatedBytes = GC.GetAllocatedBytesForCurrentThread() - allocatedBefore;

        if (written != expectedBuffer.Length ||
            !destination.AsSpan(0, written).SequenceEqual(expectedBuffer))
            throw new InvalidOperationException("RuntimeSerializer Span output changed during the measured pass.");

        GC.KeepAlive(destination);
        return CreateMeasurement(
            dataset, phase, "Serialize", written, elapsedTicks,
            allocatedBytes, gen0Before, gen1Before, gen2Before,
            "RuntimeSerializer (Span)");
    }

    private Measurement RunReusableWriterSerialize(
        string dataset,
        string phase,
        byte[] expectedBuffer)
    {
        var writer = new RuntimeWriter(Math.Max(64, expectedBuffer.Length));
        Action<RuntimeWriter, T> serialize =
            static (target, value) => RuntimeSerializer.Serialize(target, value);

        serialize(writer, _value);
        if (!writer.WrittenSpan.SequenceEqual(expectedBuffer))
            throw new InvalidOperationException("RuntimeSerializer RuntimeWriter output differs from byte[] output.");

        writer.ResetBuffer();

        var allocatedBefore = GC.GetAllocatedBytesForCurrentThread();
        var gen0Before = GC.CollectionCount(0);
        var gen1Before = GC.CollectionCount(1);
        var gen2Before = GC.CollectionCount(2);
        var start = Stopwatch.GetTimestamp();

        for (var index = 0; index < BenchmarkCase<T>.Iterations; index++)
        {
            writer.ResetBuffer();
            serialize(writer, _value);
        }

        var elapsedTicks = Stopwatch.GetTimestamp() - start;
        var allocatedBytes = GC.GetAllocatedBytesForCurrentThread() - allocatedBefore;
        var written = writer.WrittenCount;

        if (!writer.WrittenSpan.SequenceEqual(expectedBuffer))
            throw new InvalidOperationException("RuntimeSerializer RuntimeWriter output changed during the measured pass.");

        GC.KeepAlive(writer);
        return CreateMeasurement(
            dataset, phase, "Serialize", written, elapsedTicks,
            allocatedBytes, gen0Before, gen1Before, gen2Before,
            "RuntimeSerializer (Reusable Writer)");
    }

    private Measurement RunOwnedBufferSerialize(
        string dataset,
        string phase,
        byte[] expectedBuffer)
    {
        using (var validation = RuntimeSerializer.SerializeOwned(_value))
        {
            if (!validation.Span.SequenceEqual(expectedBuffer))
                throw new InvalidOperationException("RuntimeSerializer owned-buffer output differs from byte[] output.");
        }

        var allocatedBefore = GC.GetAllocatedBytesForCurrentThread();
        var gen0Before = GC.CollectionCount(0);
        var gen1Before = GC.CollectionCount(1);
        var gen2Before = GC.CollectionCount(2);
        var start = Stopwatch.GetTimestamp();
        var written = 0;

        for (var index = 0; index < BenchmarkCase<T>.Iterations; index++)
        {
            using var owned = RuntimeSerializer.SerializeOwned(_value);
            written = owned.Length;
        }

        var elapsedTicks = Stopwatch.GetTimestamp() - start;
        var allocatedBytes = GC.GetAllocatedBytesForCurrentThread() - allocatedBefore;

        if (written != expectedBuffer.Length)
            throw new InvalidOperationException("RuntimeSerializer owned-buffer output length changed during the measured pass.");

        return CreateMeasurement(
            dataset, phase, "Serialize", written, elapsedTicks,
            allocatedBytes, gen0Before, gen1Before, gen2Before,
            "RuntimeSerializer (Owned Buffer)");
    }

    private SerializePass RunSerialize(
        string dataset,
        string phase,
        Func<T, byte[]> serialize,
        T value)
    {
        var allocatedBefore = GC.GetAllocatedBytesForCurrentThread();
        var gen0Before = GC.CollectionCount(0);
        var gen1Before = GC.CollectionCount(1);
        var gen2Before = GC.CollectionCount(2);

        byte[] lastBuffer = null;
        var start = Stopwatch.GetTimestamp();

        for (var index = 0; index < BenchmarkCase<T>.Iterations; index++)
            lastBuffer = serialize(value);

        var elapsedTicks = Stopwatch.GetTimestamp() - start;
        var allocatedBytes = GC.GetAllocatedBytesForCurrentThread() - allocatedBefore;

        if (lastBuffer == null)
            throw new InvalidOperationException(_serializerName + " returned a null byte array.");

        GC.KeepAlive(lastBuffer);

        var measurement = CreateMeasurement(
            dataset, phase, "Serialize", lastBuffer.Length, elapsedTicks,
            allocatedBytes, gen0Before, gen1Before, gen2Before);

        return new SerializePass(measurement, lastBuffer);
    }

    private DeserializePass<T> RunDeserialize(
        string dataset,
        string phase,
        Func<byte[], T> deserialize,
        byte[] data)
    {
        var allocatedBefore = GC.GetAllocatedBytesForCurrentThread();
        var gen0Before = GC.CollectionCount(0);
        var gen1Before = GC.CollectionCount(1);
        var gen2Before = GC.CollectionCount(2);

        T lastValue = default;
        var start = Stopwatch.GetTimestamp();

        for (var index = 0; index < BenchmarkCase<T>.Iterations; index++)
        {
            lastValue = deserialize(data);
        }

        var elapsedTicks = Stopwatch.GetTimestamp() - start;
        var allocatedBytes = GC.GetAllocatedBytesForCurrentThread() - allocatedBefore;
        GC.KeepAlive(lastValue);

        var measurement = CreateMeasurement(
            dataset, phase, "Deserialize", data.Length, elapsedTicks,
            allocatedBytes, gen0Before, gen1Before, gen2Before);

        return new DeserializePass<T>(measurement, lastValue);
    }

    private Measurement CreateMeasurement(
        string dataset,
        string phase,
        string operation,
        int payloadBytes,
        long elapsedTicks,
        long allocatedBytes,
        int gen0Before,
        int gen1Before,
        int gen2Before,
        string serializerName = null)
    {
        var elapsedMilliseconds = elapsedTicks * 1000d / Stopwatch.Frequency;
        var elapsedNanoseconds = elapsedTicks * 1_000_000_000d / Stopwatch.Frequency;

        return new Measurement
        {
            Dataset = dataset,
            Serializer = serializerName ?? _serializerName,
            Phase = phase,
            Operation = operation,
            Iterations = BenchmarkCase<T>.Iterations,
            PayloadBytes = payloadBytes,
            ElapsedMilliseconds = elapsedMilliseconds,
            NanosecondsPerOperation = elapsedNanoseconds / BenchmarkCase<T>.Iterations,
            OperationsPerSecond = elapsedTicks <= 0
                ? 0
                : BenchmarkCase<T>.Iterations * (double)Stopwatch.Frequency / elapsedTicks,
            AllocatedBytesPerOperation = allocatedBytes / (double)BenchmarkCase<T>.Iterations,
            Gen0Collections = GC.CollectionCount(0) - gen0Before,
            Gen1Collections = GC.CollectionCount(1) - gen1Before,
            Gen2Collections = GC.CollectionCount(2) - gen2Before
        };
    }

    private static void CollectGarbage()
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
    }

    private sealed record SerializePass(Measurement Measurement, byte[] LastBuffer);
    private sealed record DeserializePass<TValue>(Measurement Measurement, TValue LastValue);
}

internal sealed class Measurement
{
    public string Dataset { get; init; }
    public string Serializer { get; init; }
    public string Phase { get; init; }
    public string Operation { get; init; }
    public int Iterations { get; init; }
    public int PayloadBytes { get; init; }
    public double ElapsedMilliseconds { get; init; }
    public double NanosecondsPerOperation { get; init; }
    public double OperationsPerSecond { get; init; }
    public double AllocatedBytesPerOperation { get; init; }
    public int Gen0Collections { get; init; }
    public int Gen1Collections { get; init; }
    public int Gen2Collections { get; init; }
}

internal sealed class BenchmarkMetadata
{
    public DateTimeOffset StartedUtc { get; set; }
    public DateTimeOffset CompletedUtc { get; set; }
    public string OperatingSystem { get; set; }
    public string Runtime { get; set; }
    public string Architecture { get; set; }
    public int ProcessorCount { get; set; }
    public string Machine { get; set; }
    public string CpuName { get; set; }
    public string Branch { get; set; }
    public string Commit { get; set; }
    public string MessagePackVersion { get; set; }
}
