# StreamCollection tests

This test area exercises StreamCollection<T> and a Table<TValue,TKey> backed by a stream collection. It includes a large insert/update/read/delete performance scenario and optional randomized safety/bug tests.

## Run

    dotnet run --project Tests/Datawork/StreamColection/_test/_test.csproj -c Release

Check the project target framework in the csproj; this test project is an older .NET target and references the main library.

## Default workload

The enabled PerformanceTest creates a file-backed stream collection and a Table<Data,string> over it. It then performs millions of insert, update, lookup-by-position, lookup-by-key, and delete operations.

Other SafeTest and BugTest methods are present in Program.cs but are commented out in Main. They use randomized operations and StreamLoger to record actions for debugging.

## Data safety

The program truncates a.txt and writes diagnostic information to DebugLog in the working directory. Use a disposable folder. This is a manual stress/performance harness, not an isolated unit test suite.
