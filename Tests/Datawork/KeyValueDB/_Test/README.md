# KeyValueDB console runner

Run the test with:

    dotnet run --project Tests/Datawork/KeyValueDB/_Test/_Test.csproj -c Release

The current target framework is net5.0.

Main calls TestLocalStorage(), which creates a KeyValue.DirBased.Table<Person,string>, inserts a record with Name "ali", and reads the first table entry.

The sample's storage path is based on Environment.CurrentDirectory. Use an isolated test directory. For a full persistence test, dispose the table if required by the provider, start a new process, reopen the same storage directory, and assert that the record is still present.
