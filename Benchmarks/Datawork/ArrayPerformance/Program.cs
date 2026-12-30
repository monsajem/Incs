using System.Diagnostics;
using System.Text.Json;
using Monsajem_Incs.Collection.Array.Base;

using ArrayInterface = Monsajem_Incs.Collection.Array.Base.IArray<int>;
using PointerArray = Monsajem_Incs.Collection.Array.Base.IPointerArray<int>;

namespace ArrayPerformance;

internal static class Program
{
    private const int SampleCount = 3;
    private static readonly JsonSerializerOptions JsonOptions =
        new(JsonSerializerDefaults.Web) { WriteIndented = true };

    private static int Main(string[] args)
    {
        var outputPath = GetOption(args, "--output") ??
            Path.Combine(Environment.CurrentDirectory, "result.json");

        BenchmarkResult result;
        try
        {
            var implementation = GetOption(args, "--implementation") ??
                throw new ArgumentException("Missing --implementation.");
            var countText = GetOption(args, "--count") ??
                throw new ArgumentException("Missing --count.");
            if (!int.TryParse(countText, out var count) || count <= 0)
                throw new ArgumentOutOfRangeException("--count", "Count must be a positive integer.");

            result = Run(implementation, count);
            result.status = "Passed";
            result.completedUtc = DateTimeOffset.UtcNow.ToString("o");
        }
        catch (Exception exception)
        {
            var failedId = GetOption(args, "--implementation") ?? "unknown";
            result = new BenchmarkResult
            {
                implementationId = failedId,
                implementation = GetImplementationName(failedId),
                recordCount = int.TryParse(GetOption(args, "--count"), out var parsedCount) ? parsedCount : 0,
                status = "Failed",
                error = exception.ToString(),
                completedUtc = DateTimeOffset.UtcNow.ToString("o")
            };
            Console.Error.WriteLine(exception);
        }

        try
        {
            var fullPath = Path.GetFullPath(outputPath);
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
            File.WriteAllText(fullPath, JsonSerializer.Serialize(result, JsonOptions));
            Console.WriteLine("Result written to: " + fullPath);
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine("Could not write benchmark result: " + exception);
            return 2;
        }

        return result.status == "Passed" ? 0 : 1;
    }

