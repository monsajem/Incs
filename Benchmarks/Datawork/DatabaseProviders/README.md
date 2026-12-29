# Database provider benchmarks

This suite compares the concrete database table providers in Monsajem_Incs.

## Providers and source code

| Provider ID | Implementation | Source |
|---|---|---|
| array-table | `Monsajem_Incs.Database.ArrayTable` | [ArrayDatabase.cs](../../../Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) |
| directory-table | `DirectoryTable` | [DirectoryTable.cs](../../../Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) |
| keyvalue-dirbased | `KeyValue.DirBased.Table` | [DirBased.cs](../../../Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) |
| stream-table | `StreamTable` | [StreamTable.cs](../../../Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) |
| cdn-table | `CDNTable` | [CDN.cs](../../../Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) |

The browser-only `KeyValue.WebStorageBased.Table` is excluded because it needs a browser WebAssembly DOM Storage instance. `DatabaseInterface` is the shared table API, not a standalone storage provider.

## Execution policy

- **Manual only:** the workflow has only the `workflow_dispatch` trigger. Pushes, pull requests, and schedules do not start a benchmark.
- **One runner:** all 80 independent tests execute on one `windows-latest` runner.
- **One process at a time:** providers, record sizes, and CRUD operations run in fixed sequential loops. There is no matrix, parallel job, task fan-out, or background benchmark process.
- **No overlapping benchmark runs:** a global Actions concurrency group prevents a second benchmark workflow from starting while one is already active.
- **Build once:** the benchmark project is restored and built once, before the measurement sequence begins.

## Test matrix and timeout

There are five providers, four record counts (100, 1,000, 10,000, 1,000,000), and four independent operations (insert, read/verify, update, delete): **80 independent tests**.

Each test is the combination of exactly one provider, one record count, and one operation. Each is launched in its own process with a hard **120-second wall-clock limit**. Warm-up, seeding/reset, JSON persistence, and cleanup count against this process limit; build time does not. When a test times out, only that process is stopped and the remaining tests continue.

## Workload and sample policy

All providers store the same fixed-shape record:

- `Id`: sequential integer primary key.
- `Payload`: fixed-length string; update replaces it with another fixed-length string.

Each independent test attempts up to 100 samples. The official best-time value is the **minimum of the last up to 20 completed samples**. When fewer than 20 samples complete before timeout, the metric uses all available completed samples and the actual sample count appears in the report.

The report also includes Mean, approximate 95% confidence half-width, sample standard deviation, Median, managed Allocated bytes per sample, Gen0/Gen1/Gen2 collection deltas, and Ratio against ArrayTable for the same operation and record count. These summary columns follow the presentation style of BLite's benchmark report; the measurements are made by this repository's custom harness, not by BenchmarkDotNet.

### Setup and timed sections

- **Insert:** insert N records; delete them outside the timed section before the next sample.
- **Read:** seed once, then read and validate N keys on the same dataset. This is a warm-cache read benchmark, not a cold-start disk read.
- **Update:** update N records; restore the initial payload outside the timed section before the next sample.
- **Delete:** delete N records in descending key order; reseed outside the timed section before the next sample.

Preparation and reset time is excluded from the operation stopwatch but is included in the 120-second process limit and summarized separately in the CSV.

Managed allocation is measured on the thread executing the operation. Native/unmanaged allocation and allocations performed by provider-owned background threads are not included. Gen0/Gen1/Gen2 values are average GC collection-count deltas per sample.

## Report structure

The generated Markdown report follows the section organization of [BLite's BENCHMARKS.md](https://github.com/EntglDb/BLite/blob/main/BENCHMARKS.md):

- Overview and key takeaways.
- Benchmark record schema.
- Provider implementation links.
- Separate Insert, Read, Update, and Delete sections.
- One comparison table per record count, with one row per provider.
- Executed CRUD code samples.
- Measurement methodology, environment, run summary, and scope notes.

The report contains links to each tested implementation and to the exact benchmark harness. The accompanying CSV contains one row for every provider/count/operation combination. Raw per-test JSON, Markdown, and CSV are uploaded together as a GitHub Actions artifact.

## Running the workflow manually

Open [Database performance benchmarks](https://github.com/rootflood/Incs/actions/workflows/database-performance.yml), press **Run workflow**, select the branch, and start it.

Or use GitHub CLI:

    gh workflow run database-performance.yml --ref main

The latest reports are committed to the branch selected when dispatching the workflow:

- [latest.md](../../Results/DataBase/latest.md)
- [latest.csv](../../Results/DataBase/latest.csv)
