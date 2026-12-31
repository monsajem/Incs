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

            using var binaryMutation = CreateArray(implementationId, checked(count + insertCount + 32));
            for (var i = 0; i < count; i++)
                binaryMutation.Value.Insert(i * 2);

            var binaryValues = new int[insertCount];
            var selectedBinaryValues = new HashSet<int>();
            for (var i = 0; i < insertCount; i++)
            {
                int value;
                do
                {
                    value = checked(random.Next(count) * 2 + 1);
                } while (!selectedBinaryValues.Add(value));
                binaryValues[i] = value;
            }

            var binaryOldValues = new int[insertCount];
            var selectedBinaryOldValues = new HashSet<int>();
            for (var i = 0; i < insertCount; i++)
            {
                int value;
                do
                {
                    value = checked(random.Next(count) * 2);
                } while (!selectedBinaryOldValues.Add(value));
                binaryOldValues[i] = value;
            }

            result.operations.Add(Measure("RandomIndexRead", readCount, () =>
            {
                long sum = 0;
                for (var i = 0; i < readIndexes.Length; i++)
                    sum += main.Value[readIndexes[i]];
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

            var baseline = main.Value.ToArray();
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

                EnsureSameData(main.Value, baseline, "Random insert/delete");
            }

            result.operations.Add(CreateMetric("RandomInsert", insertCount, insertSamples, insertChecksum));
            result.operations.Add(CreateMetric("RandomDeleteInsertedItems", insertCount, deleteInsertedSamples, main.Value.Length));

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

                EnsureSameData(main.Value, baseline, "Random deletion restoration");
            }

            result.operations.Add(CreateMetric("RandomDelete", insertCount, deleteSamples, deleteChecksum));

            result.operations.Add(Measure("ToArrayCopy", count, () =>
            {
                var copy = main.Value.ToArray();
                if (copy.Length != count)
                    throw new InvalidOperationException("ToArray returned an unexpected length.");
                return copy[count / 2];
            }));

            result.operations.Add(Measure("BrowseProjection", count, () =>
            {
                var projected = main.Value.Browse(value => value ^ 0x5A5A5A5A);
                long sum = 0;
                for (var i = 0; i < projected.Length; i++)
                    sum += projected[i];
                return sum;
            }));

            result.operations.Add(Measure("PredicateCount", count, () =>
                main.Value.Count(value => (value & 1) == 0)));

            var rangeStart = count / 4;
            var rangeLength = Math.Max(1, count / 2);
            var rangeEnd = rangeStart + rangeLength - 1;
            result.operations.Add(Measure("RangeCopyAndTraversal", rangeLength, () =>
            {
                var range = main.Value.FromTo(rangeStart, rangeEnd);
                if (range.Length != rangeLength)
                    throw new InvalidOperationException("FromTo returned an unexpected range length.");

                long sum = 0;
                foreach (var value in range)
                    sum += value;
                return sum;
            }));

            var querySkip = count / 4;
            var queryTake = Math.Max(1, count / 2);
            var query = ArrayQueryableExtensions.AsQueryable(main.Value)
                .Select(value => value ^ 0x13579BDF)
                .Skip(querySkip)
                .Take(queryTake);
            result.operations.Add(Measure("QueryablePipeline", queryTake, () =>
            {
                long sum = 0;
                var seen = 0;
                foreach (var value in query)
                {
                    sum += value;
                    seen++;
                }
                if (seen != queryTake)
                    throw new InvalidOperationException("Queryable returned an unexpected result count.");
                return sum;
            }));

            var skip = count / 4;
            result.operations.Add(Measure("PointerViewTraversal", Math.Max(1, count - 2 * skip), () =>
            {
                PointerArray pointer = main.Value.ToPointer();
                var view = pointer.Reverse().SkipFirst(skip).SkipLast(skip);
                if (view.Length != count - 2 * skip)
                    throw new InvalidOperationException("Pointer view range has an unexpected length.");

                long sum = 0;
                for (var i = 0; i < view.Length; i++)
                    sum += view[i];
                return sum;
            }));

            result.operations.Add(Measure("BinarySearch", searchCount, () =>
            {
                long sum = 0;
                for (var i = 0; i < searchTargets.Length; i++)
                {
                    var found = sorted.Value.BinarySearch(searchTargets[i]);
                    sum += found.Index;
                }
                return sum;
            }));

            var expectedHit = sorted.Value.BinarySearch(2 * (count / 2));
            var expectedMiss = sorted.Value.BinarySearch(2 * (count / 2) + 1);
            if (expectedHit.Index != count / 2 || expectedMiss.Index >= 0)
                throw new InvalidOperationException("BinarySearch correctness check failed.");

            _ = binaryMutation.Value.BinaryInsert(binaryValues[0]);
            _ = binaryMutation.Value.BinaryDelete(binaryValues[0]);
            _ = binaryMutation.Value.BinaryUpdate(binaryOldValues[0], binaryValues[0]);
            _ = binaryMutation.Value.BinaryUpdate(binaryValues[0], binaryOldValues[0]);

            var binaryInsertSamples = new double[SampleCount];
            var binaryDeleteSamples = new double[SampleCount];
            long binaryInsertChecksum = 0;
            long binaryDeleteChecksum = 0;
            for (var sample = 0; sample < SampleCount; sample++)
            {
                var insertSucceeded = true;
                var insertTimer = Stopwatch.StartNew();
                for (var i = 0; i < insertCount; i++)
                {
                    var index = binaryMutation.Value.BinaryInsert(binaryValues[i]);
                    binaryInsertChecksum += index;
                    if (index < 0)
                        insertSucceeded = false;
                }
                insertTimer.Stop();
                binaryInsertSamples[sample] = insertTimer.Elapsed.TotalMilliseconds;

                if (!insertSucceeded || binaryMutation.Value.Length != count + insertCount)
                    throw new InvalidOperationException("BinaryInsert correctness check failed.");

                var deleteSucceeded = true;
                var deleteTimer = Stopwatch.StartNew();
                for (var i = 0; i < insertCount; i++)
                {
                    var deleted = binaryMutation.Value.BinaryDelete(binaryValues[i]);
                    binaryDeleteChecksum += deleted.Index;
                    if (deleted.Index < 0 || deleted.Value != binaryValues[i])
                        deleteSucceeded = false;
                }
                deleteTimer.Stop();
                binaryDeleteSamples[sample] = deleteTimer.Elapsed.TotalMilliseconds;

                if (!deleteSucceeded || binaryMutation.Value.Length != count)
                    throw new InvalidOperationException("BinaryDelete correctness check failed.");
            }

            result.operations.Add(CreateMetric("BinaryInsert", insertCount, binaryInsertSamples, binaryInsertChecksum));
            result.operations.Add(CreateMetric("BinaryDelete", insertCount, binaryDeleteSamples, binaryDeleteChecksum));

            var binaryUpdateSamples = new double[SampleCount];
            long binaryUpdateChecksum = 0;
            for (var sample = 0; sample < SampleCount; sample++)
            {
                var updateSucceeded = true;
                var updateTimer = Stopwatch.StartNew();
                for (var i = 0; i < insertCount; i++)
                {
                    var updated = binaryMutation.Value.BinaryUpdate(binaryOldValues[i], binaryValues[i]);
                    binaryUpdateChecksum += updated.OldIndex + updated.NewIndex;
                    if (updated.OldIndex < 0 || updated.NewIndex < 0)
                        updateSucceeded = false;
                }
                updateTimer.Stop();
                binaryUpdateSamples[sample] = updateTimer.Elapsed.TotalMilliseconds;

                if (!updateSucceeded || binaryMutation.Value.Length != count)
                    throw new InvalidOperationException("BinaryUpdate correctness check failed.");

                for (var i = insertCount - 1; i >= 0; i--)
                {
                    var restored = binaryMutation.Value.BinaryUpdate(binaryValues[i], binaryOldValues[i]);
                    if (restored.OldIndex < 0 || restored.NewIndex < 0)
                        throw new InvalidOperationException("BinaryUpdate restoration failed.");
                }

                if (binaryMutation.Value.Length != count)
                    throw new InvalidOperationException("BinaryUpdate restoration changed the collection length.");
            }

            result.operations.Add(CreateMetric("BinaryUpdate", insertCount, binaryUpdateSamples, binaryUpdateChecksum));
            EnsureSortedEven(binaryMutation.Value, count, "Binary operation restoration");

            EnsureSameData(main.Value, baseline, "Final array validation");

            result.checksum = result.operations.Aggregate(0L, (value, metric) => value ^ metric.checksum);
        }

        return result;
    }

    private static void EnsureSameData(ArrayInterface actual, int[] expected, string stage)
    {
        if (actual.Length != expected.Length)
            throw new InvalidOperationException(stage + " changed the collection length.");

        for (var i = 0; i < expected.Length; i++)
            if (actual[i] != expected[i])
                throw new InvalidOperationException(stage + " changed element at index " + i + ".");
    }

    private static void EnsureSortedEven(ArrayInterface actual, int expectedCount, string stage)
    {
        if (actual.Length != expectedCount)
            throw new InvalidOperationException(stage + " changed the sorted collection length.");

        var expectedValue = 0;
        foreach (var value in actual)
        {
            if (value != expectedValue)
                throw new InvalidOperationException(stage + " changed the sorted value at position " + (expectedValue / 2) + ".");
            expectedValue += 2;
        }
    }

    private static CreatedArray BuildMain(
        string implementationId,
        int count,
        int capacity,
        out BenchmarkMetric metric)
    {
        var samples = new double[SampleCount];
        CreatedArray finalArray = null;

        using (var warmup = CreateArray(implementationId, 256))
        {
            for (var i = 0; i < 128; i++)
                warmup.Value.Insert(i);
            for (var i = 0; i < 16; i++)
                warmup.Value.DeleteByPosition(i);
        }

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
            "multiplier-size" => CreateMultiplierArray(),
            "hyper-array" => new CreatedArray(
                new Monsajem_Incs.Collection.Array.ArrayBased.Hyper.Array<int>()),
            "array-huge" => new CreatedArray(
                new Monsajem_Incs.Collection.Array.ArrayBased.Hyper.ArrayHuge<int>()),
            "tree-based" => new CreatedArray(
                new Monsajem_Incs.Collection.Array.TreeBased.Array<int>()),
            "b-tree-based" => new CreatedArray(
                new Monsajem_Incs.Collection.Array.BTreeBased.Array<int>()),
            "dynamic-adapter" => CreateDynamicAdapter(capacity),
            _ => throw new ArgumentException("Unknown implementation: " + implementationId)
        };
    }

    private static CreatedArray CreateMultiplierArray()
    {
        var assembly = typeof(Monsajem_Incs.Collection.Array.ArrayBased.DynamicSize.Array<int>).Assembly;
        var openType = assembly.GetType(
            "Monsajem_Incs.Collection.Array.ArrayBased.MultiplierSize.Array`1",
            throwOnError: true)!;
        var closedType = openType.MakeGenericType(typeof(int));
        var instance = Activator.CreateInstance(closedType, nonPublic: true);

        if (instance is not ArrayInterface array)
            throw new InvalidOperationException("MultiplierSize.Array<int> does not implement the shared IArray<int> base.");

        return new CreatedArray(array);
    }

    private static CreatedArray CreateDynamicAdapter(int capacity)
    {
        var storage = new int[Math.Max(1, capacity)];
        var count = 0;
        var adapter = new DynamicArray<int>();
        adapter.MakeSameNew = () => CreateDynamicAdapter(capacity).Value;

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

    private static BenchmarkMetric Measure(string name, int operationCount, Func<long> action)
    {
        var samples = new double[SampleCount];
        long checksum = 0;

        // Warm up JIT compilation and one-time query/iterator setup outside the timed samples.
        _ = action();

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
            "multiplier-size" => "Multiplier-size array (internal, reflection-created)",
            "hyper-array" => "Segmented Hyper.Array",
            "array-huge" => "ArrayHuge (segmented preset)",
            "tree-based" => "Tree-based array (AVL)",
            "b-tree-based" => "B+ tree-based array",
            "dynamic-adapter" => "Delegate-backed DynamicArray",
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