    private static BenchmarkResult Run(string implementationId, int count)
    {
        var implementationName = GetImplementationName(implementationId);
        var insertCount = Math.Min(500, Math.Max(50, count / 100));
        var updateCount = Math.Min(100_000, Math.Max(1_000, count / 10));
        var readCount = Math.Min(1_000_000, Math.Max(50_000, count * 2));
        var searchCount = Math.Min(100_000, Math.Max(1_000, count / 10));
        var capacity = checked(count + insertCount + 32);

        var result = new BenchmarkResult
        {
            implementationId = implementationId,
            implementation = implementationName,
            recordCount = count,
            status = "Running"
        };

        var main = BuildMain(implementationId, count, capacity, out var appendMetric);
        result.operations.Add(appendMetric);
        result.buildMilliseconds = appendMetric.elapsedMilliseconds;

        using (main)
        using (var sorted = CreateArray(implementationId, count + 1))
        {
            var random = new Random(17_903 + count);
            var readIndexes = new int[readCount];
            for (var i = 0; i < readIndexes.Length; i++)
                readIndexes[i] = random.Next(count);

            var updateIndexes = new int[updateCount];
            var updateValues = new int[updateCount];
            for (var i = 0; i < updateIndexes.Length; i++)
            {
                updateIndexes[i] = random.Next(count);
                updateValues[i] = int.MinValue + i;
            }

            for (var i = 0; i < count; i++)
                sorted.Value.Insert(i * 2);

            var searchTargets = new int[searchCount];
            for (var i = 0; i < searchTargets.Length; i++)
                searchTargets[i] = random.Next(0, checked(count * 2));

            long readChecksum = 0;
            result.operations.Add(Measure("RandomIndexRead", readCount, () =>
            {
                long sum = 0;
                for (var i = 0; i < readIndexes.Length; i++)
                    sum += main.Value[readIndexes[i]];
                readChecksum ^= sum;
                return sum;
            }));

            result.operations.Add(Measure("SequentialEnumeration", count, () =>
            {
                long sum = 0;
                foreach (var value in main.Value)
                    sum += value;
                return sum;
            }));

            result.operations.Add(Measure("InPlaceUpdate", updateCount, () =>
            {
                for (var i = 0; i < updateIndexes.Length; i++)
                    main.Value[updateIndexes[i]] = updateValues[i];
                return main.Value[updateIndexes[updateIndexes.Length - 1]];
            }));

            var insertPositions = new int[insertCount];
            var insertValues = new int[insertCount];
            var currentLength = count;
            for (var i = 0; i < insertCount; i++)
            {
                insertPositions[i] = random.Next(currentLength + 1);
                insertValues[i] = int.MinValue / 2 + i;
                currentLength++;
            }

            var insertSamples = new double[SampleCount];
            var deleteInsertedSamples = new double[SampleCount];
            long insertChecksum = 0;
            for (var sample = 0; sample < SampleCount; sample++)
            {
                var insertTimer = Stopwatch.StartNew();
                for (var i = 0; i < insertCount; i++)
                    main.Value.Insert(insertValues[i], insertPositions[i]);
                insertTimer.Stop();
                insertSamples[sample] = insertTimer.Elapsed.TotalMilliseconds;
                insertChecksum += main.Value.Length;

                var deleteTimer = Stopwatch.StartNew();
                for (var i = insertCount - 1; i >= 0; i--)
                    main.Value.DeleteByPosition(insertPositions[i]);
                deleteTimer.Stop();
                deleteInsertedSamples[sample] = deleteTimer.Elapsed.TotalMilliseconds;

                if (main.Value.Length != count)
                    throw new InvalidOperationException("Random insert/delete did not restore the original length.");
            }

            result.operations.Add(CreateMetric("RandomInsert", insertCount, insertSamples, insertChecksum));
            result.operations.Add(CreateMetric("RandomDeleteInsertedItems", insertCount, deleteInsertedSamples, main.Value.Length));

            var baseline = main.Value.ToArray();
            var selectedOriginalPositions = new int[insertCount];
            var deletePositions = new int[insertCount];
            var deleteValues = new int[insertCount];
            var selected = new HashSet<int>();

            for (var i = 0; i < insertCount; i++)
            {
                int originalPosition;
                do
                {
                    originalPosition = random.Next(count);
                } while (!selected.Add(originalPosition));

                var removedBefore = 0;
                for (var j = 0; j < i; j++)
                    if (selectedOriginalPositions[j] < originalPosition)
                        removedBefore++;

                selectedOriginalPositions[i] = originalPosition;
                deletePositions[i] = originalPosition - removedBefore;
                deleteValues[i] = baseline[originalPosition];
            }

            var deleteSamples = new double[SampleCount];
            long deleteChecksum = 0;
            for (var sample = 0; sample < SampleCount; sample++)
            {
                var deleteTimer = Stopwatch.StartNew();
                for (var i = 0; i < insertCount; i++)
                    main.Value.DeleteByPosition(deletePositions[i]);
                deleteTimer.Stop();
                deleteSamples[sample] = deleteTimer.Elapsed.TotalMilliseconds;
                deleteChecksum += main.Value.Length;

                for (var i = insertCount - 1; i >= 0; i--)
                    main.Value.Insert(deleteValues[i], deletePositions[i]);

                if (main.Value.Length != count)
                    throw new InvalidOperationException("Random deletion restoration did not restore the original length.");
            }

            result.operations.Add(CreateMetric("RandomDelete", insertCount, deleteSamples, deleteChecksum));

            long copyChecksum = 0;
            result.operations.Add(Measure("ToArrayCopy", count, () =>
            {
                var copy = main.Value.ToArray();
                if (copy.Length != count)
                    throw new InvalidOperationException("ToArray returned an unexpected length.");
                copyChecksum ^= copy[count / 2];
                return copy[count / 2];
            }));

            var skip = count / 4;
            long pointerChecksum = 0;
            result.operations.Add(Measure("PointerViewTraversal", Math.Max(1, count - 2 * skip), () =>
            {
                PointerArray pointer = main.Value.ToPointer();
                var view = pointer.Reverse().SkipFirst(skip).SkipLast(skip);
                if (view.Length != count - 2 * skip)
                    throw new InvalidOperationException("Pointer view range has an unexpected length.");

                long sum = 0;
                for (var i = 0; i < view.Length; i++)
                    sum += view[i];
                pointerChecksum ^= sum;
                return sum;
            }));

            long searchChecksum = 0;
            result.operations.Add(Measure("BinarySearch", searchCount, () =>
            {
                long sum = 0;
                for (var i = 0; i < searchTargets.Length; i++)
                {
                    var found = sorted.Value.BinarySearch(searchTargets[i]);
                    sum += found.Index;
                }
                searchChecksum ^= sum;
                return sum;
            }));

            var expectedHit = sorted.Value.BinarySearch(2 * (count / 2));
            var expectedMiss = sorted.Value.BinarySearch(2 * (count / 2) + 1);
            if (expectedHit.Index != count / 2 || expectedMiss.Index >= 0)
                throw new InvalidOperationException("BinarySearch correctness check failed.");

            if (main.Value.Length != count ||
                main.Value[0] != baseline[0] ||
                main.Value[count / 2] != baseline[count / 2] ||
                main.Value[count - 1] != baseline[count - 1])
                throw new InvalidOperationException("The benchmark changed the array data unexpectedly.");

            result.checksum = readChecksum ^ copyChecksum ^ pointerChecksum ^ searchChecksum;
        }

        return result;
    }

