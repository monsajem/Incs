# Datawork test projects

These tests exercise the data structures and persistence components under BasicFrameWorks/Datawork.

## Available scenarios

- ArrayCore: shared array-core regression scenarios executed against all active public array implementations, including pointer views and query support.

- ArrayDb: in-memory ArrayTable insert/update/delete and relation examples.
- ArrayExtentions: array and StreamCollection stress tests.
- DB_Upgrade: migration from an old table model to a new one using DatabaseUpgrider.
- FileDatabase: directory-backed DirectoryTable and relation behavior.
- Hybride_File_Memory_DB: tests combining file, memory, and CDN register/table components.
- KeyValueDB: directory-per-key table storage.
- Serialization: round-trip and repeated serialization/deserialization of object graphs.
- StreamColection: stream-backed collection and table behavior.
- totalDB_Test: automated regression coverage for DatabaseInterface tables, secondary indexes, PartOfTable, relations, Queryable, update tracking, parallel operations and virtual-network synchronization.

## Run a scenario

    dotnet run --project Tests/Datawork/ArrayCore/ArrayCore.csproj

    dotnet run --project Tests/Datawork/totalDB_Test/totalDB_Test.csproj

The `totalDB_Test` project targets net8.0 and is a non-interactive automated harness: it returns exit code 0 only when all test groups pass, otherwise 1. Existing console projects may use other target frameworks; check the selected csproj before building.

## Guidelines

Run each test in its own temporary working directory. File-backed tests may create or delete local data stores. Older programs remain manual harnesses; some tests use Console.ReadKey and some have optional methods commented out.
