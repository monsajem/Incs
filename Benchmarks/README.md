# Performance benchmarks

## Purpose

This directory contains executable performance experiments for selected data structures, database providers, and serialization paths. Treat them as measurement/sample code rather than production API.

## Projects

- Datawork: array, file database, key-value database, serialization, stream collection, and database provider workloads.
- DatabaseProviders: sequential, manually triggered CRUD measurements for ArrayTable, DirectoryTable, KeyValue.DirBased.Table, StreamTable, and CDNTable.
- Serializer: comparison sample using BenchmarkDotNet and several external serializers.

## Database provider benchmark

The database provider workflow runs only on an explicit `workflow_dispatch`. It never starts because of pushes, pull requests, or a schedule. One Windows runner executes all providers, record counts, and operations sequentially; only one benchmark process is active at a time. Each independent provider/count/operation test is capped at 120 seconds.

Each test attempts up to 100 samples and reports the minimum of the last up to 20 completed samples, along with Mean, 95% confidence half-width, StdDev, Median, allocation, GC counts, and ratio against ArrayTable.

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
