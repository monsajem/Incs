using System.Linq;
using Monsajem_Incs.Database.Base;

namespace totalDB_Test;

internal static class SecondaryIndexTests
{
    private static Row R(string id, string group) =>
        new() { Id = id, Name = id, Group = group, Email = id + "@test.invalid" };

    public static void NonUniqueIndex()
    {
        var table = DbFactory.Create<Row, string>(row => row.Id);
        table.Insert(new[] { R("d", "x"), R("a", "y"), R("c", "x"), R("b", "y") });

        var byGroup = table.MakeKey(row => row.Group);
        Check.SequenceEqual(new[] { "x", "x", "y", "y" }, byGroup.KeysInfo.Keys.ToArray());
        Check.Equal(4, byGroup.Length);

        // Duplicate secondary keys are distinct occurrences and must still map
        // to the correct primary records during indexed enumeration.
        Check.SequenceEqual(new[] { "c", "d", "a", "b" },
            byGroup.Select(item => item.Value.Id).ToArray());
        Check.Equal("x", byGroup[0].Key);
        Check.Equal("c", byGroup[0].Value.Id);
        Check.Equal("d", byGroup[1].Value.Id);
        Check.Equal(0, byGroup.PositionOfEqualOrAfter("x"));
        Check.Equal(2, byGroup.PositionOfAfter("x"));
        Check.Equal(1, byGroup.PositionOfEqualOrBefore("x"));

        table.Insert(R("e", "x"));
        Check.SequenceEqual(new[] { "c", "d", "e", "a", "b" },
            byGroup.Select(item => item.Value.Id).ToArray());

        table.Update("d", row => row.Group = "y");
        Check.SequenceEqual(new[] { "c", "e", "a", "b", "d" },
            byGroup.Select(item => item.Value.Id).ToArray());

        table.Delete("a");
        Check.SequenceEqual(new[] { "c", "e", "b", "d" },
            byGroup.Select(item => item.Value.Id).ToArray());

        // Moving a primary key must also reorder rows within a duplicate
        // secondary-key group, even though the secondary key itself is stable.
        table.Update("e", row => row.Id = "bb");
        Check.SequenceEqual(new[] { "bb", "c", "b", "d" },
            byGroup.Select(item => item.Value.Id).ToArray());
        Check.Equal("bb", byGroup[0].Value.Id);
        Check.Equal("c", byGroup[1].Value.Id);

        Check.Throws<NotSupportedException>(() => byGroup.Insert(R("read-only", "x")));
        Check.Throws<NotSupportedException>(() => byGroup.Update("x", row => row.Name = "not allowed"));
        Check.Throws<NotSupportedException>(() => byGroup.Delete("x"));
    }

    public static void UniqueIndexAndGuards()
    {
        var table = DbFactory.Create<Row, string>(row => row.Id);
        table.Insert(new[] { R("a", "x"), R("b", "y") });

        var uniqueGroup = table.MakeUniqueKey(row => row.Group);
        Check.SequenceEqual(new[] { "x", "y" }, uniqueGroup.KeysInfo.Keys.ToArray());

        Check.Throws<InvalidOperationException>(() => table.Insert(R("c", "x")));
        Check.Equal(2, table.Length);
        Check.Throws<InvalidOperationException>(() => table.Update("b", row => row.Group = "x"));
        Check.Equal("y", table["b"].Value.Group);

        table.Update("b", row => row.Group = "z");
        Check.SequenceEqual(new[] { "x", "z" }, uniqueGroup.KeysInfo.Keys.ToArray());
        table.Delete("a");
        Check.SequenceEqual(new[] { "z" }, uniqueGroup.KeysInfo.Keys.ToArray());

        var duplicateSource = DbFactory.Create<Row, string>(row => row.Id);
        duplicateSource.Insert(new[] { R("one", "same"), R("two", "same") });
        Check.Throws<InvalidOperationException>(() => duplicateSource.MakeUniqueKey(row => row.Group));

        var anotherIndex = table.MakeKey(row => row.Name);
        Check.Throws<NotSupportedException>(() => anotherIndex.MakeKey(row => row.Email));
        var subset = table.GetItems(new[] { "b" });
        Check.Throws<NotSupportedException>(() => subset.MakeKey(row => row.Name));

        Check.Throws<NotSupportedException>(() => uniqueGroup.AsValueQueryable());
        Check.Throws<NotSupportedException>(() => uniqueGroup.AsQueryable());
    }
}
