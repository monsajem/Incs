# Array performance benchmarks

This project benchmarks the concrete array implementations under Monsajem_incs/BasicFrameWorks/Datawork/Array through their shared Monsajem_Incs.Collection.Array.Base.IArray<T> contract from _Base. Every implementation/count pair runs in its own process, sequentially, on the same Windows runner.

## Implementations

- ArrayBased.DynamicSize.Array<T>
- ArrayBased.FixedSize.Array<T>
- ArrayBased.MultiplierSize.Array<T> (internal type, created through reflection without changing the library's visibility)
- ArrayBased.Hyper.Array<T>
- ArrayBased.Hyper.ArrayHuge<T>
- TreeBased.Array<T> (AVL tree)
- BTreeBased.Array<T> (B+ tree)
- Base.DynamicArray<T> (delegate-backed adapter using a System.Array store)

ArrayBased.OneArrayBase.Array<T, TOwner> and the abstract _Base types are exercised through their concrete descendants. The Array/Stream/Array_.cs source is currently commented out, so it is not a compiled implementation. The Array/Extentions folder contains helper methods for CLR arrays rather than a separate IArray<T> storage implementation; it is documented as such in the generated report.

## Workloads

The benchmark measures:

- Initial append/build
- Random indexed reads
- Sequential enumeration
- In-place updates
- Random-position insertions and deletions
- Random-position deletion of existing values, followed by restoration outside the timed section
- ToArray copy
- Shared _Base Browse projection and predicate Count
- Shared _Base FromTo range copy and traversal
- _Base IPointerArray view traversal
- _Base IQueryable pipeline execution
- BinarySearch, BinaryInsert, BinaryDelete and BinaryUpdate

The common base workloads use the same API and operation counts across all implementations. The benchmark validates the full logical sequence after structural mutation tests, not just the final length.

Each workload uses the median of three measured samples after an untimed warm-up. Initial build is also warmed up before samples are collected. Results include elapsed milliseconds, nanoseconds per operation, sample count, operation count and a checksum.

## Data sizes

The workflow runs 100, 1,000, 10,000, 100,000 and 1,000,000 items. With eight implementations, each complete run contains 40 implementation/count combinations.

## Run locally

Build:

    dotnet build Benchmarks/Datawork/ArrayPerformance/ArrayPerformance.csproj -c Release -p:Optimize=true

Run one combination:

    dotnet run --project Benchmarks/Datawork/ArrayPerformance/ArrayPerformance.csproj -c Release -- --implementation b-tree-based --count 100000 --output result.json

Other implementation IDs are dynamic-size, fixed-size, multiplier-size, hyper-array, array-huge, tree-based and dynamic-adapter.

Generate reports:

    python Benchmarks/Datawork/ArrayPerformance/generate_report.py array-benchmark-results Benchmarks/Results/ArrayPerformance/latest.md Benchmarks/Results/ArrayPerformance/latest.csv

The GitHub Actions workflow is manually dispatched, like the database performance workflow. It shares the database workflow's concurrency lock so the two performance suites never overlap. It uploads raw JSON result files and the Markdown/CSV reports as a 90-day artifact, then updates the latest reports on the selected branch.
