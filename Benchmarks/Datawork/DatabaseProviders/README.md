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

For each provider the workflow starts an isolated process for each record count:
100, 1,000, 10,000, and 1,000,000. It measures four phases separately:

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

    dotnet run --project Benchmarks/Datawork/DatabaseProviders/DatabaseProviders.csproj -c Release -p:Optimize=true -- --provider array-table --count 10000 --output result.json

Supported provider IDs are shown in the table above. Change the provider and
count to run another case.

## Automated results

GitHub Actions runs all 20 provider/count combinations on windows-latest.
The workflow runs on relevant pushes to main, pull requests, manual
dispatches, and weekly on Monday. Individual case JSON files are retained as
workflow artifacts. The consolidated Markdown report is written to:

- Latest database performance results: ../../Results/DataBase/latest.md
- Shared benchmark results folder: ../../Results/

The report is committed to the current branch for non-pull-request runs.
