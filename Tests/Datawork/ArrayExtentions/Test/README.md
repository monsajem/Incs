# Array extension test executable

## Run

    dotnet run --project Tests/Datawork/ArrayExtentions/Test/_Test.csproj -c Release

This project targets net8.0 and references Monsajem_incs.

## Enabled workload

The current Main calls ReadPerformaceTest(), opens a local DB file, creates a StreamCollection<string>, runs SafeTest and SafeTestBinary, and finishes with BugTest.

ReadPerformaceTest compares one-million-element construction and read/traversal patterns between:
- The external BTree<int> test implementation.
- Monsajem_Incs.Collection.Array.TreeBased.Array<int>.
- SortedSet<int>.
- LinkedList<int>.

The test reports Timing.run results; it is a manual performance comparison, not BenchmarkDotNet.

## Safety and verification

The program deletes DB in the working directory. Run it in an isolated folder. For randomized tests, add a deterministic random seed and compare every operation with a reference collection so a failing operation sequence can be reproduced.
