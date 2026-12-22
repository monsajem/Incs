# Datawork test projects

These tests exercise the data structures and persistence components under BasicFrameWorks/Datawork.

## Available scenarios

- ArrayDb: in-memory ArrayTable insert/update/delete and relation examples.
- ArrayExtentions: array and StreamCollection stress tests.
- DB_Upgrade: migration from an old table model to a new one using DatabaseUpgrider.
- FileDatabase: directory-backed DirectoryTable and relation behavior.
- Hybride_File_Memory_DB: tests combining file, memory, and CDN register/table components.
- KeyValueDB: directory-per-key table storage.
- Serialization: round-trip and repeated serialization/deserialization of object graphs.
- StreamColection: stream-backed collection and table behavior.

## Run a scenario

    dotnet run --project Tests/Datawork/KeyValueDB/_Test/_Test.csproj

These console projects use more than one target framework: older tests commonly target net5.0, while Serialization and ArrayExtentions use net8.0. Check the selected csproj before building.

## Guidelines

Run each test in its own temporary working directory. File-backed tests may create or delete local data stores. The programs are manual harnesses; some tests use Console.ReadKey and some have optional methods commented out.