    private static CreatedArray BuildMain(
        string implementationId,
        int count,
        int capacity,
        out BenchmarkMetric metric)
    {
        var samples = new double[SampleCount];
        CreatedArray finalArray = null;

        for (var sample = 0; sample < SampleCount; sample++)
        {
            var timer = Stopwatch.StartNew();
            var created = CreateArray(implementationId, capacity);
            for (var i = 0; i < count; i++)
                created.Value.Insert(i);
            timer.Stop();

            samples[sample] = timer.Elapsed.TotalMilliseconds;
            if (sample < SampleCount - 1)
                created.Dispose();
            else
                finalArray = created;
        }

        if (finalArray == null)
            throw new InvalidOperationException("Could not create the initial benchmark array.");

        metric = CreateMetric("AppendBuild", count, samples, finalArray.Value.Length);
        if (finalArray.Value.Length != count)
            throw new InvalidOperationException("Append did not create the expected number of elements.");

        return finalArray;
    }

    private static CreatedArray CreateArray(string implementationId, int capacity)
    {
        return implementationId switch
        {
            "dynamic-size" => new CreatedArray(
                new Monsajem_Incs.Collection.Array.ArrayBased.DynamicSize.Array<int>(capacity)),
            "fixed-size" => new CreatedArray(
                new Monsajem_Incs.Collection.Array.ArrayBased.FixedSize.Array<int>(capacity)),
            "hyper-array" => new CreatedArray(
                new Monsajem_Incs.Collection.Array.ArrayBased.Hyper.Array<int>()),
            "array-huge" => new CreatedArray(
                new Monsajem_Incs.Collection.Array.ArrayBased.Hyper.ArrayHuge<int>()),
            "tree-based" => new CreatedArray(
                new Monsajem_Incs.Collection.Array.TreeBased.Array<int>()),
            "dynamic-adapter" => CreateDynamicAdapter(capacity),
            "stream-collection" => CreateStreamCollection(),
            _ => throw new ArgumentException("Unknown implementation: " + implementationId)
        };
    }

