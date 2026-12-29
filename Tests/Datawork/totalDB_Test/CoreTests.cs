using System.Linq;
using Monsajem_Incs.Database.Base;

namespace totalDB_Test;

internal static class CoreTests
{
    private static Row Make(string id, string name = null, string group = null) =>
        new() { Id = id, Name = name ?? id, Group = group ?? "g-" + id, Email = id + "@test.invalid" };

    public static void CrudAndBoundaries()
    {
        var table = DbFactory.Create<Row, string>(row => row.Id);

        table.Insert(Make("c"));
        table.Insert(Make("a"));
        table.Insert(Make("e"));

        Check.Equal(3, table.Length);
        Check.SequenceEqual(new[] { "a", "c", "e" }, table.KeysInfo.Keys.ToArray());
        Check.Equal("a", table[0].Value.Id);
        Check.Equal("c", table["c"].Value.Id);
        Check.Equal("e", table[Make("e")].Value.Id);
        Check.Equal("c", table.GetItem("c").Key);
        Check.Same(table, table.GetItem("c").Parent);
        Check.Equal("a", table.GetItem(row => row.Id = "a").Value.Id);
        Check.Null(table.GetItemOrDefaultItem("missing"));
        Check.True(table.IsExist("a"));
        Check.False(table.IsExist("missing"));
        Check.True(table.PositionOf("missing") < 0);
        Check.Throws<ArgumentOutOfRangeException>(() => table.GetItem("missing"));
        Check.Throws<ArgumentOutOfRangeException>(() => table.GetPosition("missing"));

        Check.Equal("c", table.GetEqualOrNextItem("b").Value.Id);
        Check.Equal("c", table.GetEqualOrNextItem("c").Value.Id);
        Check.Equal("a", table.GetEqualOrBeforeItem("b").Value.Id);
        Check.Equal("c", table.GetEqualOrBeforeItem("c").Value.Id);
        Check.Equal(1, table.PositionOfEqualOrAfter("b"));
        Check.Equal(2, table.PositionOfAfter("c"));
        // EqualOrBefore returns the last key <= the requested key.
        Check.Equal(0, table.PositionOfEqualOrBefore("b"));
        Check.Equal(-1, table.PositionOfEqualOrAfter("z"));
        Check.Equal(-1, table.PositionOfAfter("z"));
        Check.Equal(-1, table.PositionOfEqualOrBefore("0"));
        Check.Throws<ArgumentOutOfRangeException>(() => table.GetEqualOrNextItem("z"));
        Check.Throws<ArgumentOutOfRangeException>(() => table.GetEqualOrBeforeItem("0"));

        // The current implementation of GetElseItems attempts MakeSameNew on
        // the base IArray implementation, which deliberately throws. Keep this
        // limitation visible rather than silently skipping the unsupported API.
        Check.Throws<NotImplementedException>(
            () => table.GetElseItems(new[] { "c" }),
            "GetElseItems is not implemented for the current IArray base.");

        var insertedByAction = DbFactory.Create<Row, string>(row => row.Id);
        insertedByAction.Insert(row => { row.Id = "action"; row.Name = "action insert"; });
        insertedByAction.Insert(row => new Row { Id = "factory", Name = "factory insert" });
        Check.SequenceEqual(new[] { "action", "factory" }, insertedByAction.KeysInfo.Keys.ToArray());

        // Position overloads are distinct from key-based overloads.
        table.Update(0, row => row.Name = "updated by position");
        Check.Equal("updated by position", table["a"].Value.Name);
        table.Update(table.GetItems(new[] { "a", "c" }), row => row.Name = "bulk");
        Check.Equal("bulk", table["a"].Value.Name);
        Check.Equal("bulk", table["c"].Value.Name);
        table.Update(row => row.Name = "updated all");
        Check.True(table.All(item => item.Value.Name == "updated all"));

        // AutoFillRelations is invoked on insert, value-based lookup and update.
        var autoFillTable = DbFactory.Create<Row, string>(row => row.Id);
        var autoFillCount = 0;
        autoFillTable.AutoFillRelations = _ => autoFillCount++;
        autoFillTable.Insert(Make("auto"));
        _ = autoFillTable.PositionOf(Make("auto"));
        autoFillTable.Update("auto", row => row.Name = "auto-updated");
        Check.Equal(3, autoFillCount);

        var makeCopy = table.GetItem("a", MakeCopy: true);
        Check.NotNull(makeCopy.Value);
        Check.False(ReferenceEquals(table.GetItem("a").Value, makeCopy.Value),
            "MakeCopy must return a distinct value object.");
        table.Delete(0);
        Check.False(table.IsExist("a"));
    }

