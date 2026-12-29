using System.Linq;
using System.Linq.Expressions;
using Monsajem_Incs.Database.Base;

namespace totalDB_Test;

internal static class QueryableTests
{
    private static NumberRow R(long id, int rank = 0) =>
        new() { Id = id, Name = "row-" + id, Rank = rank };

    public static void QueryableContracts()
    {
        var table = DbFactory.Create<NumberRow, long>(row => row.Id);
        for (long id = 0; id < 100; id++)
            table.Insert(R(id, (int)(id % 7)));

        // No-argument AsQueryable keeps the established ValueInfo element type.
        var infos = table.AsQueryable().Where(item => item.Value.Id >= 90).ToArray();
        Check.SequenceEqual(new long[] { 90, 91, 92, 93, 94, 95, 96, 97, 98, 99 },
            infos.Select(item => item.Value.Id));
        Check.True(infos.All(item => item.Parent == table));

        // AsValueQueryable is the explicit raw-value query entry point.
        Check.SequenceEqual(new long[] { 5, 6, 7 },
            table.AsValueQueryable().Where(row => row.Id >= 5 && row.Id <= 7)
                .Select(row => row.Id));

        var byPrimaryKey = table.AsQueryable(row => row.Id);
        Check.SequenceEqual(new long[] { 10, 11, 12, 13, 14, 15 },
            byPrimaryKey.Where(row => row.Id >= 10 && row.Id < 16)
                .Select(row => row.Id));

        Check.SequenceEqual(new long[] { 20, 21, 22 },
            byPrimaryKey.Where(row => 20L <= row.Id && row.Id <= 22L)
                .Select(row => row.Id));

        Check.SequenceEqual(new long[] { 35 },
            byPrimaryKey.Where(row => row.Id == 35L).Select(row => row.Id));

        Check.Equal(0, byPrimaryKey.Where(row => row.Id > 80L && row.Id < 20L).Count());

        // Captured values, non-key fields, property accessors and OR predicates
        // must retain normal LINQ semantics rather than being partially pushed.
        long capturedMinimum = 96;
        Check.SequenceEqual(new long[] { 96, 97, 98, 99 },
            byPrimaryKey.Where(row => row.Id >= capturedMinimum).Select(row => row.Id));

        Check.SequenceEqual(new long[] { 0, 7, 14, 21, 28 },
            byPrimaryKey.Where(row => row.Rank == 0 && row.Id < 29)
                .Select(row => row.Id));

        Check.SequenceEqual(new long[] { 1, 2, 3 },
            byPrimaryKey.Where(row => row.Id == 1 || row.Id == 2 || row.Id == 3)
                .Select(row => row.Id));

        // Deferred execution: the query is created first, and enumerated only
        // after another item has been inserted.
        var deferred = byPrimaryKey.Where(row => row.Id >= 100);
        table.Insert(R(100));
        Check.SequenceEqual(new long[] { 100 }, deferred.Select(row => row.Id));

        Check.Throws<ArgumentNullException>(() =>
            table.AsQueryable((Expression<Func<NumberRow, long>>)null));
    }

    public static void SubsetsAndUnsupportedSources()
    {
        var table = DbFactory.Create<NumberRow, long>(row => row.Id);
        for (long id = 1; id <= 6; id++) table.Insert(R(id));

        var subset = table.GetItems(new long[] { 2, 4, 6 });
        Check.SequenceEqual(new long[] { 2, 4, 6 },
            subset.AsValueQueryable().Select(row => row.Id));
        Check.SequenceEqual(new long[] { 4, 6 },
            subset.AsQueryable(row => row.Id).Where(row => row.Id >= 4)
                .Select(row => row.Id));

        var secondary = table.MakeKey(row => row.Rank);
        Check.Throws<NotSupportedException>(() => secondary.AsQueryable());
        Check.Throws<NotSupportedException>(() => secondary.AsValueQueryable());
        Check.Throws<NotSupportedException>(() => secondary.AsQueryable(row => row.Rank));
    }
}
