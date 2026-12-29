# Datawork benchmarks

This directory contains executable experiments for the data structure and database modules.

## Workloads

| Folder | Main workload |
|---|---|
| ArrayDb | Large insert/update/delete workloads against ArrayTable |
| ArrayExtentions | Randomized and stress tests for collection/array operations, plus optional read/insert/delete timing methods |
| DatabaseProviders | Automated, independent CRUD timing tests for ArrayTable, DirectoryTable, KeyValue.DirBased, StreamTable, and CDNTable |
| FileDatabase | DirectoryTable insert, update, lookup, delete, relation, and mixed-operation workloads |
| KeyValueDB | A basic directory-backed key-value table storage check |
| Serialization | Repeated serialization/deserialization of an object graph |
| StreamColection | StreamCollection insertion, replacement, lookup, and deletion throughput |

## Run one project

For example:

    dotnet run --project Benchmarks/Datawork/FileDatabase/Test/Program.csproj -c Release

For the automated database-provider suite, see
[DatabaseProviders/README.md](DatabaseProviders/README.md). Each provider has
four record counts (100, 1,000, 10,000, and 1,000,000) and four independent
operations (insert, read, update, delete). Every provider/count/operation test
has its own 120-second wall-clock limit. The benchmark project is built once
per provider job.

Each independent test attempts up to 100 samples and reports the minimum of
the last up to 20 completed samples, plus the median and actual sample count.
Results are consolidated under
[Benchmarks/Results/DataBase/latest.md](../Results/DataBase/latest.md).

## Requirements and cautions

- Several existing projects target net5.0 and may need a matching runtime or retargeting.
- The older tests use Timing.run rather than one consistent BenchmarkDotNet setup.
- Workloads may create or delete directories under the process working directory.
- File-backed tests run in isolated temporary directories.
- Results are best-of-tail timing observations; compare only matching runner, runtime, commit, record shape, and workload configurations.