    public static void KeyChangesAndEvents()
    {
        var table = DbFactory.Create<Row, string>(row => row.Id);
        var phases = new List<string>();
        var changing = new List<(string Old, string New)>();
        var changed = new List<(string Old, string New)>();

        table.Events.Inserting += info => phases.Add("Inserting:" + info.Value.Id);
        table.Events.Inserted += info => phases.Add("Inserted:" + info.Value.Id);
        table.Events.Updating += info => phases.Add("Updating:" + info.Value.Id);
        table.Events.Updated += info => phases.Add("Updated:" + info.Value.Id);
        table.Events.Deleting += info => phases.Add("Deleting:" + info.Value.Id);
        table.Events.Deleted += info => phases.Add("Deleted:" + info.Value.Id);
        table.KeyChanging += info => changing.Add((info.OldKey, info.NewKey));
        table.KeyChanged += info => changed.Add((info.OldKey, info.NewKey));

        table.Insert(Make("b"));
        table.Insert(Make("a"));
        Check.Throws<InvalidOperationException>(() => table.Insert(Make("a", "duplicate")));

        table.Update("b", row => row.Id = "z");
        Check.SequenceEqual(new[] { "a", "z" }, table.KeysInfo.Keys.ToArray());
        Check.Equal("z", table["z"].Value.Id);
        Check.SequenceEqual(new[] { ("b", "z") }, changing);
        Check.SequenceEqual(new[] { ("b", "z") }, changed);

        // A failed unique-key update must leave both the old record and index intact.
        Check.Throws<InvalidOperationException>(() => table.Update("z", row => row.Id = "a"));
        Check.SequenceEqual(new[] { "a", "z" }, table.KeysInfo.Keys.ToArray());
        Check.Equal("z", table["z"].Value.Id);

        table.Update("z", row => row.Name = "same key update");
        Check.Equal("same key update", table["z"].Value.Name);

        table.Delete("z");
        Check.SequenceEqual(new[] { "a" }, table.KeysInfo.Keys.ToArray());
        Check.True(phases.Contains("Inserting:a"));
        Check.True(phases.Contains("Inserted:a"));
        Check.True(phases.Contains("Updating:z"));
        Check.True(phases.Contains("Updated:z"));
        Check.True(phases.Contains("Deleting:z"));
        Check.True(phases.Contains("Deleted:z"));

        var rejected = DbFactory.Create<Row, string>(row => row.Id);
        rejected.SecurityEvents.Inserting += info =>
        {
            if (info.Value.Id == "blocked")
                throw new UnauthorizedAccessException("Test security gate.");
        };
        Check.Throws<UnauthorizedAccessException>(() => rejected.Insert(Make("blocked")));
        Check.Equal(0, rejected.Length);

        var eventRejected = DbFactory.Create<Row, string>(row => row.Id);
        eventRejected.Events.Inserting += info =>
        {
            if (info.Value.Id == "event-blocked")
                throw new InvalidOperationException("Test event cancellation.");
        };
        Check.Throws<InvalidOperationException>(() => eventRejected.Insert(Make("event-blocked")));
        Check.Equal(0, eventRejected.Length);
    }

    public static void BulkAndUpsert()
    {
        var table = DbFactory.Create<Row, string>(row => row.Id);
        table.Insert(new[] { Make("a"), Make("b"), Make("c"), Make("d") });
        Check.Equal(4, table.Length);

        table.UpdateOrInsert("b", Make("b", "updated"));
        table.UpdateOrInsert("e", Make("e", "inserted"));
        Check.Equal("updated", table["b"].Value.Name);
        Check.Equal("inserted", table["e"].Value.Name);

        // Exercise the extension implementation explicitly. Its missing-key branch
        // inserts the key-shaped value and then applies the update delegate.
        Extentions.UpdateOrInsert<Row, string>(
            table,
            old => old.Id = "f",
            value => value.Name = "created by extension");
        Check.Equal("created by extension", table["f"].Value.Name);

        var existing = table.GetOrInserItem(Make("a", "ignored value"));
        Check.Equal("a", existing.Id);
        var newlyInserted = table.GetOrInserItem(Make("new", "new value"));
        Check.Equal("new", newlyInserted.Id);
        Check.True(table.IsExist("new"));

        // The implementation snapshots input keys before deleting, so passing its
        // own live key collection cannot invalidate the iteration.
        table.Delete(table.KeysInfo.Keys);
        Check.Equal(0, table.Length);

        table.Insert(new[] { Make("x"), Make("y"), Make("z") });
        var deleted = new List<string>();
        table.Delete(info => deleted.Add(info.Value.Id));
        Check.SequenceEqual(new[] { "x", "y", "z" }, deleted);
        Check.Equal(0, table.Length);

        table.Insert(new[] { Make("m"), Make("n"), Make("o") });
        table.Delete(new[] { Make("m"), Make("o") }.AsEnumerable());
        Check.SequenceEqual(new[] { "n" }, table.KeysInfo.Keys.ToArray());
        table.Delete();
        Check.Equal(0, table.Length);
    }

    public static void CopyAndParentLifecycle()
    {
        var table = DbFactory.Create<ParentAwareRow, string>(row => row.Id);
        var row = new ParentAwareRow { Id = "parent", Parent = new object() };

        table.Insert(row);
        Check.Null(row.Parent, "Saving must detach IFactualyData.Parent before storage.");
        var loaded = table.GetItem("parent").Value;
        Check.Same(table, loaded.Parent, "Loading must restore the owning table.");
        var copy = table.GetItem("parent", MakeCopy: true).Value;
        Check.NotNull(copy);
        Check.Same(table, copy.Parent);
    }

    public static void UpdateAbleTracking()
    {
        var table = DbFactory.Create<Row, string>(row => row.Id, updateAble: true);
        Check.NotNull(table.UpdateAble);

        table.Insert(Make("a"));
        table.Insert(Make("b"));
        var firstCode = table.UpdateAble["a"].UpdateCode;
        var secondCode = table.UpdateAble["b"].UpdateCode;
        Check.True(firstCode > 0);
        Check.True(secondCode > firstCode);
        Check.True(table.UpdateAble.IsExist(firstCode));

        table.Update("a", row => row.Id = "c");
        Check.Null(table.UpdateAble["a"]);
        Check.NotNull(table.UpdateAble["c"]);
        Check.True(table.UpdateAble["c"].UpdateCode > secondCode);

        table.Delete("b");
        Check.Null(table.UpdateAble["b"]);
        Check.Equal(1, table.UpdateAble.UpdateKeys.Length);
        Check.Equal(1, table.UpdateAble.UpdateCodes.Length);
    }
}
