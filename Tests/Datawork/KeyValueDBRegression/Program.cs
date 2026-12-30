using Monsajem_Incs.Database.KeyValue.DirBased;

internal static class Program
{
    private sealed class Record
    {
        public int Id;
        public string Payload;
    }

    private static int Main()
    {
        var root = Path.Combine(
            Path.GetTempPath(),
            "Monsajem-KeyValueDB-Regression",
            Guid.NewGuid().ToString("N"));
        var initialPath = Path.Combine(root, "initial");
        var reopenedPath = Path.Combine(root, "reopened");

        var expected = new Dictionary<int, string>
        {
            [2] = "record-2",
            [106] = "record-106",
            [20] = "record-20",
            [124] = "record-124",
            [5200] = "record-5200",
            [5304] = "record-5304",
            [0] = "record-0",
            [1] = "record-1"
        };

        try
        {
            using (var table = new Table<Record, int>(
                initialPath,
                record => record.Id,
                IsUpdatAble: false))
            {
                foreach (var pair in expected)
                {
                    var id = pair.Key;
                    var payload = pair.Value;

                    table.Insert(record =>
                    {
                        record.Id = id;
                        record.Payload = payload;
                    });
                }

                foreach (var pair in expected)
                    AssertRecord(table, pair.Key, pair.Value);

                table.Update(2, record => record.Payload = "updated-2");
                expected[2] = "updated-2";

                table.Delete(new Record { Id = 106 });
                expected.Remove(106);
            }

            // Use a different table name because TableFinder keeps registered table
            // names for the lifetime of the process. The files are moved unchanged.
            Directory.Move(initialPath, reopenedPath);

            // Reopen immediately: Dispose must have stopped the periodic writer
            // and completed the final K-index save before returning.
            using (var reopened = new Table<Record, int>(
                reopenedPath,
                record => record.Id,
                IsUpdatAble: false))
            {
                foreach (var pair in expected)
                    AssertRecord(reopened, pair.Key, pair.Value);

                if (reopened.GetItemOrDefaultItem(106) is not null)
                    throw new InvalidOperationException("Deleted record 106 was restored after reopening.");
            }

            Console.WriteLine("KeyValueDB regression tests passed.");
            return 0;
        }
        finally
        {
            if (Directory.Exists(root))
                Directory.Delete(root, recursive: true);
        }
    }

    private static void AssertRecord(Table<Record, int> table, int id, string expectedPayload)
    {
        var item = table.GetItemOrDefaultItem(id);
        if (item is null ||
            item.Value.Id != id ||
            item.Value.Payload != expectedPayload)
        {
            throw new InvalidOperationException(
                $"KeyValueDB returned an incorrect record for key {id}; " +
                $"expected payload '{expectedPayload}'.");
        }
    }
}