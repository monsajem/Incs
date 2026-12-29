# Database provider benchmarks

This project benchmarks concrete database providers under the DataBase source tree.

## Providers and scope

| Provider ID | Concrete implementation | Storage measured |
|---|---|---|
| array-table | Monsajem_Incs.Database.ArrayTable | In-memory tree-based array |
| directory-table | DirectoryTable | StreamCollection-backed files and FileRegister |
| keyvalue-dirbased | KeyValue.DirBased.Table | Directory with one serialized file per key |
| stream-table | StreamTable | Caller-supplied local FileStream |
| cdn-table | CDNTable | Local table backed by an in-memory DataRegister |

The browser-only KeyValue.WebStorageBased.Table is not executed here because
it requires a browser Storage object from the WebAssembly runtime. The
DatabaseInterface folder contains the shared table abstraction, not another
storage provider.

## Workload

For each provider the workflow builds the benchmark project once, then runs
four isolated processes for record counts 100, 1,000, 10,000, and 1,000,000.
Every individual provider/count test has a hard 120-second wall-clock limit.
The process is stopped if it reaches that limit, a TimedOut JSON result is
written, and the remaining sizes for that provider are still attempted.

Each case measures four phases separately:

1. Insert N records.
2. Read and verify N records by key.
3. Update N records.
4. Delete N records.

Keys are inserted, read, and updated in ascending order and deleted in
descending order. This keeps the workload deterministic and avoids charging
array-backed providers for avoidable element shifts. A small unmeasured
warm-up is executed before the measured table is created.

The test data uses the same record shape and payload for every provider. Table
construction and filesystem setup are excluded from the timed phases. These
are single-run measurements, not BenchmarkDotNet statistical averages.

## Run locally

The file-backed implementations currently concatenate paths using a
backslash. Run this benchmark on Windows to exercise their intended path
layout:

    dotnet build Benchmarks/Datawork/DatabaseProviders/DatabaseProviders.csproj -c Release -p:Optimize=true
    dotnet Benchmarks/Datawork/DatabaseProviders/bin/Release/net8.0/DatabaseProviders.dll --provider array-table --count 10000 --output result.json

Supported provider IDs are shown in the table above. Change the provider and
count to run another case. The 120-second GitHub Actions watchdog is applied
by the workflow; the benchmark executable also checks its elapsed time while
processing records.

## Automated results

GitHub Actions runs five provider jobs in parallel on windows-latest.
Each provider project is built once, then its four count cases are run
sequentially in isolated processes. Each case is forcibly capped at 120
seconds, and all later cases are attempted even when one fails or times out.
Individual case JSON files are retained in one artifact per provider. The
consolidated Markdown report is written to:

- Latest database performance results: ../../Results/DataBase/latest.md
- Shared benchmark results folder: ../../Results/

The report is committed to the current branch for non-pull-request runs.
