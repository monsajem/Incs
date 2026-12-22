# FileDatabase benchmark runner

This is the console runner for the DirectoryTable performance tests.

## Execute

    dotnet run --project Benchmarks/Datawork/FileDatabase/Test/Test.csproj -c Release

Open the folder solution if the project path differs in your checkout. The project references the main Monsajem_incs library and uses the directory-backed database provider.

## Default workload

Program.Main selects PerformanceTest(), which times insert, update, lookup, and delete operations for a keyed table. The other test functions in Program.cs exercise relation behavior or randomized mixed operations and are not enabled by default.

The test can create or delete directories under the current working directory. Run it in an isolated folder and do not point it at a real database directory.
