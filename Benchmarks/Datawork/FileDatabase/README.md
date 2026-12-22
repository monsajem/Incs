# FileDatabase performance tests

## Purpose

This project measures the DirectoryTable<TValue,TKey> provider, including file-backed record operations and table relations.

The current executable's Main calls PerformanceTest(). It creates a DirectoryTable backed by a directory beneath Environment.CurrentDirectory, performs insert, update, lookup, and delete loops, and measures each phase with Timing.run.

## Run

    dotnet run --project Benchmarks/Datawork/FileDatabase/Test/Test.csproj -c Release

Check the actual project filename in the solution before running; the executable project is under Test and targets an older .NET version in this repository.

## Workload

The enabled PerformanceTest currently uses 10,000 Person2 records. It measures:
- Insert with generated keys.
- Update using a value-selector callback.
- Update using an explicit lookup value.
- Lookup by key.
- Delete by key.

The source also contains Test and Test2 methods for exercising relation setup and related-table behavior. PerformanceTestMixed is a randomized insert/update/delete workload; these methods are not selected by Main by default.

## Data safety and measurement

The test deletes some output directories at startup before rebuilding them. Run it only in a dedicated temporary directory. The workload is disk-backed and should not be compared directly with ArrayDb or memory-only benchmarks. Record the filesystem, storage device, runtime, and record count when collecting results.
