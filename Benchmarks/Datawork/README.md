# Datawork benchmarks

This directory contains executable experiments for the data structure and database modules.

## Workloads

| Folder | Main workload |
|---|---|
| ArrayDb | Large insert/update/delete workloads against ArrayTable |
| ArrayExtentions | Randomized and stress tests for collection/array operations, plus optional read/insert/delete timing methods |
| DatabaseProviders | Manual, single-runner, sequential performance measurements for five database providers |
| FileDatabase | DirectoryTable insert, update, lookup, delete, relation, and mixed-operation workloads |
| KeyValueDB | A basic directory-backed key-value table storage check |
| Serialization | Repeated serialization/deserialization of an object graph |
| StreamColection | StreamCollection insertion, replacement, lookup, and deletion throughput |

## Database provider benchmark

See [DatabaseProviders/README.md](DatabaseProviders/README.md). Its GitHub Actions workflow is **manual only** and performs 20 provider/count runs on one runner, one process at a time. Each process prepares its dataset once and executes four operations in the order FindItem, Update, Insert, Delete. There is no per-test two-minute timeout; the workflow retains a 360-minute job-level ceiling.

Each operation measures 20 individual calls against records distributed across the table. The output shows best/worst Action Time, actions/s, and Job Done (Count × Action Time). Job Done is an extrapolated estimate for performing Count actions; it is not a measured full-table run. The report also documents the actual BenchmarkRecord test class, its key layout, operation sequence, validation, preparation, and runner details.

Latest reports:
- [Markdown benchmark report](../Results/DataBase/latest.md)
- [CSV results](../Results/DataBase/latest.csv)

## Requirements and cautions

- Several older projects target net5.0 and may need a matching runtime or retargeting.
- The older tests use Timing.run rather than one consistent BenchmarkDotNet setup.
- Workloads may create or delete directories under the process working directory.
- File-backed tests run in isolated temporary directories.
- Results are sensitive to runner hardware, runtime, commit, record shape, and workload. Compare only matching configurations.
