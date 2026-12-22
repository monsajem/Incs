# Array extension stress tests

This directory contains the solution and executable test project for array and collection extension behavior.

The program exercises the library's stream collection and array helpers. Its current Main creates a local DB file, stores a StreamCollection<string>, and runs randomized SafeTest / SafeTestBinary flows followed by BugTest. Additional methods contain optional read and insertion/deletion timing experiments.

## Run

    dotnet run --project Benchmarks/Datawork/ArrayExtentions/Test/_Test.csproj -c Release

This project targets net8.0. It uses files under Environment.CurrentDirectory, including DB and DebugLog, and can write test data while running.

## What to verify

- Insert and delete operations preserve collection length and order.
- Replacing an item returns the expected value.
- Stream-backed data remains readable after reopening the file.
- Randomized operations preserve the reference model.
- BugTest reproductions remain deterministic where possible.

This is primarily a stress/regression harness. It is not a clean benchmark suite: some timing methods are commented out and the default run performs randomized tests. Run it in a temporary directory, not beside valuable data.
