# Array extension and StreamCollection stress tests

This project compares insertion and read patterns for the Monsajem tree-based array, an external B-tree implementation, SortedSet, and LinkedList. It then uses a StreamCollection<string> with randomized SafeTest and SafeTestBinary flows and a BugTest reproduction path.

## Run

    dotnet run --project Tests/Datawork/ArrayExtentions/Test/_Test.csproj -c Release

The test project targets net8.0 and references the main library.

## Default sequence

Main currently runs:
1. ReadPerformaceTest: builds collections with up to one million values and compares construction/indexed-read/traversal timings.
2. Opens or creates a file named DB and wraps it in StreamCollection<string>.
3. Runs SafeTest and SafeTestBinary.
4. Runs BugTest.

The methods PerformaceTest and other experiments in Program.cs are present but not selected by Main.

## Important details

- The read test uses Timing.run and writes a small set of timing lines to the console.
- The DB file is in Environment.CurrentDirectory. The program deletes an existing DB file before opening it.
- Randomized tests may expose edge cases and can take time.
- The test also imports an external _Test_btree_v2 BTree implementation. Restore/build dependencies before comparing it.

Run from a disposable working directory. When changing the test, add assertions against a simple reference array/list and preserve the random seed for reproducibility.
