# StreamCollection test executable

## Run

    dotnet run --project Tests/Datawork/StreamColection/_test/_test.csproj -c Release

The project references Monsajem_incs and targets an older .NET framework; check the csproj for the exact target before running.

## Default test

Main runs PerformanceTest(). It creates a file-backed StreamCollection<Data> and a Table<Data,string>, warms up the data structure, then measures millions of:
- Inserts.
- Updates through a selector.
- Updates using an explicit lookup value.
- Indexed reads.
- Key-based reads.
- Deletes.

SafeTest and BugTest are optional methods and are not enabled by the current Main.

The test truncates a.txt and writes data in the current directory. Run it in a temporary folder, then inspect the timing values and final data consistency.
