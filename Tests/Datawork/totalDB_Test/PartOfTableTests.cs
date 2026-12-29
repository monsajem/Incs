using System.Linq;
using Monsajem_Incs.Database.Base;

namespace totalDB_Test;

internal static class PartOfTableTests
{
    private static Row R(string id) =>
        new() { Id = id, Name = "name-" + id, Group = "group-" + id };

    public static void MembershipAndUnderlyingDelete()
    {
        var table = DbFactory.Create<Row, string>(row => row.Id);
        table.Insert(new[] { R("a"), R("b"), R("c"), R("d") });

        var view = table.GetItems(new[] { "c", "a" });
        Check.SequenceEqual(new[] { "a", "c" }, view.KeysInfo.Keys.ToArray());
        Check.Equal(2, view.Length);

        var removedPosition = view.Ignore("a");
        Check.True(removedPosition >= 0);
        Check.False(view.IsExist("a"));
        Check.True(table.IsExist("a"), "Ignore removes membership only, not the underlying row.");

        var missingPosition = view.Ignore("missing");
        Check.True(missingPosition < 0);
        Check.Equal(1, view.Length);

        view.Accept("b");
        Check.SequenceEqual(new[] { "b", "c" }, view.KeysInfo.Keys.ToArray());
        Check.Throws<InvalidOperationException>(() => view.Accept("b"));
        Check.Throws<InvalidOperationException>(() => view.Accept("not-in-parent"));
        Check.Throws<ArgumentOutOfRangeException>(() => view.DeleteUnderlyingRecord("a"));

        // The Table.Delete inherited by a PartOfTable deletes membership only.
        view.Delete("c");
        Check.False(view.IsExist("c"));
        Check.True(table.IsExist("c"));

        view.Accept("c");
        view.DeleteUnderlyingRecord("b");
        Check.False(table.IsExist("b"));
        Check.False(view.IsExist("b"));

        view.DeleteUnderlyingRecord(new[] { "c" });
        Check.False(table.IsExist("c"));
        Check.False(view.IsExist("c"));

        // No-argument form deletes every row still represented in this view.
        view.Accept("a");
        view.Accept("d");
        view.DeleteUnderlyingRecord();
        Check.False(table.IsExist("a"));
        Check.False(table.IsExist("d"));
        Check.Equal(0, view.Length);
        Check.Equal(0, table.Length);
    }

    public static void NestedViewsAndRootChanges()
    {
        var table = DbFactory.Create<Row, string>(row => row.Id);
        table.Insert(new[] { R("a"), R("b"), R("c"), R("d") });

        var parentView = table.GetItems(new[] { "a", "b", "c" });
        var nestedView = parentView.GetItems(new[] { "a", "b" });

        parentView.Ignore("a");
        Check.False(nestedView.IsExist("a"),
            "Ignoring a member from a parent view must propagate to nested views.");
        Check.True(table.IsExist("a"));

        // A primary-key rename performed through the root table must update
        // every view that contains the old key.
        table.Update("b", row => row.Id = "z");
        Check.False(parentView.IsExist("b"));
        Check.False(nestedView.IsExist("b"));
        Check.True(parentView.IsExist("z"));
        Check.True(nestedView.IsExist("z"));

        // A real root deletion also removes the key from all descendant views.
        table.Delete("c");
        Check.False(parentView.IsExist("c"));
        Check.False(table.IsExist("c"));

        Check.Throws<ArgumentOutOfRangeException>(
            () => table.GetItems(new[] { "missing" }));
        Check.Throws<ArgumentException>(
            () => table.GetItems(new[] { "a", "a" }));

        var byGroup = table.MakeKey(row => row.Group);
        var secondaryView = byGroup.GetItems(new[] { "group-b" });
        Check.Throws<NotSupportedException>(
            () => secondaryView.DeleteUnderlyingRecord("group-b"));
    }

    public static void UpdateAbleTracking()
    {
        var table = DbFactory.Create<Row, string>(row => row.Id, updateAble: true);
        table.Insert(new[] { R("a"), R("b") });

        var view = table.GetItems(new[] { "a" });
        Check.NotNull(view.UpdateAble);
        Check.NotNull(view.UpdateAble["a"]);
        Check.Null(view.UpdateAble["b"]);

        view.Accept("b");
        Check.NotNull(view.UpdateAble["b"]);
        view.Ignore("a");
        Check.Null(view.UpdateAble["a"]);

        // Root-originated key changes must also be reflected by the subset's
        // own update stream, not just by its visible key array.
        table.Update("b", row => row.Id = "c");
        Check.False(view.IsExist("b"));
        Check.True(view.IsExist("c"));
        Check.Null(view.UpdateAble["b"]);
        Check.NotNull(view.UpdateAble["c"]);
    }
}
