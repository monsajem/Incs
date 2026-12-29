namespace totalDB_Test;

internal static class Program
{
    private static async Task<int> Main()
    {
        var suite = new TestSuite();

        suite.Add("CRUD, sorted keys, indexers and range boundaries", CoreTests.CrudAndBoundaries);
        suite.Add("Unique primary keys, key changes and lifecycle events", CoreTests.KeyChangesAndEvents);
        suite.Add("Bulk operations, snapshots and UpdateOrInsert", CoreTests.BulkAndUpsert);
        suite.Add("ValueInfo copy and IFactualyData loading/saving", CoreTests.CopyAndParentLifecycle);
        suite.Add("UpdateAble tracking follows insert/update/delete", CoreTests.UpdateAbleTracking);

        suite.Add("Non-unique secondary index backfill and synchronization", SecondaryIndexTests.NonUniqueIndex);
        suite.Add("Unique secondary index constraints and read-only guards", SecondaryIndexTests.UniqueIndexAndGuards);

        suite.Add("PartOfTable membership versus underlying deletion", PartOfTableTests.MembershipAndUnderlyingDelete);
        suite.Add("Nested subsets, root key changes and validation", PartOfTableTests.NestedViewsAndRootChanges);
        suite.Add("PartOfTable UpdateAble tracking", PartOfTableTests.UpdateAbleTracking);

        suite.Add("Queryable contracts, range filters and fallback semantics", QueryableTests.QueryableContracts);
        suite.Add("Queryable on subsets and unsupported secondary indexes", QueryableTests.SubsetsAndUnsupportedSources);

        suite.Add("One-to-many relation lifecycle", RelationTests.OneToMany);
        suite.Add("One-to-one relation lifecycle", RelationTests.OneToOne);
        suite.Add("Many-to-many relation lifecycle", RelationTests.ManyToMany);

        suite.Add("Deterministic randomized CRUD invariant test", StressTests.RandomizedStateMachine);
        suite.Add("Parallel distinct-key operations and duplicate-key race", StressTests.ParallelOperations);
        suite.Add("Virtual socket full-duplex Debug parity", SyncTests.VirtualSocketDuplexParity);
        suite.Add("Virtual socket initial and incremental synchronization", SyncTests.VirtualSocketSync);
        suite.Add("Synchronization preconditions", SyncTests.Preconditions);

        return await suite.RunAsync().ConfigureAwait(false);
    }
}
