# KeyValueDB storage check

This benchmark area contains a console project that exercises the directory-backed KeyValueDB table implementation.

## Run

    dotnet run --project Benchmarks/Datawork/KeyValueDB/_Test/_Test.csproj -c Release

The current project targets net5.0 and references the main library.

## Current behavior

Main invokes TestLocalStorage(). It creates a KeyValue.DirBased.Table<Person,string>, inserts one person with the key extracted from Name, reads the first record, and then waits briefly before exiting.

This is currently a functional smoke test for basic local storage rather than a statistically rigorous performance benchmark. It does not report throughput or latency distributions.

## Storage caution

The sample uses a folder named tbl_Peson beneath Environment.CurrentDirectory. Use an isolated test directory, and dispose/release table resources according to the provider's IDisposable lifecycle when adapting the sample for longer-running tests.