    private static CreatedArray CreateDynamicAdapter(int capacity)
    {
        var storage = new int[Math.Max(1, capacity)];
        var count = 0;
        var adapter = new DynamicArray<int>();

        adapter._GetItem = position =>
        {
            if (position < 0 || position >= count)
                throw new ArgumentOutOfRangeException(nameof(position));
            return storage[position];
        };

        adapter._SetItem = (position, value) =>
        {
            if (position < 0 || position >= count)
                throw new ArgumentOutOfRangeException(nameof(position));
            storage[position] = value;
        };

        adapter._insert = (value, position) =>
        {
            if (position < 0 || position > count)
                throw new ArgumentOutOfRangeException(nameof(position));
            if (count >= storage.Length)
                throw new InvalidOperationException("DynamicArray adapter capacity exceeded.");

            System.Array.Copy(storage, position, storage, position + 1, count - position);
            storage[position] = value;
            count++;
            adapter.Length = count;
        };

        adapter._DeleteByPosition = position =>
        {
            if (position < 0 || position >= count)
                throw new ArgumentOutOfRangeException(nameof(position));
            System.Array.Copy(storage, position + 1, storage, position, count - position - 1);
            storage[--count] = default;
            adapter.Length = count;
        };

        return new CreatedArray(adapter);
    }

    private static CreatedArray CreateStreamCollection()
    {
        var stream = new MemoryStream();
        return new CreatedArray(
            new Monsajem_Incs.Collection.StreamCollection<int>(stream),
            stream);
    }

    private static BenchmarkMetric Measure(string name, int operationCount, Func<long> action)
    {
        var samples = new double[SampleCount];
        long checksum = 0;

        for (var sample = 0; sample < SampleCount; sample++)
        {
            var timer = Stopwatch.StartNew();
            var sampleChecksum = action();
            timer.Stop();
            samples[sample] = timer.Elapsed.TotalMilliseconds;
            checksum ^= sampleChecksum;
        }

        return CreateMetric(name, operationCount, samples, checksum);
    }

    private static BenchmarkMetric CreateMetric(
        string name,
        int operationCount,
        double[] samples,
        long checksum)
    {
        var ordered = (double[])samples.Clone();
        System.Array.Sort(ordered);
        var median = ordered[ordered.Length / 2];

        return new BenchmarkMetric
        {
            name = name,
            elapsedMilliseconds = Math.Round(median, 3),
            samples = samples.Length,
            operationCountPerSample = operationCount,
            nanosecondsPerOperation = operationCount == 0
                ? 0
                : Math.Round(median * 1_000_000d / operationCount, 2),
            checksum = checksum
        };
    }

    private static string GetImplementationName(string id)
    {
        return id switch
        {
            "dynamic-size" => "Dynamic-size array",
            "fixed-size" => "Fixed-capacity array",
            "hyper-array" => "Segmented Hyper.Array",
            "array-huge" => "ArrayHuge (segmented preset)",
            "tree-based" => "Tree-based array",
            "dynamic-adapter" => "Delegate-backed DynamicArray",
            "stream-collection" => "Serialized StreamCollection",
            _ => id
        };
    }

    private static string GetOption(string[] args, string name)
    {
        for (var i = 0; i < args.Length - 1; i++)
            if (string.Equals(args[i], name, StringComparison.OrdinalIgnoreCase))
                return args[i + 1];
        return null;
    }

    private sealed class CreatedArray : IDisposable
    {
        private readonly IDisposable resource;

        public CreatedArray(ArrayInterface value, IDisposable resource = null)
        {
            Value = value ?? throw new ArgumentNullException(nameof(value));
            this.resource = resource;
        }

        public ArrayInterface Value { get; }

        public void Dispose()
        {
            resource?.Dispose();
        }
    }
}

internal sealed class BenchmarkResult
{
    public string implementationId { get; set; }
    public string implementation { get; set; }
    public int recordCount { get; set; }
    public string status { get; set; }
    public double buildMilliseconds { get; set; }
    public List<BenchmarkMetric> operations { get; set; } = new();
    public long checksum { get; set; }
    public string error { get; set; }
    public string completedUtc { get; set; }
}

internal sealed class BenchmarkMetric
{
    public string name { get; set; }
    public double elapsedMilliseconds { get; set; }
    public int samples { get; set; }
    public int operationCountPerSample { get; set; }
    public double nanosecondsPerOperation { get; set; }
    public long checksum { get; set; }
}
