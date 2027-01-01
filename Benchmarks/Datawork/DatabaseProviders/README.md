# Database provider benchmarks

This suite compares the concrete database table providers in Monsajem_Incs.

## Providers and source code

| Provider ID | Implementation | Source |
|---|---|---|
| array-table | Monsajem_Incs.Database.ArrayTable | [ArrayDatabase.cs](../../../Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) |
| directory-table | DirectoryTable | [DirectoryTable.cs](../../../Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) |
| keyvalue-dirbased | KeyValue.DirBased.Table | [DirBased.cs](../../../Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) |
| stream-table | StreamTable | [StreamTable.cs](../../../Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) |
| cdn-table | CDNTable | [CDN.cs](../../../Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) |
| lite-db | LiteDB 5.0.21 | [LiteDB project](https://github.com/litedb-org/LiteDB) |

The browser-only KeyValue.WebStorageBased.Table is excluded because it needs a browser WebAssembly DOM Storage instance. DatabaseInterface is the shared table API, not a standalone storage provider.

## Execution policy

- **Manual only:** the workflow has only the workflow_dispatch trigger. Pushes, pull requests, and schedules do not start a benchmark.
- **One runner:** all provider/count runs execute on one windows-latest runner.
- **One process at a time:** there is one process for each provider/count pair. All four operations run inside that process, in a fixed order.
- **No overlapping benchmark runs:** a global Actions concurrency group prevents a second benchmark workflow from starting while one is already active.
- **Build once:** the benchmark project is restored and built once, before the measurement sequence begins.
- **Preparation time limit:** only the measured initial dataset insertion phase has a five-minute limit per provider/count pair. If it reaches the limit, that run is recorded as `PreparationTimedOut` and skipped; the remaining provider/count runs continue.
- **No operation-stage timeout:** FindItem, Update, Insert, and Delete are not subject to this five-minute preparation limit. The workflow retains its job-level 360-minute ceiling.

## Dataset sizes and operation sequence

There are six providers (five Monsajem providers plus LiteDB 5.0.21) and five initial dataset sizes (100, 1,000, 10,000, 100,000, 1,000,000). This produces **30 provider/count runs** and **120 measured operation stages**.

For each provider/count pair:

1. Create one new measured table and insert exactly Count records. This is setup only; the insert time is not included in Action Time. This initial insertion phase is stopped when it reaches five minutes. A timed-out provider/count pair is recorded as `PreparationTimedOut`, and the next pair is started.
2. Run exactly 20 individually timed actions for each operation, in this order:
   - FindItem_1
   - Update_2
   - Insert_3
   - Delete_4
3. Keep using the same table. Do not clear, recreate, or refill it between the four operations.

The test inserts 20 new records with keys interleaved between existing records, then deletes 20 different seeded records. The row count at the end must equal the initial Count. This makes it possible to measure all four operation types without rebuilding the dataset.

## Record type and key layout

All providers store the same benchmark class:

    private sealed class BenchmarkRecord
    {
        public int Id;
        public string Payload;
    }

- Id: integer primary key.
- The initial Count records use even keys: 0, 2, 4, ... 2 × (Count - 1).
- Payload: a fixed-length string. Initial, updated, and inserted payloads have the same length so Update does not change the stored value size.
- Insert uses odd keys positioned between the seeded even keys.
- The tested type is BenchmarkRecord, not a Person entity. This is an explicit, fixed benchmark workload.
- LiteDB maps the same public fields through BsonMapper.IncludeFields, uses Id as the primary _id, and disables automatic ID generation so key 0 remains unchanged.
- LiteDB runs against a fresh file in Direct mode. Insert, update, and delete each use the regular collection API; multiple actions are not batched into one transaction.

## Sampling and distribution

Each operation has exactly 20 individual action samples. The original key range is split into 20 equal-width regions. One sample position is selected in each region.

The operation-specific offsets are deliberately different:
- FindItem: 1/5 through each region.
- Update: 2/5 through each region.
- Insert: 3/5 through each region.
- Delete: 4/5 through each region.

Thus each operation is spread over the whole table, and the four target sets do not overlap for the supported dataset sizes. The minimum Count is 100 so each of the 20 regions contains at least five initial records.

The selection is deterministic rather than random. It avoids measuring only the first or last rows, keeps runs reproducible, and helps expose position-dependent costs.

Insert is genuinely distributed: each new odd key is placed between two existing even keys in its corresponding region. It is not a batch of appends at the end of the table.

Delete is performed by record key rather than by a mutable positional index. The selected keys are processed in descending region order for deterministic behavior.

## Output table definitions

The generated Markdown tables contain:

| Column | Meaning |
|---|---|
| Provider | Database implementation |
| Status | Whether all 20 actions for that operation completed and were verified |
| Count | Number of records initially prepared in the database |
| Measured actions | Number of individually timed API calls; expected value is 20 |
| Action Time (Best / Worst) | Minimum and maximum time among the 20 individual calls |
| actions/s (Best / Worst) | 1000 / Action Time (ms), corresponding to the best and worst observed times |
| Job Done (Best / Worst) | Estimated time for Count actions: Count × Action Time, displayed in milliseconds |

**Job Done is an extrapolation, not a full-table measurement.** It estimates the time to perform one action for every record by multiplying Count by the latency observed in the 20 distributed samples. It is not the measured duration of a batch of Count operations.

The CSV also contains mean and median action time, managed allocations, GC deltas, preparation time, and each provider/count run outcome. A `PreparationTimedOut` run has no measured operation actions and is reported separately from genuine failures. Timer setup and correctness verification are outside the measured interval; the timer surrounds the database API call itself.

Allocation and GC counter deltas are captured per action. Managed allocations on provider-owned background threads and native allocations are not included.

## Provider scope notes

- The browser-only KeyValue.WebStorageBased.Table is excluded because it requires browser WebAssembly DOM Storage.
- DatabaseInterface is the shared table API, not a standalone storage provider.
- CDNTable uses an in-memory DataRegister in this benchmark; no network/CDN throughput is measured.
- LiteDB is an external embedded-database baseline, pinned to stable version 5.0.21. Its built-in primary key index is used; no additional application index is created.
- A separate warm-up table is used before the measured table. Warm-up and dataset preparation are excluded from Action Time.
- The workload uses already-open tables; it does not measure process startup or cold-start storage latency.

## Report structure

The generated Markdown report follows the section organization of [BLite's BENCHMARKS.md](https://github.com/EntglDb/BLite/blob/main/BENCHMARKS.md):

- Overview and key takeaways.
- Benchmark record schema.
- Provider implementation links.
- Separate FindItem, Update, Insert, and Delete sections.
- One comparison table per dataset size, with best/worst Action Time, actions/s, and Job Done.
- Measurement methodology, environment, run summary, and scope notes.

The CSV contains one row for every provider/count/operation combination. Raw per-provider/count JSON, Markdown, and CSV are uploaded together as a GitHub Actions artifact.

## Running the workflow manually

Open [Database performance benchmarks](https://github.com/rootflood/Incs/actions/workflows/database-performance.yml), press **Run workflow**, select the branch, and start it.

Or use GitHub CLI:

    gh workflow run database-performance.yml --ref main

The latest reports are committed to the branch selected when dispatching the workflow.
