# Datawork benchmarks

This directory contains executable experiments for the data structure and database modules.

## Workloads

| Folder | Main workload |
|---|---|
| ArrayDb | Large insert/update/delete workloads against ArrayTable |
| ArrayExtentions | Randomized and stress tests for collection/array operations, plus optional read/insert/delete timing methods |
| DatabaseProviders | Automated, isolated CRUD throughput benchmarks for ArrayTable, DirectoryTable, KeyValue.DirBased, StreamTable, and CDNTable |
| FileDatabase | DirectoryTable insert, update, lookup, delete, relation, and mixed-operation workloads |
| KeyValueDB | A basic directory-backed key-value table storage check |
| Serialization | Repeated serialization/deserialization of an object graph |
| StreamColection | StreamCollection insertion, replacement, lookup, and deletion throughput |

## Run one project

For example:

    dotnet run --project Benchmarks/Datawork/FileDatabase/Test/Program.csproj -c Release

For the automated database-provider suite, see DatabaseProviders/README.md. GitHub Actions runs five provider jobs; each builds once and then attempts the 100, 1,000, 10,000, and 1,000,000 record cases in separate processes. Every individual case has a hard 120-second time limit. Results are consolidated under Benchmarks/Results/DataBase/latest.md.

Each folder has its own solution or executable project. Run only the workload you intend to measure.

## Requirements and cautions

- Several existing projects target net5.0 and may need a matching runtime or project retargeting.
- The older tests use Timing.run rather than one consistent BenchmarkDotNet setup.
- Workloads may create or delete directories/files under Environment.CurrentDirectory.
- File-backed tests should run on an isolated test directory with no valuable data.
- The older code is experimental; inspect the Main method to see which test is enabled by default. Some additional methods are commented out.
