# StreamCollection benchmark runner

## Run

    dotnet run --project Benchmarks/Datawork/StreamColection/_test/_test.csproj -c Release

The executable targets net5.0 and references the main library.

## What it measures

The default PerformanceTest uses a FileStream-backed StreamCollection<int>. It warms up the data structure and then times one million insertions, replacements, indexed reads, and deletions.

The file a.txt in the process working directory is truncated before the benchmark begins. Execute only from a disposable folder.

For more reliable results, print the calculated operations-per-second values, repeat the run, and compare the same runtime and storage device.
