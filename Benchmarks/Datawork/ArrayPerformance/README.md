# Array performance benchmarks

This project measures the concrete array implementations that use the shared Monsajem Array base contract. It is separate from the database benchmark and runs each implementation/count combination in its own process so one test does not retain the previous test's heap and collection state.

## Implementations

- DynamicSize.Array<T>
- FixedSize.Array<T>
- Hyper.Array<T>
- ArrayHuge<T>
- TreeBased.Array<T>
- Base.DynamicArray<T>, using a delegate-backed System.Array store
- StreamCollection<T>, which is implemented under Datawork/Stream but derives from the same Array base interface

The internal MultiplierSize.Array<T> cannot be instantiated from this external benchmark project. The Array/Stream/Array_.cs file is currently commented out, so it does not provide a compiled implementation. Abstract types in _Base are tested through their concrete descendants.

## Workloads

For each implementation and data size the harness records:

- Append/build
- Random indexed reads
- Sequential enumeration
- In-place updates
- Random-position insertion and deletion of the inserted items
- Random-position deletion of existing items, followed by restoration outside the timed section
- ToArray copy
- IPointerArray view traversal
- BinarySearch over a sorted dataset

Each workload uses the median of three samples. The tested collection is checked for expected length and representative values after structural changes. The operation counts are held constant across implementations for a given data size.

## Data sizes

The workflow runs 1,000, 10,000, 100,000 and 1,000,000 items. The suite is sequential and may take substantial time, particularly for stream-backed storage and random-position operations.

## Run locally

Build:

    dotnet build Benchmarks/Datawork/ArrayPerformance/ArrayPerformance.csproj -c Release -p:Optimize=true

Run one combination:

    dotnet run --project Benchmarks/Datawork/ArrayPerformance/ArrayPerformance.csproj -c Release -- --implementation tree-based --count 100000 --output result.json

Generate reports:

    python Benchmarks/Datawork/ArrayPerformance/generate_report.py benchmark-results Benchmarks/Results/ArrayPerformance/latest.md Benchmarks/Results/ArrayPerformance/latest.csv

The GitHub Actions workflow is manually dispatched, like the database performance workflow. It uploads the raw JSON files and reports as an artifact, then updates the latest Markdown and CSV reports on the selected branch.
