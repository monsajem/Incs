# Performance benchmarks

## Purpose

This directory contains executable performance experiments for selected data structures and serialization paths. It is separate from the main library and should be treated as measurement/sample code rather than as part of the production API.

## Projects

- Datawork: array, file database, key-value database, serialization, and stream collection workloads.
- DatabaseProviders: automated CRUD throughput measurements for each runnable database provider, with GitHub Actions reports under Results.
- Serializer: comparison sample using BenchmarkDotNet and several external serializers.

See the DatabaseProviders README for workload details and the Results folder for generated measurements.

## Run a benchmark project

Run a specific project rather than attempting to execute the folder itself:

    dotnet run --project Benchmarks/Datawork/StreamColection/_test/_test.csproj -c Release

The data-work projects in this repository target older .NET versions (many target net5.0). Use a compatible SDK/runtime or update the target framework and dependencies before running them with a newer .NET installation.

## Reading the results

The projects use a mix of the Timing helper and BenchmarkDotNet. They are not all configured with identical warm-up, iteration, memory diagnostics, or input datasets. Results from different projects are therefore not directly comparable.

Before reporting a performance result:
1. Build in Release mode.
2. Run on the same machine and runtime as the comparison.
3. Use the same input size and operation mix.
4. Repeat measurements and record the runtime, hardware, commit, and settings.
5. Check correctness after each benchmark workload.

Some test programs create or delete data files and directories under the process working directory. Run them in a dedicated temporary working directory.
