# Performance benchmarks

## Purpose

This directory contains executable performance experiments for selected data structures, database providers, and serialization paths. Treat them as measurement/sample code rather than production API.

## Projects

- Datawork: array, file database, key-value database, serialization, stream collection, and database provider workloads.
- DatabaseProviders: manual, sequential performance measurements for ArrayTable, DirectoryTable, KeyValue.DirBased.Table, StreamTable, and CDNTable.
- Serializer: comparison sample using BenchmarkDotNet and several external serializers.

## Legacy + RuntimeSerializer vs MessagePack benchmark

The three-way fixed-iteration comparison of the legacy serializer, RuntimeSerializer,
and MessagePack is in [Serializer/RuntimeVsMessagePack](Serializer/RuntimeVsMessagePack/README.md).
Its GitHub Actions workflow is manual-only: it has `workflow_dispatch` as its
only trigger and does not run on pushes, pull requests, or schedules. It runs
one million serialize calls and one million deserialize calls per phase for
each serializer and dataset, first for warm-up and then for the hot comparison.
The Markdown report appears in the Actions run summary and both Markdown and
CSV reports are uploaded as an artifact.

## Database provider benchmark

The database provider workflow runs only on an explicit workflow_dispatch. It never starts because of pushes, pull requests, or a schedule. One Windows runner executes five providers and four dataset sizes sequentially. There is one process for each provider/count pair, and all four operation stages run inside that process.

For each pair, the table is filled exactly once. The sequence is FindItem, Update, Insert, Delete; each stage times 20 individual operations on records distributed across the original table. Initial records have even keys; 20 new odd keys are inserted between existing records across the table; then 20 other seeded rows are deleted. The final row count is checked, so the table does not need to be refilled between stages.

There is no per-test two-minute timeout. The workflow retains a 360-minute job-level ceiling.

The report uses Count, best/worst Action Time, best/worst actions/s, and Job Done (Count × Action Time). Job Done is an extrapolated estimate, not a measured full-table duration. The CSV also contains mean/median latency, allocation and GC diagnostics, and preparation time.

See [DatabaseProviders README](Datawork/DatabaseProviders/README.md), [latest Markdown report](Results/DataBase/latest.md), and [latest CSV](Results/DataBase/latest.csv).

## Run a benchmark project

Run a specific project rather than attempting to execute the folder itself:

    dotnet run --project Benchmarks/Datawork/StreamColection/_test/_test.csproj -c Release

The data-work projects in this repository target older .NET versions (many target net5.0). Use a compatible SDK/runtime or update the target framework and dependencies before running them with a newer .NET installation.

## Reading the results

The projects use a mix of the Timing helper, custom sampling, and BenchmarkDotNet. They do not all use identical warm-up, iteration, memory diagnostics, or input datasets. Results from different projects are therefore not directly comparable.

Before reporting a performance result:

1. Build in Release mode.
2. Run on the same machine and runtime as the comparison.
3. Use the same input size and operation mix.
4. Repeat measurements and record the runtime, hardware, commit, and settings.
5. Check correctness after each benchmark workload.

Some test programs create or delete data files and directories under the process working directory. Run them in a dedicated temporary working directory.
