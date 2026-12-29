# Datawork benchmarks

This directory contains executable experiments for the data structure and database modules.

## Workloads

| Folder | Main workload |
|---|---|
| ArrayDb | Large insert/update/delete workloads against ArrayTable |
| ArrayExtentions | Randomized and stress tests for collection/array operations, plus optional read/insert/delete timing methods |
| DatabaseProviders | Manual, single-runner, sequential CRUD benchmarks for five database providers |
| FileDatabase | DirectoryTable insert, update, lookup, delete, relation, and mixed-operation workloads |
| KeyValueDB | A basic directory-backed key-value table storage check |
| Serialization | Repeated serialization/deserialization of an object graph |
| StreamColection | StreamCollection insertion, replacement, lookup, and deletion throughput |

## Database provider benchmark

See [DatabaseProviders/README.md](DatabaseProviders/README.md). Its GitHub Actions workflow is **manual only** and performs 80 independent tests on one runner, one process at a time. Each provider/count/operation test has its own 120-second process timeout. The benchmark project is built once.

The report is structured by Insert, Read, Update, and Delete, with provider comparison tables for each input size. It also reports Mean, 95% confidence half-width, StdDev, Median, best of the last up to 20 samples, allocation, GC counts, and ratio against ArrayTable.

Latest reports:
- [Markdown benchmark report](../Results/DataBase/latest.md)
- [CSV results](../Results/DataBase/latest.csv)

## Requirements and cautions

- Several older projects target net5.0 and may need a matching runtime or retargeting.
- The older tests use Timing.run rather than one consistent BenchmarkDotNet setup.
- Workloads may create or delete directories under the process working directory.
- File-backed tests run in isolated temporary directories.
- Results are sensitive to runner hardware, runtime, commit, record shape, and workload. Compare only matching configurations.
