# ArrayDb performance test

## What it measures

The ArrayDb benchmark project uses ArrayTable<TValue,TKey> to exercise database-style operations over the in-memory array-backed table.

The current Program.Main runs PerformanceTest(). That method creates a table keyed by Person.Name and performs a large sequence of inserts, updates, and deletes. The test is intended to expose the cost of table operations and the underlying key/index maintenance.

## Run

    dotnet run --project Benchmarks/Datawork/ArrayDb/TestOn_ArrayDB/_TestOn_ArrayDB.csproj -c Release

The executable currently targets net5.0 and references the main Monsajem_incs project. A matching .NET runtime may be required to execute it.

## Other test paths

The program also contains a SimpleTest and a SafeTest implementation, but they are not selected by Main in the current revision. The source includes older commented relation experiments.

## Interpreting the measurement

- The workload uses generated sequential string keys.
- Insert/update/delete happen in separate timing blocks.
- The test is in-memory; it does not measure disk persistence.
- It is a hand-written stress/performance experiment rather than a fully configured BenchmarkDotNet benchmark.

Change the record count and operation pattern only after preserving a baseline. Verify final table contents when changing the workload, and do not compare its elapsed times directly with disk-backed database benchmarks.
