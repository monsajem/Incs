using System.Collections.Concurrent;
using System.Linq;
using Monsajem_Incs.Collection.Array.Base;
using Monsajem_Incs.Database.Base;
using Monsajem_Incs.Database.Register;

namespace totalDB_Test;

internal static class Check
{
    public static void True(bool value, string message = "Expected true.")
    {
        if (!value) throw new InvalidOperationException(message);
    }

    public static void False(bool value, string message = "Expected false.") =>
        True(!value, message);

    public static void Null(object value, string message = "Expected null.") =>
        True(value == null, message);

    public static void NotNull(object value, string message = "Expected a non-null value.") =>
        True(value != null, message);

    public static void Same(object expected, object actual, string message = null)
    {
        if (!ReferenceEquals(expected, actual))
            throw new InvalidOperationException(message ?? "Expected the same object reference.");
    }

    public static void Equal<T>(T expected, T actual, string message = null)
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
            throw new InvalidOperationException(message ??
                $"Expected <{expected}> but got <{actual}>.");
    }

    public static void SequenceEqual<T>(IEnumerable<T> expected, IEnumerable<T> actual, string message = null)
    {
        var left = expected.ToArray();
        var right = actual.ToArray();
        if (!left.SequenceEqual(right))
            throw new InvalidOperationException(message ??
                $"Sequences differ. Expected [{string.Join(", ", left)}], got [{string.Join(", ", right)}].");
    }

    public static TException Throws<TException>(Action action, string message = null)
        where TException : Exception
    {
        try { action(); }
        catch (TException error) { return error; }
        catch (Exception error)
        {
            throw new InvalidOperationException(
                message ?? $"Expected {typeof(TException).Name}, got {error.GetType().Name}.", error);
        }

        throw new InvalidOperationException(message ?? $"Expected {typeof(TException).Name}, but no exception was thrown.");
    }

    public static async Task<TException> ThrowsAsync<TException>(Func<Task> action, string message = null)
        where TException : Exception
    {
        try { await action().ConfigureAwait(false); }
        catch (TException error) { return error; }
        catch (Exception error)
        {
            throw new InvalidOperationException(
                message ?? $"Expected {typeof(TException).Name}, got {error.GetType().Name}.", error);
        }

        throw new InvalidOperationException(message ?? $"Expected {typeof(TException).Name}, but no exception was thrown.");
    }
}

internal sealed class TestSuite
{
    private readonly List<(string Name, Func<Task> Run)> _tests = new();

    public void Add(string name, Action run) =>
        _tests.Add((name, () => { run(); return Task.CompletedTask; }));

    public void Add(string name, Func<Task> run) => _tests.Add((name, run));

    public async Task<int> RunAsync()
    {
        var failed = new List<(string Name, Exception Error)>();
        var passed = 0;

        Console.WriteLine($"DatabaseInterface totalDB_Test — {_tests.Count} test groups");
        Console.WriteLine(new string('=', 72));

        foreach (var test in _tests)
        {
            Console.WriteLine($"[RUN ] {test.Name}");
            try
            {
                await test.Run().WaitAsync(TimeSpan.FromSeconds(45)).ConfigureAwait(false);
                passed++;
                Console.WriteLine($"[PASS] {test.Name}");
            }
            catch (Exception error)
            {
                failed.Add((test.Name, error));
                Console.WriteLine($"[FAIL] {test.Name}: {error.GetType().Name}: {error.Message}");

                // A stuck asynchronous test must not leave the entire CI job
                // waiting indefinitely. Stop after a timeout so any pending
                // background operation cannot contaminate later test groups.
                if (error is TimeoutException)
                    break;
            }
        }

        Console.WriteLine(new string('-', 72));
        Console.WriteLine($"Passed: {passed}   Failed: {failed.Count}   Total: {_tests.Count}");

        if (failed.Count > 0)
        {
            Console.WriteLine();
            foreach (var item in failed)
            {
                Console.WriteLine($"--- {item.Name} ---");
                Console.WriteLine(item.Error);
            }
            return 1;
        }

        return 0;
    }
}

internal static class DbFactory
{
    public static Table<TValue, TKey> Create<TValue, TKey>(
        Func<TValue, TKey> getKey,
        bool updateAble = false)
        where TKey : IComparable<TKey>
    {
        // DynamicArray is a callback-backed adapter, not an owning collection.
        // Match the existing Queryable test fixture: keep records in a List and
        // explicitly connect read/write/insert/delete operations to that storage.
        var storage = new List<(TValue Value, ulong UpdateCode)>();
        var items = new DynamicArray<(TValue Value, ulong UpdateCode)>();

        items._GetItem = position => storage[position];
        items._SetItem = (position, value) => storage[position] = value;
        items._DeleteByPosition = position =>
        {
            storage.RemoveAt(position);
            items.Length--;
        };
        items._insert = (value, position) =>
        {
            storage.Insert(position, value);
            items.Length++;
        };

        return new Table<TValue, TKey>(
            items,
            new MemoryRegister<ulong>(),
            getKey,
            updateAble);
    }
}

public sealed class Row
{
    public string Id;
    public string Name;
    public string Group;
    public string Email;
}

public sealed class NumberRow
{
    // A public instance field is intentional: the Queryable range optimizer
    // only pushes predicates over a direct field selector into the key index.
    public long Id;
    public string Name;
    public int Rank { get; set; }
}

public sealed class ParentAwareRow : IFactualyData
{
    public string Id;
    public object Parent { get; set; }
}

public sealed class Person
{
    public string Id;
    public PartOfTable<Book, string> Books;
    public PartOfTable<Tag, string> Tags;
    public PartOfTable<Badge, string>.RelationItem Badge;
}

public sealed class Book
{
    public string Id;
    public PartOfTable<Person, string>.RelationItem Person;
}

public sealed class Tag
{
    public string Id;
    public PartOfTable<Person, string> People;
}

public sealed class Badge
{
    public string Id;
    public PartOfTable<Person, string>.RelationItem Employee;
}
