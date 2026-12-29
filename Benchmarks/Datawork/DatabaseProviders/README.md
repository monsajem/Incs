# Database provider benchmarks

This project benchmarks concrete database providers under the DataBase source tree.

## Providers and source code

| Provider ID | Concrete implementation | Implementation source |
|---|---|---|
| array-table | Monsajem_Incs.Database.ArrayTable | [ArrayDatabase.cs](../../../Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) |
| directory-table | DirectoryTable | [DirectoryTable.cs](../../../Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) |
| keyvalue-dirbased | KeyValue.DirBased.Table | [DirBased.cs](../../../Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) |
| stream-table | StreamTable | [StreamTable.cs](../../../Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) |
| cdn-table | CDNTable | [CDN.cs](../../../Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) |

The browser-only KeyValue.WebStorageBased.Table is not executed here because
it requires a browser Storage object from the WebAssembly runtime. The
DatabaseInterface folder contains the shared table abstraction, not another
storage provider.

## Independent tests

Every provider / record-count / operation combination is an independent test.
For each provider the workflow builds the benchmark project once, then runs
the following 16 tests sequentially:

- Record counts: 100, 1,000, 10,000, and 1,000,000.
- Operations: insert, read and verify, update, and delete.

**Each independent test has its own hard 120-second wall-clock limit.**
The limit is not shared across the four operations, the four record counts,
or the build. When a test reaches its limit, only that test process is stopped;
the workflow records a TimedOut result and continues with the next operation
and record count.

## Measurement method

Each independent test attempts up to 100 samples. A warm-up using 16 records
is run separately and is excluded from the samples. For read, update, and
delete, a fresh dataset is seeded before every sample. Seeding and table
construction are excluded from the operation stopwatch, but they count
against that independent test's 120-second wall-clock limit.

The official metric is the **minimum time among the last up to 20 completed
samples**. The report also includes the median of the same trailing window,
the completed sample count, and average data-preparation time. If timeout
occurs before 20 samples are collected, the minimum is calculated from the
available samples and the actual window size is shown. No measurement is
invented when a test has no completed sample.

The minimum-of-tail method reduces the impact of temporary runner contention
and background activity. It represents the best observed time, not typical
latency; the median is included as a stability reference. Up to five provider
jobs run in parallel on separate GitHub-hosted runners.

For read, each sample reads and validates the full dataset after it has just
been seeded. This measures a recently populated/readable dataset, not a cold
start disk read. CDNTable uses an in-memory DataRegister in this benchmark,
so its results do not represent network/CDN latency.

## CRUD methods

The benchmark calls these methods in
[Program.cs](DatabaseProviders/Program.cs):

- Insert: `table.Insert(value => { value.Id = currentKey; value.Payload = InitialPayload; });`
- Read: `table.GetItem(key).Value` followed by ID and payload verification.
- Update: `table.Update(key, value => value.Payload = UpdatedPayload);`
- Delete: `table.Delete(key);` in descending key order.

The generated report includes the complete executed code snippets and direct
links to the provider implementation source files.

## Run locally

Run the benchmark on Windows because some file-backed implementations
currently use Windows-style path construction:

    dotnet build Benchmarks/Datawork/DatabaseProviders/DatabaseProviders.csproj -c Release -p:Optimize=true
    dotnet Benchmarks/Datawork/DatabaseProviders/bin/Release/net8.0/DatabaseProviders.dll --provider array-table --count 10000 --operation insert --output result.json

Supported operation IDs are `insert`, `read`, `update`, and `delete`.
The GitHub Actions workflow applies the hard 120-second watchdog.

## Automated results

GitHub Actions runs five provider jobs in parallel on `windows-latest`.
Each provider project is built once, then 16 independent tests are launched
for its four counts and four CRUD operations. Each test produces an individual
JSON result, even when it fails or times out. The consolidated Markdown
report is written to:

- Latest database performance results: [latest.md](../../Results/DataBase/latest.md)
- Shared benchmark results folder: [Benchmarks/Results](../../Results/)

The report is committed to the current branch for non-pull-request runs.
