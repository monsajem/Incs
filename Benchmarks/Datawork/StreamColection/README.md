# StreamCollection benchmark

This project measures the stream-backed StreamCollection<T> for a large sequential workload. The benchmark uses a file stream, not just memory, so its results include filesystem and storage-device effects.

## Run

    dotnet run --project Benchmarks/Datawork/StreamColection/_test/_test.csproj -c Release

The project targets net5.0 in the current source and references Monsajem_incs.

## Default workload

The program creates or truncates a.txt in Environment.CurrentDirectory, opens it as a FileStream, warms up with one insert/delete, then performs one million:
- Insert operations at their corresponding logical positions.
- Item replacements through the indexer.
- Indexed reads.
- DeleteByPosition(0) operations.

It calculates operations per second for each phase. The results are held in local variables; inspect or add output statements when collecting measurements.

## Run safely

The program truncates a.txt. Never run it in a directory containing a file you need. Use a dedicated test folder and record the filesystem, device, runtime, and file cache state when comparing results.
