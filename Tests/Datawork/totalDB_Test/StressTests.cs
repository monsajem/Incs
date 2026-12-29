using System.Collections.Concurrent;
using System.Linq;
using System.Threading;
using Monsajem_Incs.Database.Base;

namespace totalDB_Test;

internal static class StressTests
{
    private static Row R(string id, string name = null) =>
        new() { Id = id, Name = name ?? id, Group = "g", Email = id + "@test.invalid" };

    public static void RandomizedStateMachine()
    {
        var table = DbFactory.Create<Row, string>(row => row.Id);
        var expected = new SortedDictionary<string, string>(StringComparer.CurrentCulture);
        var random = new Random(0x51A7);
        var nextId = 0;

        for (var operation = 0; operation < 1800; operation++)
        {
            var choice = random.Next(100);
            if (expected.Count == 0 || choice < 42)
            {
                var id = "k" + (nextId++).ToString("D6");
                var name = "insert-" + operation;
                table.Insert(R(id, name));
                expected.Add(id, name);
            }
            else if (choice < 78)
            {
                var oldKey = expected.Keys.ElementAt(random.Next(expected.Count));
                var newKey = "k" + (nextId++).ToString("D6");
                var name = "update-" + operation;
                table.Update(oldKey, row => { row.Id = newKey; row.Name = name; });
                expected.Remove(oldKey);
                expected.Add(newKey, name);
            }
            else
            {
                var key = expected.Keys.ElementAt(random.Next(expected.Count));
                table.Delete(key);
                expected.Remove(key);
            }

            if (operation % 23 == 0 || operation == 1799)
            {
                Check.SequenceEqual(expected.Keys, table.KeysInfo.Keys.ToArray(),
                    "The primary sorted key index diverged from the reference model.");
                foreach (var item in expected)
                    Check.Equal(item.Value, table.GetItem(item.Key).Value.Name);
                Check.Equal(expected.Count, table.Length);
            }
        }
    }

    public static void ParallelOperations()
    {
        const int count = 1200;
        var table = DbFactory.Create<Row, string>(row => row.Id);

        Parallel.For(0, count, i =>
        {
            var id = "p" + i.ToString("D5");
            table.Insert(R(id));
        });
        Check.Equal(count, table.Length);

        Parallel.For(0, count, i =>
        {
            var id = "p" + i.ToString("D5");
            table.Update(id, row => row.Name = "updated-" + i);
        });

        Parallel.For(0, count, i =>
        {
            var id = "p" + i.ToString("D5");
            Check.Equal(id, table.GetItem(id).Value.Id);
            Check.Equal("updated-" + i, table.GetItem(id).Value.Name);
        });

        // Competing inserts for the same unique key must yield exactly one
        // committed record; all other callers must receive the duplicate error.
        var duplicateTable = DbFactory.Create<Row, string>(row => row.Id);
        var inserted = 0;
        var rejected = 0;
        Parallel.For(0, 64, _ =>
        {
            try
            {
                duplicateTable.Insert(R("one-key"));
                Interlocked.Increment(ref inserted);
            }
            catch (InvalidOperationException)
            {
                Interlocked.Increment(ref rejected);
            }
        });

        Check.Equal(1, inserted);
        Check.Equal(63, rejected);
        Check.Equal(1, duplicateTable.Length);
        Check.Equal("one-key", duplicateTable[0].Value.Id);
    }
}
