# totalDB_Test

A standalone automated regression harness for
`Monsajem_incs/BasicFrameWorks/Datawork/DataBase/DatabaseInterface`.

## Run

From the repository root:

```bash
dotnet run --project Tests/Datawork/totalDB_Test/totalDB_Test.csproj
```

The program exits with code `0` only when every test group passes and with
code `1` when one or more groups fail. Each group reports when it starts,
its own exception, and the final summary. Every group has a 45-second timeout;
the suite stops after a timeout to prevent a hung asynchronous test from
blocking CI indefinitely.

## Coverage

- Primary-table CRUD, ordered key index, indexers, missing-key behavior,
  previous/next boundaries, key changes and duplicate-key rejection.
- Lifecycle/security events, copy-on-read, `IFactualyData` parent restoration,
  bulk insert/delete, snapshot iteration, upsert and update-code tracking.
- Non-unique and unique secondary indexes, duplicate occurrences, backfill,
  synchronization after primary-table mutations and read-only index guards.
- `PartOfTable` membership, accepting/ignoring keys, nested views, root-table
  key changes/deletes, the distinction between `Delete` and
  `DeleteUnderlyingRecord`, and subset update tracking.
- The three `IQueryable` entry points, index-range predicates, unsupported
  predicate fallbacks, subset queries and secondary-index restrictions.
- One-to-one, one-to-many and many-to-many relation registration, lazy view
  materialization, and simple bidirectional navigation.
- Deterministic randomized state-machine checks, parallel callers and
  virtual-socket full/incremental synchronization.

## Known implementation limits surfaced by the tests

- `GetElseItems` currently throws `NotImplementedException` because its
  array path reaches an unimplemented `MakeSameNew` operation. The test
  asserts this current behavior explicitly; it does not claim that exclusion
  queries are implemented.
- Relation write-through operations that update a record containing an
  embedded `PartOfTable` are not currently asserted here. The current
  copy/reload path can reach a `PartOfTable` with missing `KeysInfo` state
  while rebuilding its relation view. Relation mutation/reassignment should
  be added after that underlying serialization/reload path is corrected.

The console harness deliberately avoids external services. Browser-only
IndexedDB behavior, HTTP CDN transport, UI rendering in `RuntimeInfo`, and
live remote endpoints need dedicated browser/integration environments and are
not represented as locally tested here.
