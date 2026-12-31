# Array performance benchmarks

- Benchmark combinations: **40**
- Passed: **40**
- Failed: **0**
- Branch: main
- Commit: e803c31ac2fba6c98c793d7deaa881f7f2c7f3f5
- Run ID: 52919358365
- Event: workflow_dispatch
- CPU: AMD EPYC 9V45 96-Core Processor                
- RAM: 15.99 GB
- Logical processors: 4
- Run note: —

Each workload reports the median of three measured samples. Operation counts are per sample.
All implementations are built and exercised sequentially on the same runner. Compare results from the same run; runner hardware and load affect absolute timings.

## Results

### 100 items

| Workload | Implementation | Median (ms) | ns / operation | Operations / sample | Samples |
|---|---|---:|---:|---:|---:|
| AppendBuild | Dynamic-size array | 0.007 | 73.00 | 100 | 3 |
| RandomIndexRead | Dynamic-size array | 0.095 | 1.90 | 50,000 | 3 |
| SequentialEnumeration | Dynamic-size array | 0.003 | 30.00 | 100 | 3 |
| InPlaceUpdate | Dynamic-size array | 0.017 | 16.50 | 1,000 | 3 |
| RandomInsert | Dynamic-size array | 0.007 | 132.00 | 50 | 3 |
| RandomDeleteInsertedItems | Dynamic-size array | 0.004 | 74.00 | 50 | 3 |
| RandomDelete | Dynamic-size array | 0.003 | 68.00 | 50 | 3 |
| ToArrayCopy | Dynamic-size array | 0.000 | 1.00 | 100 | 3 |
| BrowseProjection | Dynamic-size array | 0.001 | 13.00 | 100 | 3 |
| PredicateCount | Dynamic-size array | 0.002 | 16.00 | 100 | 3 |
| RangeCopyAndTraversal | Dynamic-size array | 0.002 | 32.00 | 50 | 3 |
| QueryablePipeline | Dynamic-size array | 0.005 | 106.00 | 50 | 3 |
| PointerViewTraversal | Dynamic-size array | 0.001 | 24.00 | 50 | 3 |
| BinarySearch | Dynamic-size array | 0.085 | 84.90 | 1,000 | 3 |
| BinaryInsert | Dynamic-size array | 0.009 | 188.00 | 50 | 3 |
| BinaryDelete | Dynamic-size array | 0.008 | 160.00 | 50 | 3 |
| BinaryUpdate | Dynamic-size array | 0.017 | 332.00 | 50 | 3 |
| AppendBuild | Fixed-capacity array | 0.005 | 46.00 | 100 | 3 |
| RandomIndexRead | Fixed-capacity array | 0.073 | 1.46 | 50,000 | 3 |
| SequentialEnumeration | Fixed-capacity array | 0.002 | 23.00 | 100 | 3 |
| InPlaceUpdate | Fixed-capacity array | 0.013 | 12.80 | 1,000 | 3 |
| RandomInsert | Fixed-capacity array | 0.004 | 82.00 | 50 | 3 |
| RandomDeleteInsertedItems | Fixed-capacity array | 0.003 | 56.00 | 50 | 3 |
| RandomDelete | Fixed-capacity array | 0.003 | 50.00 | 50 | 3 |
| ToArrayCopy | Fixed-capacity array | 0.000 | 1.00 | 100 | 3 |
| BrowseProjection | Fixed-capacity array | 0.001 | 11.00 | 100 | 3 |
| PredicateCount | Fixed-capacity array | 0.001 | 12.00 | 100 | 3 |
| RangeCopyAndTraversal | Fixed-capacity array | 0.001 | 28.00 | 50 | 3 |
| QueryablePipeline | Fixed-capacity array | 0.004 | 72.00 | 50 | 3 |
| PointerViewTraversal | Fixed-capacity array | 0.001 | 14.00 | 50 | 3 |
| BinarySearch | Fixed-capacity array | 0.081 | 80.80 | 1,000 | 3 |
| BinaryInsert | Fixed-capacity array | 0.009 | 180.00 | 50 | 3 |
| BinaryDelete | Fixed-capacity array | 0.008 | 154.00 | 50 | 3 |
| BinaryUpdate | Fixed-capacity array | 0.015 | 308.00 | 50 | 3 |
| AppendBuild | Multiplier-size array (internal, reflection-created) | 0.007 | 72.00 | 100 | 3 |
| RandomIndexRead | Multiplier-size array (internal, reflection-created) | 0.077 | 1.54 | 50,000 | 3 |
| SequentialEnumeration | Multiplier-size array (internal, reflection-created) | 0.003 | 25.00 | 100 | 3 |
| InPlaceUpdate | Multiplier-size array (internal, reflection-created) | 0.013 | 13.00 | 1,000 | 3 |
| RandomInsert | Multiplier-size array (internal, reflection-created) | 0.005 | 94.00 | 50 | 3 |
| RandomDeleteInsertedItems | Multiplier-size array (internal, reflection-created) | 0.128 | 2,566.00 | 50 | 3 |
| RandomDelete | Multiplier-size array (internal, reflection-created) | 0.115 | 2,302.00 | 50 | 3 |
| ToArrayCopy | Multiplier-size array (internal, reflection-created) | 0.000 | 1.00 | 100 | 3 |
| BrowseProjection | Multiplier-size array (internal, reflection-created) | 0.001 | 12.00 | 100 | 3 |
| PredicateCount | Multiplier-size array (internal, reflection-created) | 0.001 | 12.00 | 100 | 3 |
| RangeCopyAndTraversal | Multiplier-size array (internal, reflection-created) | 0.003 | 60.00 | 50 | 3 |
| QueryablePipeline | Multiplier-size array (internal, reflection-created) | 0.004 | 80.00 | 50 | 3 |
| PointerViewTraversal | Multiplier-size array (internal, reflection-created) | 0.002 | 38.00 | 50 | 3 |
| BinarySearch | Multiplier-size array (internal, reflection-created) | 0.065 | 65.10 | 1,000 | 3 |
| BinaryInsert | Multiplier-size array (internal, reflection-created) | 0.007 | 148.00 | 50 | 3 |
| BinaryDelete | Multiplier-size array (internal, reflection-created) | 0.164 | 3,280.00 | 50 | 3 |
| BinaryUpdate | Multiplier-size array (internal, reflection-created) | 0.011 | 226.00 | 50 | 3 |
| AppendBuild | Segmented Hyper.Array | 0.007 | 74.00 | 100 | 3 |
| RandomIndexRead | Segmented Hyper.Array | 1.321 | 26.43 | 50,000 | 3 |
| SequentialEnumeration | Segmented Hyper.Array | 0.008 | 76.00 | 100 | 3 |
| InPlaceUpdate | Segmented Hyper.Array | 0.038 | 37.60 | 1,000 | 3 |
| RandomInsert | Segmented Hyper.Array | 0.005 | 104.00 | 50 | 3 |
| RandomDeleteInsertedItems | Segmented Hyper.Array | 0.007 | 134.00 | 50 | 3 |
| RandomDelete | Segmented Hyper.Array | 0.006 | 130.00 | 50 | 3 |
| ToArrayCopy | Segmented Hyper.Array | 0.004 | 40.00 | 100 | 3 |
| BrowseProjection | Segmented Hyper.Array | 0.003 | 29.00 | 100 | 3 |
| PredicateCount | Segmented Hyper.Array | 0.008 | 77.00 | 100 | 3 |
| RangeCopyAndTraversal | Segmented Hyper.Array | 0.015 | 300.00 | 50 | 3 |
| QueryablePipeline | Segmented Hyper.Array | 0.013 | 258.00 | 50 | 3 |
| PointerViewTraversal | Segmented Hyper.Array | 0.003 | 60.00 | 50 | 3 |
| BinarySearch | Segmented Hyper.Array | 0.303 | 302.90 | 1,000 | 3 |
| BinaryInsert | Segmented Hyper.Array | 0.022 | 438.00 | 50 | 3 |
| BinaryDelete | Segmented Hyper.Array | 0.022 | 434.00 | 50 | 3 |
| BinaryUpdate | Segmented Hyper.Array | 0.037 | 748.00 | 50 | 3 |
| AppendBuild | ArrayHuge (segmented preset) | 0.016 | 158.00 | 100 | 3 |
| RandomIndexRead | ArrayHuge (segmented preset) | 2.601 | 52.01 | 50,000 | 3 |
| SequentialEnumeration | ArrayHuge (segmented preset) | 0.013 | 125.00 | 100 | 3 |
| InPlaceUpdate | ArrayHuge (segmented preset) | 0.068 | 67.60 | 1,000 | 3 |
| RandomInsert | ArrayHuge (segmented preset) | 0.013 | 250.00 | 50 | 3 |
| RandomDeleteInsertedItems | ArrayHuge (segmented preset) | 0.010 | 208.00 | 50 | 3 |
| RandomDelete | ArrayHuge (segmented preset) | 0.013 | 260.00 | 50 | 3 |
| ToArrayCopy | ArrayHuge (segmented preset) | 0.011 | 109.00 | 100 | 3 |
| BrowseProjection | ArrayHuge (segmented preset) | 0.008 | 76.00 | 100 | 3 |
| PredicateCount | ArrayHuge (segmented preset) | 0.008 | 84.00 | 100 | 3 |
| RangeCopyAndTraversal | ArrayHuge (segmented preset) | 0.032 | 638.00 | 50 | 3 |
| QueryablePipeline | ArrayHuge (segmented preset) | 0.015 | 300.00 | 50 | 3 |
| PointerViewTraversal | ArrayHuge (segmented preset) | 0.002 | 44.00 | 50 | 3 |
| BinarySearch | ArrayHuge (segmented preset) | 0.492 | 492.10 | 1,000 | 3 |
| BinaryInsert | ArrayHuge (segmented preset) | 0.030 | 608.00 | 50 | 3 |
| BinaryDelete | ArrayHuge (segmented preset) | 0.038 | 756.00 | 50 | 3 |
| BinaryUpdate | ArrayHuge (segmented preset) | 0.066 | 1,322.00 | 50 | 3 |
| AppendBuild | Tree-based array (AVL) | 0.038 | 379.00 | 100 | 3 |
| RandomIndexRead | Tree-based array (AVL) | 0.121 | 2.42 | 50,000 | 3 |
| SequentialEnumeration | Tree-based array (AVL) | 0.003 | 30.00 | 100 | 3 |
| InPlaceUpdate | Tree-based array (AVL) | 0.134 | 133.90 | 1,000 | 3 |
| RandomInsert | Tree-based array (AVL) | 0.020 | 406.00 | 50 | 3 |
| RandomDeleteInsertedItems | Tree-based array (AVL) | 0.022 | 444.00 | 50 | 3 |
| RandomDelete | Tree-based array (AVL) | 0.018 | 362.00 | 50 | 3 |
| ToArrayCopy | Tree-based array (AVL) | 0.001 | 6.00 | 100 | 3 |
| BrowseProjection | Tree-based array (AVL) | 0.002 | 17.00 | 100 | 3 |
| PredicateCount | Tree-based array (AVL) | 0.001 | 13.00 | 100 | 3 |
| RangeCopyAndTraversal | Tree-based array (AVL) | 0.020 | 394.00 | 50 | 3 |
| QueryablePipeline | Tree-based array (AVL) | 0.005 | 96.00 | 50 | 3 |
| PointerViewTraversal | Tree-based array (AVL) | 0.002 | 30.00 | 50 | 3 |
| BinarySearch | Tree-based array (AVL) | 0.182 | 181.60 | 1,000 | 3 |
| BinaryInsert | Tree-based array (AVL) | 0.028 | 558.00 | 50 | 3 |
| BinaryDelete | Tree-based array (AVL) | 0.021 | 430.00 | 50 | 3 |
| BinaryUpdate | Tree-based array (AVL) | 0.041 | 822.00 | 50 | 3 |
| AppendBuild | B+ tree-based array | 0.016 | 157.00 | 100 | 3 |
| RandomIndexRead | B+ tree-based array | 2.138 | 42.77 | 50,000 | 3 |
| SequentialEnumeration | B+ tree-based array | 0.003 | 26.00 | 100 | 3 |
| InPlaceUpdate | B+ tree-based array | 0.134 | 134.40 | 1,000 | 3 |
| RandomInsert | B+ tree-based array | 0.015 | 294.00 | 50 | 3 |
| RandomDeleteInsertedItems | B+ tree-based array | 0.011 | 210.00 | 50 | 3 |
| RandomDelete | B+ tree-based array | 0.007 | 142.00 | 50 | 3 |
| ToArrayCopy | B+ tree-based array | 0.003 | 29.00 | 100 | 3 |
| BrowseProjection | B+ tree-based array | 0.004 | 37.00 | 100 | 3 |
| PredicateCount | B+ tree-based array | 0.001 | 14.00 | 100 | 3 |
| RangeCopyAndTraversal | B+ tree-based array | 0.007 | 144.00 | 50 | 3 |
| QueryablePipeline | B+ tree-based array | 0.004 | 76.00 | 50 | 3 |
| PointerViewTraversal | B+ tree-based array | 0.002 | 44.00 | 50 | 3 |
| BinarySearch | B+ tree-based array | 0.184 | 184.20 | 1,000 | 3 |
| BinaryInsert | B+ tree-based array | 0.020 | 406.00 | 50 | 3 |
| BinaryDelete | B+ tree-based array | 0.020 | 402.00 | 50 | 3 |
| BinaryUpdate | B+ tree-based array | 0.039 | 788.00 | 50 | 3 |
| AppendBuild | Delegate-backed DynamicArray | 0.006 | 61.00 | 100 | 3 |
| RandomIndexRead | Delegate-backed DynamicArray | 0.151 | 3.02 | 50,000 | 3 |
| SequentialEnumeration | Delegate-backed DynamicArray | 0.004 | 45.00 | 100 | 3 |
| InPlaceUpdate | Delegate-backed DynamicArray | 0.014 | 14.30 | 1,000 | 3 |
| RandomInsert | Delegate-backed DynamicArray | 0.002 | 40.00 | 50 | 3 |
| RandomDeleteInsertedItems | Delegate-backed DynamicArray | 0.002 | 42.00 | 50 | 3 |
| RandomDelete | Delegate-backed DynamicArray | 0.002 | 32.00 | 50 | 3 |
| ToArrayCopy | Delegate-backed DynamicArray | 0.000 | 3.00 | 100 | 3 |
| BrowseProjection | Delegate-backed DynamicArray | 0.001 | 12.00 | 100 | 3 |
| PredicateCount | Delegate-backed DynamicArray | 0.003 | 33.00 | 100 | 3 |
| RangeCopyAndTraversal | Delegate-backed DynamicArray | 0.003 | 60.00 | 50 | 3 |
| QueryablePipeline | Delegate-backed DynamicArray | 0.005 | 106.00 | 50 | 3 |
| PointerViewTraversal | Delegate-backed DynamicArray | 0.001 | 16.00 | 50 | 3 |
| BinarySearch | Delegate-backed DynamicArray | 0.069 | 68.90 | 1,000 | 3 |
| BinaryInsert | Delegate-backed DynamicArray | 0.005 | 94.00 | 50 | 3 |
| BinaryDelete | Delegate-backed DynamicArray | 0.004 | 86.00 | 50 | 3 |
| BinaryUpdate | Delegate-backed DynamicArray | 0.008 | 166.00 | 50 | 3 |

### 1,000 items

| Workload | Implementation | Median (ms) | ns / operation | Operations / sample | Samples |
|---|---|---:|---:|---:|---:|
| AppendBuild | Dynamic-size array | 0.028 | 27.80 | 1,000 | 3 |
| RandomIndexRead | Dynamic-size array | 0.105 | 2.10 | 50,000 | 3 |
| SequentialEnumeration | Dynamic-size array | 0.034 | 34.10 | 1,000 | 3 |
| InPlaceUpdate | Dynamic-size array | 0.017 | 16.80 | 1,000 | 3 |
| RandomInsert | Dynamic-size array | 0.008 | 160.00 | 50 | 3 |
| RandomDeleteInsertedItems | Dynamic-size array | 0.005 | 94.00 | 50 | 3 |
| RandomDelete | Dynamic-size array | 0.004 | 78.00 | 50 | 3 |
| ToArrayCopy | Dynamic-size array | 0.000 | 0.40 | 1,000 | 3 |
| BrowseProjection | Dynamic-size array | 0.012 | 12.30 | 1,000 | 3 |
| PredicateCount | Dynamic-size array | 0.013 | 12.80 | 1,000 | 3 |
| RangeCopyAndTraversal | Dynamic-size array | 0.020 | 40.00 | 500 | 3 |
| QueryablePipeline | Dynamic-size array | 0.036 | 73.00 | 500 | 3 |
| PointerViewTraversal | Dynamic-size array | 0.011 | 22.40 | 500 | 3 |
| BinarySearch | Dynamic-size array | 0.119 | 119.30 | 1,000 | 3 |
| BinaryInsert | Dynamic-size array | 0.012 | 248.00 | 50 | 3 |
| BinaryDelete | Dynamic-size array | 0.011 | 210.00 | 50 | 3 |
| BinaryUpdate | Dynamic-size array | 0.027 | 534.00 | 50 | 3 |
| AppendBuild | Fixed-capacity array | 0.027 | 26.80 | 1,000 | 3 |
| RandomIndexRead | Fixed-capacity array | 0.099 | 1.98 | 50,000 | 3 |
| SequentialEnumeration | Fixed-capacity array | 0.035 | 34.80 | 1,000 | 3 |
| InPlaceUpdate | Fixed-capacity array | 0.017 | 17.00 | 1,000 | 3 |
| RandomInsert | Fixed-capacity array | 0.007 | 146.00 | 50 | 3 |
| RandomDeleteInsertedItems | Fixed-capacity array | 0.004 | 88.00 | 50 | 3 |
| RandomDelete | Fixed-capacity array | 0.004 | 86.00 | 50 | 3 |
| ToArrayCopy | Fixed-capacity array | 0.000 | 0.40 | 1,000 | 3 |
| BrowseProjection | Fixed-capacity array | 0.013 | 13.50 | 1,000 | 3 |
| PredicateCount | Fixed-capacity array | 0.014 | 14.10 | 1,000 | 3 |
| RangeCopyAndTraversal | Fixed-capacity array | 0.022 | 43.60 | 500 | 3 |
| QueryablePipeline | Fixed-capacity array | 0.036 | 72.40 | 500 | 3 |
| PointerViewTraversal | Fixed-capacity array | 0.009 | 18.20 | 500 | 3 |
| BinarySearch | Fixed-capacity array | 0.117 | 117.30 | 1,000 | 3 |
| BinaryInsert | Fixed-capacity array | 0.011 | 228.00 | 50 | 3 |
| BinaryDelete | Fixed-capacity array | 0.009 | 180.00 | 50 | 3 |
| BinaryUpdate | Fixed-capacity array | 0.021 | 426.00 | 50 | 3 |
| AppendBuild | Multiplier-size array (internal, reflection-created) | 0.030 | 30.10 | 1,000 | 3 |
| RandomIndexRead | Multiplier-size array (internal, reflection-created) | 0.072 | 1.43 | 50,000 | 3 |
| SequentialEnumeration | Multiplier-size array (internal, reflection-created) | 0.023 | 23.00 | 1,000 | 3 |
| InPlaceUpdate | Multiplier-size array (internal, reflection-created) | 0.013 | 12.50 | 1,000 | 3 |
| RandomInsert | Multiplier-size array (internal, reflection-created) | 0.005 | 106.00 | 50 | 3 |
| RandomDeleteInsertedItems | Multiplier-size array (internal, reflection-created) | 0.003 | 66.00 | 50 | 3 |
| RandomDelete | Multiplier-size array (internal, reflection-created) | 0.003 | 58.00 | 50 | 3 |
| ToArrayCopy | Multiplier-size array (internal, reflection-created) | 0.000 | 0.30 | 1,000 | 3 |
| BrowseProjection | Multiplier-size array (internal, reflection-created) | 0.011 | 11.00 | 1,000 | 3 |
| PredicateCount | Multiplier-size array (internal, reflection-created) | 0.010 | 10.40 | 1,000 | 3 |
| RangeCopyAndTraversal | Multiplier-size array (internal, reflection-created) | 0.019 | 37.60 | 500 | 3 |
| QueryablePipeline | Multiplier-size array (internal, reflection-created) | 0.036 | 71.20 | 500 | 3 |
| PointerViewTraversal | Multiplier-size array (internal, reflection-created) | 0.010 | 20.20 | 500 | 3 |
| BinarySearch | Multiplier-size array (internal, reflection-created) | 0.117 | 116.50 | 1,000 | 3 |
| BinaryInsert | Multiplier-size array (internal, reflection-created) | 0.011 | 230.00 | 50 | 3 |
| BinaryDelete | Multiplier-size array (internal, reflection-created) | 0.009 | 176.00 | 50 | 3 |
| BinaryUpdate | Multiplier-size array (internal, reflection-created) | 0.021 | 414.00 | 50 | 3 |
| AppendBuild | Segmented Hyper.Array | 0.056 | 56.00 | 1,000 | 3 |
| RandomIndexRead | Segmented Hyper.Array | 1.854 | 37.08 | 50,000 | 3 |
| SequentialEnumeration | Segmented Hyper.Array | 0.061 | 60.80 | 1,000 | 3 |
| InPlaceUpdate | Segmented Hyper.Array | 0.049 | 49.30 | 1,000 | 3 |
| RandomInsert | Segmented Hyper.Array | 0.009 | 174.00 | 50 | 3 |
| RandomDeleteInsertedItems | Segmented Hyper.Array | 0.013 | 260.00 | 50 | 3 |
| RandomDelete | Segmented Hyper.Array | 0.009 | 186.00 | 50 | 3 |
| ToArrayCopy | Segmented Hyper.Array | 0.043 | 42.60 | 1,000 | 3 |
| BrowseProjection | Segmented Hyper.Array | 0.046 | 46.30 | 1,000 | 3 |
| PredicateCount | Segmented Hyper.Array | 0.054 | 54.30 | 1,000 | 3 |
| RangeCopyAndTraversal | Segmented Hyper.Array | 0.082 | 164.00 | 500 | 3 |
| QueryablePipeline | Segmented Hyper.Array | 0.064 | 128.20 | 500 | 3 |
| PointerViewTraversal | Segmented Hyper.Array | 0.028 | 55.20 | 500 | 3 |
| BinarySearch | Segmented Hyper.Array | 0.468 | 468.30 | 1,000 | 3 |
| BinaryInsert | Segmented Hyper.Array | 0.034 | 682.00 | 50 | 3 |
| BinaryDelete | Segmented Hyper.Array | 0.036 | 724.00 | 50 | 3 |
| BinaryUpdate | Segmented Hyper.Array | 0.066 | 1,322.00 | 50 | 3 |
| AppendBuild | ArrayHuge (segmented preset) | 0.092 | 91.80 | 1,000 | 3 |
| RandomIndexRead | ArrayHuge (segmented preset) | 3.056 | 61.12 | 50,000 | 3 |
| SequentialEnumeration | ArrayHuge (segmented preset) | 0.105 | 105.30 | 1,000 | 3 |
| InPlaceUpdate | ArrayHuge (segmented preset) | 0.094 | 94.00 | 1,000 | 3 |
| RandomInsert | ArrayHuge (segmented preset) | 0.010 | 196.00 | 50 | 3 |
| RandomDeleteInsertedItems | ArrayHuge (segmented preset) | 0.017 | 334.00 | 50 | 3 |
| RandomDelete | ArrayHuge (segmented preset) | 0.013 | 260.00 | 50 | 3 |
| ToArrayCopy | ArrayHuge (segmented preset) | 0.083 | 82.90 | 1,000 | 3 |
| BrowseProjection | ArrayHuge (segmented preset) | 0.075 | 75.10 | 1,000 | 3 |
| PredicateCount | ArrayHuge (segmented preset) | 0.076 | 76.10 | 1,000 | 3 |
| RangeCopyAndTraversal | ArrayHuge (segmented preset) | 0.123 | 245.20 | 500 | 3 |
| QueryablePipeline | ArrayHuge (segmented preset) | 0.089 | 178.20 | 500 | 3 |
| PointerViewTraversal | ArrayHuge (segmented preset) | 0.036 | 72.20 | 500 | 3 |
| BinarySearch | ArrayHuge (segmented preset) | 0.522 | 521.80 | 1,000 | 3 |
| BinaryInsert | ArrayHuge (segmented preset) | 0.038 | 768.00 | 50 | 3 |
| BinaryDelete | ArrayHuge (segmented preset) | 0.041 | 828.00 | 50 | 3 |
| BinaryUpdate | ArrayHuge (segmented preset) | 0.077 | 1,534.00 | 50 | 3 |
| AppendBuild | Tree-based array (AVL) | 0.582 | 581.70 | 1,000 | 3 |
| RandomIndexRead | Tree-based array (AVL) | 0.123 | 2.47 | 50,000 | 3 |
| SequentialEnumeration | Tree-based array (AVL) | 0.028 | 27.70 | 1,000 | 3 |
| InPlaceUpdate | Tree-based array (AVL) | 0.188 | 188.40 | 1,000 | 3 |
| RandomInsert | Tree-based array (AVL) | 0.028 | 554.00 | 50 | 3 |
| RandomDeleteInsertedItems | Tree-based array (AVL) | 0.026 | 528.00 | 50 | 3 |
| RandomDelete | Tree-based array (AVL) | 0.026 | 524.00 | 50 | 3 |
| ToArrayCopy | Tree-based array (AVL) | 0.008 | 8.40 | 1,000 | 3 |
| BrowseProjection | Tree-based array (AVL) | 0.018 | 18.20 | 1,000 | 3 |
| PredicateCount | Tree-based array (AVL) | 0.014 | 13.60 | 1,000 | 3 |
| RangeCopyAndTraversal | Tree-based array (AVL) | 0.241 | 482.60 | 500 | 3 |
| QueryablePipeline | Tree-based array (AVL) | 0.029 | 57.00 | 500 | 3 |
| PointerViewTraversal | Tree-based array (AVL) | 0.009 | 19.00 | 500 | 3 |
| BinarySearch | Tree-based array (AVL) | 0.293 | 293.30 | 1,000 | 3 |
| BinaryInsert | Tree-based array (AVL) | 0.030 | 592.00 | 50 | 3 |
| BinaryDelete | Tree-based array (AVL) | 0.029 | 578.00 | 50 | 3 |
| BinaryUpdate | Tree-based array (AVL) | 0.061 | 1,224.00 | 50 | 3 |
| AppendBuild | B+ tree-based array | 0.441 | 440.90 | 1,000 | 3 |
| RandomIndexRead | B+ tree-based array | 7.095 | 141.89 | 50,000 | 3 |
| SequentialEnumeration | B+ tree-based array | 0.025 | 24.60 | 1,000 | 3 |
| InPlaceUpdate | B+ tree-based array | 0.299 | 298.70 | 1,000 | 3 |
| RandomInsert | B+ tree-based array | 0.016 | 318.00 | 50 | 3 |
| RandomDeleteInsertedItems | B+ tree-based array | 0.015 | 310.00 | 50 | 3 |
| RandomDelete | B+ tree-based array | 0.017 | 344.00 | 50 | 3 |
| ToArrayCopy | B+ tree-based array | 0.106 | 106.40 | 1,000 | 3 |
| BrowseProjection | B+ tree-based array | 0.115 | 115.20 | 1,000 | 3 |
| PredicateCount | B+ tree-based array | 0.015 | 15.40 | 1,000 | 3 |
| RangeCopyAndTraversal | B+ tree-based array | 0.195 | 390.80 | 500 | 3 |
| QueryablePipeline | B+ tree-based array | 0.026 | 52.40 | 500 | 3 |
| PointerViewTraversal | B+ tree-based array | 0.059 | 118.20 | 500 | 3 |
| BinarySearch | B+ tree-based array | 0.437 | 437.00 | 1,000 | 3 |
| BinaryInsert | B+ tree-based array | 0.041 | 816.00 | 50 | 3 |
| BinaryDelete | B+ tree-based array | 0.040 | 808.00 | 50 | 3 |
| BinaryUpdate | B+ tree-based array | 0.084 | 1,680.00 | 50 | 3 |
| AppendBuild | Delegate-backed DynamicArray | 0.035 | 34.60 | 1,000 | 3 |
| RandomIndexRead | Delegate-backed DynamicArray | 0.140 | 2.80 | 50,000 | 3 |
| SequentialEnumeration | Delegate-backed DynamicArray | 0.038 | 38.40 | 1,000 | 3 |
| InPlaceUpdate | Delegate-backed DynamicArray | 0.013 | 13.40 | 1,000 | 3 |
| RandomInsert | Delegate-backed DynamicArray | 0.003 | 58.00 | 50 | 3 |
| RandomDeleteInsertedItems | Delegate-backed DynamicArray | 0.002 | 44.00 | 50 | 3 |
| RandomDelete | Delegate-backed DynamicArray | 0.002 | 36.00 | 50 | 3 |
| ToArrayCopy | Delegate-backed DynamicArray | 0.005 | 5.30 | 1,000 | 3 |
| BrowseProjection | Delegate-backed DynamicArray | 0.013 | 13.30 | 1,000 | 3 |
| PredicateCount | Delegate-backed DynamicArray | 0.029 | 28.80 | 1,000 | 3 |
| RangeCopyAndTraversal | Delegate-backed DynamicArray | 0.036 | 72.80 | 500 | 3 |
| QueryablePipeline | Delegate-backed DynamicArray | 0.039 | 77.60 | 500 | 3 |
| PointerViewTraversal | Delegate-backed DynamicArray | 0.007 | 14.00 | 500 | 3 |
| BinarySearch | Delegate-backed DynamicArray | 0.103 | 103.40 | 1,000 | 3 |
| BinaryInsert | Delegate-backed DynamicArray | 0.006 | 120.00 | 50 | 3 |
| BinaryDelete | Delegate-backed DynamicArray | 0.006 | 112.00 | 50 | 3 |
| BinaryUpdate | Delegate-backed DynamicArray | 0.012 | 244.00 | 50 | 3 |

### 10,000 items

| Workload | Implementation | Median (ms) | ns / operation | Operations / sample | Samples |
|---|---|---:|---:|---:|---:|
| AppendBuild | Dynamic-size array | 0.053 | 5.28 | 10,000 | 3 |
| RandomIndexRead | Dynamic-size array | 0.072 | 1.44 | 50,000 | 3 |
| SequentialEnumeration | Dynamic-size array | 0.050 | 4.98 | 10,000 | 3 |
| InPlaceUpdate | Dynamic-size array | 0.013 | 12.80 | 1,000 | 3 |
| RandomInsert | Dynamic-size array | 0.043 | 427.00 | 100 | 3 |
| RandomDeleteInsertedItems | Dynamic-size array | 0.021 | 215.00 | 100 | 3 |
| RandomDelete | Dynamic-size array | 0.018 | 177.00 | 100 | 3 |
| ToArrayCopy | Dynamic-size array | 0.015 | 1.50 | 10,000 | 3 |
| BrowseProjection | Dynamic-size array | 0.063 | 6.31 | 10,000 | 3 |
| PredicateCount | Dynamic-size array | 0.116 | 11.61 | 10,000 | 3 |
| RangeCopyAndTraversal | Dynamic-size array | 0.057 | 11.44 | 5,000 | 3 |
| QueryablePipeline | Dynamic-size array | 0.116 | 23.18 | 5,000 | 3 |
| PointerViewTraversal | Dynamic-size array | 0.055 | 10.98 | 5,000 | 3 |
| BinarySearch | Dynamic-size array | 0.117 | 117.50 | 1,000 | 3 |
| BinaryInsert | Dynamic-size array | 0.044 | 441.00 | 100 | 3 |
| BinaryDelete | Dynamic-size array | 0.032 | 316.00 | 100 | 3 |
| BinaryUpdate | Dynamic-size array | 0.079 | 792.00 | 100 | 3 |
| AppendBuild | Fixed-capacity array | 0.028 | 2.79 | 10,000 | 3 |
| RandomIndexRead | Fixed-capacity array | 0.070 | 1.40 | 50,000 | 3 |
| SequentialEnumeration | Fixed-capacity array | 0.047 | 4.66 | 10,000 | 3 |
| InPlaceUpdate | Fixed-capacity array | 0.012 | 12.30 | 1,000 | 3 |
| RandomInsert | Fixed-capacity array | 0.068 | 682.00 | 100 | 3 |
| RandomDeleteInsertedItems | Fixed-capacity array | 0.020 | 200.00 | 100 | 3 |
| RandomDelete | Fixed-capacity array | 0.016 | 164.00 | 100 | 3 |
| ToArrayCopy | Fixed-capacity array | 0.014 | 1.37 | 10,000 | 3 |
| BrowseProjection | Fixed-capacity array | 0.060 | 5.98 | 10,000 | 3 |
| PredicateCount | Fixed-capacity array | 0.094 | 9.37 | 10,000 | 3 |
| RangeCopyAndTraversal | Fixed-capacity array | 0.050 | 10.00 | 5,000 | 3 |
| QueryablePipeline | Fixed-capacity array | 0.119 | 23.86 | 5,000 | 3 |
| PointerViewTraversal | Fixed-capacity array | 0.054 | 10.74 | 5,000 | 3 |
| BinarySearch | Fixed-capacity array | 0.112 | 112.10 | 1,000 | 3 |
| BinaryInsert | Fixed-capacity array | 0.042 | 423.00 | 100 | 3 |
| BinaryDelete | Fixed-capacity array | 0.029 | 294.00 | 100 | 3 |
| BinaryUpdate | Fixed-capacity array | 0.071 | 711.00 | 100 | 3 |
| AppendBuild | Multiplier-size array (internal, reflection-created) | 0.038 | 3.76 | 10,000 | 3 |
| RandomIndexRead | Multiplier-size array (internal, reflection-created) | 0.074 | 1.48 | 50,000 | 3 |
| SequentialEnumeration | Multiplier-size array (internal, reflection-created) | 0.049 | 4.89 | 10,000 | 3 |
| InPlaceUpdate | Multiplier-size array (internal, reflection-created) | 0.013 | 12.60 | 1,000 | 3 |
| RandomInsert | Multiplier-size array (internal, reflection-created) | 0.041 | 408.00 | 100 | 3 |
| RandomDeleteInsertedItems | Multiplier-size array (internal, reflection-created) | 0.022 | 216.00 | 100 | 3 |
| RandomDelete | Multiplier-size array (internal, reflection-created) | 0.019 | 186.00 | 100 | 3 |
| ToArrayCopy | Multiplier-size array (internal, reflection-created) | 0.015 | 1.46 | 10,000 | 3 |
| BrowseProjection | Multiplier-size array (internal, reflection-created) | 0.069 | 6.88 | 10,000 | 3 |
| PredicateCount | Multiplier-size array (internal, reflection-created) | 0.099 | 9.91 | 10,000 | 3 |
| RangeCopyAndTraversal | Multiplier-size array (internal, reflection-created) | 0.059 | 11.80 | 5,000 | 3 |
| QueryablePipeline | Multiplier-size array (internal, reflection-created) | 0.120 | 23.96 | 5,000 | 3 |
| PointerViewTraversal | Multiplier-size array (internal, reflection-created) | 0.058 | 11.52 | 5,000 | 3 |
| BinarySearch | Multiplier-size array (internal, reflection-created) | 0.132 | 131.60 | 1,000 | 3 |
| BinaryInsert | Multiplier-size array (internal, reflection-created) | 0.044 | 443.00 | 100 | 3 |
| BinaryDelete | Multiplier-size array (internal, reflection-created) | 0.030 | 302.00 | 100 | 3 |
| BinaryUpdate | Multiplier-size array (internal, reflection-created) | 0.075 | 751.00 | 100 | 3 |
| AppendBuild | Segmented Hyper.Array | 0.550 | 55.04 | 10,000 | 3 |
| RandomIndexRead | Segmented Hyper.Array | 3.357 | 67.14 | 50,000 | 3 |
| SequentialEnumeration | Segmented Hyper.Array | 0.612 | 61.17 | 10,000 | 3 |
| InPlaceUpdate | Segmented Hyper.Array | 0.080 | 79.70 | 1,000 | 3 |
| RandomInsert | Segmented Hyper.Array | 0.029 | 288.00 | 100 | 3 |
| RandomDeleteInsertedItems | Segmented Hyper.Array | 0.067 | 673.00 | 100 | 3 |
| RandomDelete | Segmented Hyper.Array | 0.069 | 685.00 | 100 | 3 |
| ToArrayCopy | Segmented Hyper.Array | 0.630 | 63.03 | 10,000 | 3 |
| BrowseProjection | Segmented Hyper.Array | 0.608 | 60.79 | 10,000 | 3 |
| PredicateCount | Segmented Hyper.Array | 0.625 | 62.51 | 10,000 | 3 |
| RangeCopyAndTraversal | Segmented Hyper.Array | 0.394 | 78.72 | 5,000 | 3 |
| QueryablePipeline | Segmented Hyper.Array | 0.630 | 126.04 | 5,000 | 3 |
| PointerViewTraversal | Segmented Hyper.Array | 0.337 | 67.32 | 5,000 | 3 |
| BinarySearch | Segmented Hyper.Array | 0.791 | 791.20 | 1,000 | 3 |
| BinaryInsert | Segmented Hyper.Array | 0.117 | 1,165.00 | 100 | 3 |
| BinaryDelete | Segmented Hyper.Array | 0.164 | 1,640.00 | 100 | 3 |
| BinaryUpdate | Segmented Hyper.Array | 0.272 | 2,718.00 | 100 | 3 |
| AppendBuild | ArrayHuge (segmented preset) | 0.769 | 76.94 | 10,000 | 3 |
| RandomIndexRead | ArrayHuge (segmented preset) | 4.673 | 93.46 | 50,000 | 3 |
| SequentialEnumeration | ArrayHuge (segmented preset) | 0.645 | 64.47 | 10,000 | 3 |
| InPlaceUpdate | ArrayHuge (segmented preset) | 0.081 | 81.40 | 1,000 | 3 |
| RandomInsert | ArrayHuge (segmented preset) | 0.029 | 289.00 | 100 | 3 |
| RandomDeleteInsertedItems | ArrayHuge (segmented preset) | 0.073 | 728.00 | 100 | 3 |
| RandomDelete | ArrayHuge (segmented preset) | 0.072 | 718.00 | 100 | 3 |
| ToArrayCopy | ArrayHuge (segmented preset) | 0.603 | 60.31 | 10,000 | 3 |
| BrowseProjection | ArrayHuge (segmented preset) | 0.635 | 63.51 | 10,000 | 3 |
| PredicateCount | ArrayHuge (segmented preset) | 0.712 | 71.16 | 10,000 | 3 |
| RangeCopyAndTraversal | ArrayHuge (segmented preset) | 0.976 | 195.22 | 5,000 | 3 |
| QueryablePipeline | ArrayHuge (segmented preset) | 0.768 | 153.52 | 5,000 | 3 |
| PointerViewTraversal | ArrayHuge (segmented preset) | 0.356 | 71.24 | 5,000 | 3 |
| BinarySearch | ArrayHuge (segmented preset) | 1.039 | 1,039.30 | 1,000 | 3 |
| BinaryInsert | ArrayHuge (segmented preset) | 0.141 | 1,405.00 | 100 | 3 |
| BinaryDelete | ArrayHuge (segmented preset) | 0.202 | 2,023.00 | 100 | 3 |
| BinaryUpdate | ArrayHuge (segmented preset) | 0.328 | 3,276.00 | 100 | 3 |
| AppendBuild | Tree-based array (AVL) | 5.777 | 577.67 | 10,000 | 3 |
| RandomIndexRead | Tree-based array (AVL) | 0.151 | 3.03 | 50,000 | 3 |
| SequentialEnumeration | Tree-based array (AVL) | 0.073 | 7.30 | 10,000 | 3 |
| InPlaceUpdate | Tree-based array (AVL) | 0.217 | 217.00 | 1,000 | 3 |
| RandomInsert | Tree-based array (AVL) | 0.069 | 689.00 | 100 | 3 |
| RandomDeleteInsertedItems | Tree-based array (AVL) | 0.060 | 604.00 | 100 | 3 |
| RandomDelete | Tree-based array (AVL) | 0.076 | 765.00 | 100 | 3 |
| ToArrayCopy | Tree-based array (AVL) | 0.073 | 7.29 | 10,000 | 3 |
| BrowseProjection | Tree-based array (AVL) | 0.108 | 10.82 | 10,000 | 3 |
| PredicateCount | Tree-based array (AVL) | 0.141 | 14.12 | 10,000 | 3 |
| RangeCopyAndTraversal | Tree-based array (AVL) | 2.708 | 541.52 | 5,000 | 3 |
| QueryablePipeline | Tree-based array (AVL) | 0.196 | 39.12 | 5,000 | 3 |
| PointerViewTraversal | Tree-based array (AVL) | 0.074 | 14.82 | 5,000 | 3 |
| BinarySearch | Tree-based array (AVL) | 0.381 | 381.40 | 1,000 | 3 |
| BinaryInsert | Tree-based array (AVL) | 0.073 | 726.00 | 100 | 3 |
| BinaryDelete | Tree-based array (AVL) | 0.080 | 796.00 | 100 | 3 |
| BinaryUpdate | Tree-based array (AVL) | 0.155 | 1,547.00 | 100 | 3 |
| AppendBuild | B+ tree-based array | 5.419 | 541.93 | 10,000 | 3 |
| RandomIndexRead | B+ tree-based array | 8.402 | 168.04 | 50,000 | 3 |
| SequentialEnumeration | B+ tree-based array | 0.052 | 5.17 | 10,000 | 3 |
| InPlaceUpdate | B+ tree-based array | 0.391 | 391.10 | 1,000 | 3 |
| RandomInsert | B+ tree-based array | 0.045 | 451.00 | 100 | 3 |
| RandomDeleteInsertedItems | B+ tree-based array | 0.040 | 400.00 | 100 | 3 |
| RandomDelete | B+ tree-based array | 0.046 | 462.00 | 100 | 3 |
| ToArrayCopy | B+ tree-based array | 1.740 | 173.95 | 10,000 | 3 |
| BrowseProjection | B+ tree-based array | 1.754 | 175.39 | 10,000 | 3 |
| PredicateCount | B+ tree-based array | 0.141 | 14.10 | 10,000 | 3 |
| RangeCopyAndTraversal | B+ tree-based array | 3.099 | 619.70 | 5,000 | 3 |
| QueryablePipeline | B+ tree-based array | 0.130 | 25.90 | 5,000 | 3 |
| PointerViewTraversal | B+ tree-based array | 0.918 | 183.56 | 5,000 | 3 |
| BinarySearch | B+ tree-based array | 0.573 | 572.60 | 1,000 | 3 |
| BinaryInsert | B+ tree-based array | 0.097 | 974.00 | 100 | 3 |
| BinaryDelete | B+ tree-based array | 0.097 | 973.00 | 100 | 3 |
| BinaryUpdate | B+ tree-based array | 0.221 | 2,206.00 | 100 | 3 |
| AppendBuild | Delegate-backed DynamicArray | 0.142 | 14.23 | 10,000 | 3 |
| RandomIndexRead | Delegate-backed DynamicArray | 0.147 | 2.95 | 50,000 | 3 |
| SequentialEnumeration | Delegate-backed DynamicArray | 0.086 | 8.59 | 10,000 | 3 |
| InPlaceUpdate | Delegate-backed DynamicArray | 0.016 | 16.20 | 1,000 | 3 |
| RandomInsert | Delegate-backed DynamicArray | 0.031 | 314.00 | 100 | 3 |
| RandomDeleteInsertedItems | Delegate-backed DynamicArray | 0.018 | 175.00 | 100 | 3 |
| RandomDelete | Delegate-backed DynamicArray | 0.014 | 144.00 | 100 | 3 |
| ToArrayCopy | Delegate-backed DynamicArray | 0.037 | 3.67 | 10,000 | 3 |
| BrowseProjection | Delegate-backed DynamicArray | 0.070 | 7.05 | 10,000 | 3 |
| PredicateCount | Delegate-backed DynamicArray | 0.319 | 31.93 | 10,000 | 3 |
| RangeCopyAndTraversal | Delegate-backed DynamicArray | 0.143 | 28.66 | 5,000 | 3 |
| QueryablePipeline | Delegate-backed DynamicArray | 0.279 | 55.78 | 5,000 | 3 |
| PointerViewTraversal | Delegate-backed DynamicArray | 0.102 | 20.38 | 5,000 | 3 |
| BinarySearch | Delegate-backed DynamicArray | 0.140 | 140.10 | 1,000 | 3 |
| BinaryInsert | Delegate-backed DynamicArray | 0.045 | 452.00 | 100 | 3 |
| BinaryDelete | Delegate-backed DynamicArray | 0.034 | 342.00 | 100 | 3 |
| BinaryUpdate | Delegate-backed DynamicArray | 0.070 | 699.00 | 100 | 3 |

### 100,000 items

| Workload | Implementation | Median (ms) | ns / operation | Operations / sample | Samples |
|---|---|---:|---:|---:|---:|
| AppendBuild | Dynamic-size array | 0.423 | 4.23 | 100,000 | 3 |
| RandomIndexRead | Dynamic-size array | 0.349 | 1.75 | 200,000 | 3 |
| SequentialEnumeration | Dynamic-size array | 0.158 | 1.58 | 100,000 | 3 |
| InPlaceUpdate | Dynamic-size array | 0.038 | 3.83 | 10,000 | 3 |
| RandomInsert | Dynamic-size array | 1.480 | 2,959.40 | 500 | 3 |
| RandomDeleteInsertedItems | Dynamic-size array | 0.957 | 1,913.20 | 500 | 3 |
| RandomDelete | Dynamic-size array | 0.949 | 1,898.80 | 500 | 3 |
| ToArrayCopy | Dynamic-size array | 0.071 | 0.71 | 100,000 | 3 |
| BrowseProjection | Dynamic-size array | 0.759 | 7.59 | 100,000 | 3 |
| PredicateCount | Dynamic-size array | 1.206 | 12.06 | 100,000 | 3 |
| RangeCopyAndTraversal | Dynamic-size array | 0.111 | 2.22 | 50,000 | 3 |
| QueryablePipeline | Dynamic-size array | 1.139 | 22.79 | 50,000 | 3 |
| PointerViewTraversal | Dynamic-size array | 0.668 | 13.35 | 50,000 | 3 |
| BinarySearch | Dynamic-size array | 2.044 | 204.40 | 10,000 | 3 |
| BinaryInsert | Dynamic-size array | 2.076 | 4,152.80 | 500 | 3 |
| BinaryDelete | Dynamic-size array | 1.343 | 2,685.00 | 500 | 3 |
| BinaryUpdate | Dynamic-size array | 2.829 | 5,657.80 | 500 | 3 |
| AppendBuild | Fixed-capacity array | 0.418 | 4.18 | 100,000 | 3 |
| RandomIndexRead | Fixed-capacity array | 0.355 | 1.77 | 200,000 | 3 |
| SequentialEnumeration | Fixed-capacity array | 0.170 | 1.70 | 100,000 | 3 |
| InPlaceUpdate | Fixed-capacity array | 0.040 | 3.97 | 10,000 | 3 |
| RandomInsert | Fixed-capacity array | 1.292 | 2,584.40 | 500 | 3 |
| RandomDeleteInsertedItems | Fixed-capacity array | 0.911 | 1,822.00 | 500 | 3 |
| RandomDelete | Fixed-capacity array | 0.898 | 1,796.20 | 500 | 3 |
| ToArrayCopy | Fixed-capacity array | 0.060 | 0.60 | 100,000 | 3 |
| BrowseProjection | Fixed-capacity array | 0.659 | 6.59 | 100,000 | 3 |
| PredicateCount | Fixed-capacity array | 1.033 | 10.33 | 100,000 | 3 |
| RangeCopyAndTraversal | Fixed-capacity array | 0.111 | 2.21 | 50,000 | 3 |
| QueryablePipeline | Fixed-capacity array | 1.105 | 22.09 | 50,000 | 3 |
| PointerViewTraversal | Fixed-capacity array | 0.682 | 13.64 | 50,000 | 3 |
| BinarySearch | Fixed-capacity array | 1.988 | 198.81 | 10,000 | 3 |
| BinaryInsert | Fixed-capacity array | 1.644 | 3,288.00 | 500 | 3 |
| BinaryDelete | Fixed-capacity array | 1.093 | 2,185.20 | 500 | 3 |
| BinaryUpdate | Fixed-capacity array | 2.686 | 5,372.00 | 500 | 3 |
| AppendBuild | Multiplier-size array (internal, reflection-created) | 0.439 | 4.39 | 100,000 | 3 |
| RandomIndexRead | Multiplier-size array (internal, reflection-created) | 0.252 | 1.26 | 200,000 | 3 |
| SequentialEnumeration | Multiplier-size array (internal, reflection-created) | 0.217 | 2.17 | 100,000 | 3 |
| InPlaceUpdate | Multiplier-size array (internal, reflection-created) | 0.033 | 3.32 | 10,000 | 3 |
| RandomInsert | Multiplier-size array (internal, reflection-created) | 1.434 | 2,867.60 | 500 | 3 |
| RandomDeleteInsertedItems | Multiplier-size array (internal, reflection-created) | 0.967 | 1,934.00 | 500 | 3 |
| RandomDelete | Multiplier-size array (internal, reflection-created) | 0.950 | 1,900.20 | 500 | 3 |
| ToArrayCopy | Multiplier-size array (internal, reflection-created) | 0.024 | 0.24 | 100,000 | 3 |
| BrowseProjection | Multiplier-size array (internal, reflection-created) | 0.578 | 5.78 | 100,000 | 3 |
| PredicateCount | Multiplier-size array (internal, reflection-created) | 0.797 | 7.97 | 100,000 | 3 |
| RangeCopyAndTraversal | Multiplier-size array (internal, reflection-created) | 0.109 | 2.18 | 50,000 | 3 |
| QueryablePipeline | Multiplier-size array (internal, reflection-created) | 0.649 | 12.99 | 50,000 | 3 |
| PointerViewTraversal | Multiplier-size array (internal, reflection-created) | 0.476 | 9.53 | 50,000 | 3 |
| BinarySearch | Multiplier-size array (internal, reflection-created) | 1.692 | 169.16 | 10,000 | 3 |
| BinaryInsert | Multiplier-size array (internal, reflection-created) | 1.444 | 2,888.40 | 500 | 3 |
| BinaryDelete | Multiplier-size array (internal, reflection-created) | 1.045 | 2,090.20 | 500 | 3 |
| BinaryUpdate | Multiplier-size array (internal, reflection-created) | 2.470 | 4,939.60 | 500 | 3 |
| AppendBuild | Segmented Hyper.Array | 7.082 | 70.82 | 100,000 | 3 |
| RandomIndexRead | Segmented Hyper.Array | 18.611 | 93.06 | 200,000 | 3 |
| SequentialEnumeration | Segmented Hyper.Array | 6.762 | 67.62 | 100,000 | 3 |
| InPlaceUpdate | Segmented Hyper.Array | 0.966 | 96.59 | 10,000 | 3 |
| RandomInsert | Segmented Hyper.Array | 0.407 | 814.40 | 500 | 3 |
| RandomDeleteInsertedItems | Segmented Hyper.Array | 1.971 | 3,941.80 | 500 | 3 |
| RandomDelete | Segmented Hyper.Array | 2.007 | 4,013.80 | 500 | 3 |
| ToArrayCopy | Segmented Hyper.Array | 6.752 | 67.52 | 100,000 | 3 |
| BrowseProjection | Segmented Hyper.Array | 7.048 | 70.48 | 100,000 | 3 |
| PredicateCount | Segmented Hyper.Array | 7.215 | 72.15 | 100,000 | 3 |
| RangeCopyAndTraversal | Segmented Hyper.Array | 4.287 | 85.75 | 50,000 | 3 |
| QueryablePipeline | Segmented Hyper.Array | 6.934 | 138.68 | 50,000 | 3 |
| PointerViewTraversal | Segmented Hyper.Array | 3.582 | 71.64 | 50,000 | 3 |
| BinarySearch | Segmented Hyper.Array | 14.524 | 1,452.44 | 10,000 | 3 |
| BinaryInsert | Segmented Hyper.Array | 1.260 | 2,520.20 | 500 | 3 |
| BinaryDelete | Segmented Hyper.Array | 2.931 | 5,862.20 | 500 | 3 |
| BinaryUpdate | Segmented Hyper.Array | 4.155 | 8,310.00 | 500 | 3 |
| AppendBuild | ArrayHuge (segmented preset) | 9.329 | 93.29 | 100,000 | 3 |
| RandomIndexRead | ArrayHuge (segmented preset) | 21.637 | 108.18 | 200,000 | 3 |
| SequentialEnumeration | ArrayHuge (segmented preset) | 7.790 | 77.90 | 100,000 | 3 |
| InPlaceUpdate | ArrayHuge (segmented preset) | 1.086 | 108.60 | 10,000 | 3 |
| RandomInsert | ArrayHuge (segmented preset) | 0.243 | 485.20 | 500 | 3 |
| RandomDeleteInsertedItems | ArrayHuge (segmented preset) | 0.761 | 1,521.60 | 500 | 3 |
| RandomDelete | ArrayHuge (segmented preset) | 0.794 | 1,588.00 | 500 | 3 |
| ToArrayCopy | ArrayHuge (segmented preset) | 8.913 | 89.13 | 100,000 | 3 |
| BrowseProjection | ArrayHuge (segmented preset) | 8.567 | 85.67 | 100,000 | 3 |
| PredicateCount | ArrayHuge (segmented preset) | 9.096 | 90.96 | 100,000 | 3 |
| RangeCopyAndTraversal | ArrayHuge (segmented preset) | 5.557 | 111.15 | 50,000 | 3 |
| QueryablePipeline | ArrayHuge (segmented preset) | 9.104 | 182.07 | 50,000 | 3 |
| PointerViewTraversal | ArrayHuge (segmented preset) | 4.499 | 89.99 | 50,000 | 3 |
| BinarySearch | ArrayHuge (segmented preset) | 17.953 | 1,795.30 | 10,000 | 3 |
| BinaryInsert | ArrayHuge (segmented preset) | 1.276 | 2,551.40 | 500 | 3 |
| BinaryDelete | ArrayHuge (segmented preset) | 1.867 | 3,734.00 | 500 | 3 |
| BinaryUpdate | ArrayHuge (segmented preset) | 3.130 | 6,259.60 | 500 | 3 |
| AppendBuild | Tree-based array (AVL) | 67.719 | 677.18 | 100,000 | 3 |
| RandomIndexRead | Tree-based array (AVL) | 1.242 | 6.21 | 200,000 | 3 |
| SequentialEnumeration | Tree-based array (AVL) | 0.352 | 3.52 | 100,000 | 3 |
| InPlaceUpdate | Tree-based array (AVL) | 2.853 | 285.28 | 10,000 | 3 |
| RandomInsert | Tree-based array (AVL) | 0.440 | 880.20 | 500 | 3 |
| RandomDeleteInsertedItems | Tree-based array (AVL) | 0.430 | 860.40 | 500 | 3 |
| RandomDelete | Tree-based array (AVL) | 0.674 | 1,347.20 | 500 | 3 |
| ToArrayCopy | Tree-based array (AVL) | 0.767 | 7.67 | 100,000 | 3 |
| BrowseProjection | Tree-based array (AVL) | 1.030 | 10.30 | 100,000 | 3 |
| PredicateCount | Tree-based array (AVL) | 1.234 | 12.34 | 100,000 | 3 |
| RangeCopyAndTraversal | Tree-based array (AVL) | 30.421 | 608.42 | 50,000 | 3 |
| QueryablePipeline | Tree-based array (AVL) | 1.266 | 25.32 | 50,000 | 3 |
| PointerViewTraversal | Tree-based array (AVL) | 0.798 | 15.96 | 50,000 | 3 |
| BinarySearch | Tree-based array (AVL) | 5.925 | 592.47 | 10,000 | 3 |
| BinaryInsert | Tree-based array (AVL) | 0.285 | 569.40 | 500 | 3 |
| BinaryDelete | Tree-based array (AVL) | 0.435 | 871.00 | 500 | 3 |
| BinaryUpdate | Tree-based array (AVL) | 0.721 | 1,442.00 | 500 | 3 |
| AppendBuild | B+ tree-based array | 70.141 | 701.41 | 100,000 | 3 |
| RandomIndexRead | B+ tree-based array | 45.953 | 229.76 | 200,000 | 3 |
| SequentialEnumeration | B+ tree-based array | 0.216 | 2.16 | 100,000 | 3 |
| InPlaceUpdate | B+ tree-based array | 3.462 | 346.15 | 10,000 | 3 |
| RandomInsert | B+ tree-based array | 0.201 | 402.00 | 500 | 3 |
| RandomDeleteInsertedItems | B+ tree-based array | 0.204 | 407.80 | 500 | 3 |
| RandomDelete | B+ tree-based array | 0.208 | 415.40 | 500 | 3 |
| ToArrayCopy | B+ tree-based array | 2.644 | 26.44 | 100,000 | 3 |
| BrowseProjection | B+ tree-based array | 2.816 | 28.16 | 100,000 | 3 |
| PredicateCount | B+ tree-based array | 1.480 | 14.80 | 100,000 | 3 |
| RangeCopyAndTraversal | B+ tree-based array | 18.683 | 373.67 | 50,000 | 3 |
| QueryablePipeline | B+ tree-based array | 1.029 | 20.58 | 50,000 | 3 |
| PointerViewTraversal | B+ tree-based array | 1.602 | 32.05 | 50,000 | 3 |
| BinarySearch | B+ tree-based array | 6.178 | 617.75 | 10,000 | 3 |
| BinaryInsert | B+ tree-based array | 0.545 | 1,090.60 | 500 | 3 |
| BinaryDelete | B+ tree-based array | 0.554 | 1,107.60 | 500 | 3 |
| BinaryUpdate | B+ tree-based array | 1.184 | 2,367.40 | 500 | 3 |
| AppendBuild | Delegate-backed DynamicArray | 0.935 | 9.35 | 100,000 | 3 |
| RandomIndexRead | Delegate-backed DynamicArray | 0.581 | 2.90 | 200,000 | 3 |
| SequentialEnumeration | Delegate-backed DynamicArray | 0.415 | 4.15 | 100,000 | 3 |
| InPlaceUpdate | Delegate-backed DynamicArray | 0.051 | 5.07 | 10,000 | 3 |
| RandomInsert | Delegate-backed DynamicArray | 1.313 | 2,626.20 | 500 | 3 |
| RandomDeleteInsertedItems | Delegate-backed DynamicArray | 0.940 | 1,879.20 | 500 | 3 |
| RandomDelete | Delegate-backed DynamicArray | 0.934 | 1,868.80 | 500 | 3 |
| ToArrayCopy | Delegate-backed DynamicArray | 0.391 | 3.91 | 100,000 | 3 |
| BrowseProjection | Delegate-backed DynamicArray | 0.644 | 6.44 | 100,000 | 3 |
| PredicateCount | Delegate-backed DynamicArray | 2.958 | 29.58 | 100,000 | 3 |
| RangeCopyAndTraversal | Delegate-backed DynamicArray | 1.708 | 34.16 | 50,000 | 3 |
| QueryablePipeline | Delegate-backed DynamicArray | 2.356 | 47.11 | 50,000 | 3 |
| PointerViewTraversal | Delegate-backed DynamicArray | 0.532 | 10.64 | 50,000 | 3 |
| BinarySearch | Delegate-backed DynamicArray | 1.822 | 182.19 | 10,000 | 3 |
| BinaryInsert | Delegate-backed DynamicArray | 1.409 | 2,818.40 | 500 | 3 |
| BinaryDelete | Delegate-backed DynamicArray | 1.038 | 2,075.00 | 500 | 3 |
| BinaryUpdate | Delegate-backed DynamicArray | 2.443 | 4,885.40 | 500 | 3 |

### 1,000,000 items

| Workload | Implementation | Median (ms) | ns / operation | Operations / sample | Samples |
|---|---|---:|---:|---:|---:|
| AppendBuild | Dynamic-size array | 2.908 | 2.91 | 1,000,000 | 3 |
| RandomIndexRead | Dynamic-size array | 2.446 | 2.45 | 1,000,000 | 3 |
| SequentialEnumeration | Dynamic-size array | 1.280 | 1.28 | 1,000,000 | 3 |
| InPlaceUpdate | Dynamic-size array | 0.186 | 1.86 | 100,000 | 3 |
| RandomInsert | Dynamic-size array | 13.696 | 27,391.40 | 500 | 3 |
| RandomDeleteInsertedItems | Dynamic-size array | 35.633 | 71,266.00 | 500 | 3 |
| RandomDelete | Dynamic-size array | 34.942 | 69,884.80 | 500 | 3 |
| ToArrayCopy | Dynamic-size array | 0.471 | 0.47 | 1,000,000 | 3 |
| BrowseProjection | Dynamic-size array | 7.232 | 7.23 | 1,000,000 | 3 |
| PredicateCount | Dynamic-size array | 10.501 | 10.50 | 1,000,000 | 3 |
| RangeCopyAndTraversal | Dynamic-size array | 1.189 | 2.38 | 500,000 | 3 |
| QueryablePipeline | Dynamic-size array | 10.560 | 21.12 | 500,000 | 3 |
| PointerViewTraversal | Dynamic-size array | 5.033 | 10.07 | 500,000 | 3 |
| BinarySearch | Dynamic-size array | 21.426 | 214.26 | 100,000 | 3 |
| BinaryInsert | Dynamic-size array | 13.716 | 27,431.60 | 500 | 3 |
| BinaryDelete | Dynamic-size array | 31.918 | 63,836.00 | 500 | 3 |
| BinaryUpdate | Dynamic-size array | 56.270 | 112,540.00 | 500 | 3 |
| AppendBuild | Fixed-capacity array | 3.485 | 3.48 | 1,000,000 | 3 |
| RandomIndexRead | Fixed-capacity array | 2.458 | 2.46 | 1,000,000 | 3 |
| SequentialEnumeration | Fixed-capacity array | 1.665 | 1.67 | 1,000,000 | 3 |
| InPlaceUpdate | Fixed-capacity array | 0.219 | 2.19 | 100,000 | 3 |
| RandomInsert | Fixed-capacity array | 14.171 | 28,341.00 | 500 | 3 |
| RandomDeleteInsertedItems | Fixed-capacity array | 34.549 | 69,097.60 | 500 | 3 |
| RandomDelete | Fixed-capacity array | 35.393 | 70,785.60 | 500 | 3 |
| ToArrayCopy | Fixed-capacity array | 0.482 | 0.48 | 1,000,000 | 3 |
| BrowseProjection | Fixed-capacity array | 5.595 | 5.60 | 1,000,000 | 3 |
| PredicateCount | Fixed-capacity array | 9.232 | 9.23 | 1,000,000 | 3 |
| RangeCopyAndTraversal | Fixed-capacity array | 0.980 | 1.96 | 500,000 | 3 |
| QueryablePipeline | Fixed-capacity array | 7.653 | 15.31 | 500,000 | 3 |
| PointerViewTraversal | Fixed-capacity array | 4.467 | 8.93 | 500,000 | 3 |
| BinarySearch | Fixed-capacity array | 20.910 | 209.10 | 100,000 | 3 |
| BinaryInsert | Fixed-capacity array | 13.082 | 26,163.40 | 500 | 3 |
| BinaryDelete | Fixed-capacity array | 32.791 | 65,582.00 | 500 | 3 |
| BinaryUpdate | Fixed-capacity array | 56.138 | 112,276.80 | 500 | 3 |
| AppendBuild | Multiplier-size array (internal, reflection-created) | 3.345 | 3.34 | 1,000,000 | 3 |
| RandomIndexRead | Multiplier-size array (internal, reflection-created) | 1.765 | 1.77 | 1,000,000 | 3 |
| SequentialEnumeration | Multiplier-size array (internal, reflection-created) | 1.362 | 1.36 | 1,000,000 | 3 |
| InPlaceUpdate | Multiplier-size array (internal, reflection-created) | 0.195 | 1.95 | 100,000 | 3 |
| RandomInsert | Multiplier-size array (internal, reflection-created) | 12.889 | 25,778.20 | 500 | 3 |
| RandomDeleteInsertedItems | Multiplier-size array (internal, reflection-created) | 32.712 | 65,423.40 | 500 | 3 |
| RandomDelete | Multiplier-size array (internal, reflection-created) | 34.090 | 68,179.40 | 500 | 3 |
| ToArrayCopy | Multiplier-size array (internal, reflection-created) | 0.517 | 0.52 | 1,000,000 | 3 |
| BrowseProjection | Multiplier-size array (internal, reflection-created) | 4.818 | 4.82 | 1,000,000 | 3 |
| PredicateCount | Multiplier-size array (internal, reflection-created) | 9.264 | 9.26 | 1,000,000 | 3 |
| RangeCopyAndTraversal | Multiplier-size array (internal, reflection-created) | 0.860 | 1.72 | 500,000 | 3 |
| QueryablePipeline | Multiplier-size array (internal, reflection-created) | 7.507 | 15.01 | 500,000 | 3 |
| PointerViewTraversal | Multiplier-size array (internal, reflection-created) | 5.091 | 10.18 | 500,000 | 3 |
| BinarySearch | Multiplier-size array (internal, reflection-created) | 22.668 | 226.68 | 100,000 | 3 |
| BinaryInsert | Multiplier-size array (internal, reflection-created) | 13.006 | 26,012.40 | 500 | 3 |
| BinaryDelete | Multiplier-size array (internal, reflection-created) | 31.316 | 62,632.40 | 500 | 3 |
| BinaryUpdate | Multiplier-size array (internal, reflection-created) | 54.859 | 109,719.00 | 500 | 3 |
| AppendBuild | Segmented Hyper.Array | 87.776 | 87.78 | 1,000,000 | 3 |
| RandomIndexRead | Segmented Hyper.Array | 161.187 | 161.19 | 1,000,000 | 3 |
| SequentialEnumeration | Segmented Hyper.Array | 61.026 | 61.03 | 1,000,000 | 3 |
| InPlaceUpdate | Segmented Hyper.Array | 12.824 | 128.24 | 100,000 | 3 |
| RandomInsert | Segmented Hyper.Array | 2.292 | 4,584.00 | 500 | 3 |
| RandomDeleteInsertedItems | Segmented Hyper.Array | 8.336 | 16,672.60 | 500 | 3 |
| RandomDelete | Segmented Hyper.Array | 10.021 | 20,042.80 | 500 | 3 |
| ToArrayCopy | Segmented Hyper.Array | 61.315 | 61.32 | 1,000,000 | 3 |
| BrowseProjection | Segmented Hyper.Array | 63.439 | 63.44 | 1,000,000 | 3 |
| PredicateCount | Segmented Hyper.Array | 67.459 | 67.46 | 1,000,000 | 3 |
| RangeCopyAndTraversal | Segmented Hyper.Array | 41.607 | 83.21 | 500,000 | 3 |
| QueryablePipeline | Segmented Hyper.Array | 69.229 | 138.46 | 500,000 | 3 |
| PointerViewTraversal | Segmented Hyper.Array | 35.716 | 71.43 | 500,000 | 3 |
| BinarySearch | Segmented Hyper.Array | 199.859 | 1,998.60 | 100,000 | 3 |
| BinaryInsert | Segmented Hyper.Array | 3.218 | 6,435.20 | 500 | 3 |
| BinaryDelete | Segmented Hyper.Array | 1.946 | 3,892.40 | 500 | 3 |
| BinaryUpdate | Segmented Hyper.Array | 4.938 | 9,876.20 | 500 | 3 |
| AppendBuild | ArrayHuge (segmented preset) | 88.679 | 88.68 | 1,000,000 | 3 |
| RandomIndexRead | ArrayHuge (segmented preset) | 150.753 | 150.75 | 1,000,000 | 3 |
| SequentialEnumeration | ArrayHuge (segmented preset) | 77.392 | 77.39 | 1,000,000 | 3 |
| InPlaceUpdate | ArrayHuge (segmented preset) | 15.166 | 151.66 | 100,000 | 3 |
| RandomInsert | ArrayHuge (segmented preset) | 0.462 | 923.00 | 500 | 3 |
| RandomDeleteInsertedItems | ArrayHuge (segmented preset) | 0.825 | 1,649.00 | 500 | 3 |
| RandomDelete | ArrayHuge (segmented preset) | 1.642 | 3,284.60 | 500 | 3 |
| ToArrayCopy | ArrayHuge (segmented preset) | 81.669 | 81.67 | 1,000,000 | 3 |
| BrowseProjection | ArrayHuge (segmented preset) | 78.943 | 78.94 | 1,000,000 | 3 |
| PredicateCount | ArrayHuge (segmented preset) | 80.986 | 80.99 | 1,000,000 | 3 |
| RangeCopyAndTraversal | ArrayHuge (segmented preset) | 47.468 | 94.94 | 500,000 | 3 |
| QueryablePipeline | ArrayHuge (segmented preset) | 81.308 | 162.62 | 500,000 | 3 |
| PointerViewTraversal | ArrayHuge (segmented preset) | 41.500 | 83.00 | 500,000 | 3 |
| BinarySearch | ArrayHuge (segmented preset) | 250.023 | 2,500.23 | 100,000 | 3 |
| BinaryInsert | ArrayHuge (segmented preset) | 1.695 | 3,389.20 | 500 | 3 |
| BinaryDelete | ArrayHuge (segmented preset) | 1.536 | 3,072.40 | 500 | 3 |
| BinaryUpdate | ArrayHuge (segmented preset) | 4.163 | 8,326.40 | 500 | 3 |
| AppendBuild | Tree-based array (AVL) | 310.836 | 310.84 | 1,000,000 | 3 |
| RandomIndexRead | Tree-based array (AVL) | 24.927 | 24.93 | 1,000,000 | 3 |
| SequentialEnumeration | Tree-based array (AVL) | 5.741 | 5.74 | 1,000,000 | 3 |
| InPlaceUpdate | Tree-based array (AVL) | 71.036 | 710.36 | 100,000 | 3 |
| RandomInsert | Tree-based array (AVL) | 0.634 | 1,269.00 | 500 | 3 |
| RandomDeleteInsertedItems | Tree-based array (AVL) | 0.608 | 1,215.40 | 500 | 3 |
| RandomDelete | Tree-based array (AVL) | 1.036 | 2,072.40 | 500 | 3 |
| ToArrayCopy | Tree-based array (AVL) | 4.059 | 4.06 | 1,000,000 | 3 |
| BrowseProjection | Tree-based array (AVL) | 5.369 | 5.37 | 1,000,000 | 3 |
| PredicateCount | Tree-based array (AVL) | 15.526 | 15.53 | 1,000,000 | 3 |
| RangeCopyAndTraversal | Tree-based array (AVL) | 111.804 | 223.61 | 500,000 | 3 |
| QueryablePipeline | Tree-based array (AVL) | 9.542 | 19.08 | 500,000 | 3 |
| PointerViewTraversal | Tree-based array (AVL) | 4.757 | 9.51 | 500,000 | 3 |
| BinarySearch | Tree-based array (AVL) | 91.956 | 919.56 | 100,000 | 3 |
| BinaryInsert | Tree-based array (AVL) | 0.374 | 748.20 | 500 | 3 |
| BinaryDelete | Tree-based array (AVL) | 0.322 | 644.80 | 500 | 3 |
| BinaryUpdate | Tree-based array (AVL) | 0.698 | 1,396.00 | 500 | 3 |
| AppendBuild | B+ tree-based array | 173.889 | 173.89 | 1,000,000 | 3 |
| RandomIndexRead | B+ tree-based array | 159.133 | 159.13 | 1,000,000 | 3 |
| SequentialEnumeration | B+ tree-based array | 1.764 | 1.76 | 1,000,000 | 3 |
| InPlaceUpdate | B+ tree-based array | 23.801 | 238.01 | 100,000 | 3 |
| RandomInsert | B+ tree-based array | 0.381 | 761.00 | 500 | 3 |
| RandomDeleteInsertedItems | B+ tree-based array | 0.119 | 237.20 | 500 | 3 |
| RandomDelete | B+ tree-based array | 0.343 | 685.20 | 500 | 3 |
| ToArrayCopy | B+ tree-based array | 29.909 | 29.91 | 1,000,000 | 3 |
| BrowseProjection | B+ tree-based array | 30.563 | 30.56 | 1,000,000 | 3 |
| PredicateCount | B+ tree-based array | 12.318 | 12.32 | 1,000,000 | 3 |
| RangeCopyAndTraversal | B+ tree-based array | 75.128 | 150.26 | 500,000 | 3 |
| QueryablePipeline | B+ tree-based array | 6.367 | 12.73 | 500,000 | 3 |
| PointerViewTraversal | B+ tree-based array | 21.032 | 42.06 | 500,000 | 3 |
| BinarySearch | B+ tree-based array | 46.759 | 467.59 | 100,000 | 3 |
| BinaryInsert | B+ tree-based array | 0.140 | 280.00 | 500 | 3 |
| BinaryDelete | B+ tree-based array | 0.170 | 339.80 | 500 | 3 |
| BinaryUpdate | B+ tree-based array | 0.341 | 682.60 | 500 | 3 |
| AppendBuild | Delegate-backed DynamicArray | 9.467 | 9.47 | 1,000,000 | 3 |
| RandomIndexRead | Delegate-backed DynamicArray | 3.362 | 3.36 | 1,000,000 | 3 |
| SequentialEnumeration | Delegate-backed DynamicArray | 3.396 | 3.40 | 1,000,000 | 3 |
| InPlaceUpdate | Delegate-backed DynamicArray | 0.335 | 3.35 | 100,000 | 3 |
| RandomInsert | Delegate-backed DynamicArray | 12.931 | 25,861.60 | 500 | 3 |
| RandomDeleteInsertedItems | Delegate-backed DynamicArray | 32.541 | 65,081.20 | 500 | 3 |
| RandomDelete | Delegate-backed DynamicArray | 36.161 | 72,322.60 | 500 | 3 |
| ToArrayCopy | Delegate-backed DynamicArray | 13.833 | 13.83 | 1,000,000 | 3 |
| BrowseProjection | Delegate-backed DynamicArray | 16.015 | 16.01 | 1,000,000 | 3 |
| PredicateCount | Delegate-backed DynamicArray | 40.979 | 40.98 | 1,000,000 | 3 |
| RangeCopyAndTraversal | Delegate-backed DynamicArray | 10.442 | 20.88 | 500,000 | 3 |
| QueryablePipeline | Delegate-backed DynamicArray | 30.749 | 61.50 | 500,000 | 3 |
| PointerViewTraversal | Delegate-backed DynamicArray | 10.228 | 20.46 | 500,000 | 3 |
| BinarySearch | Delegate-backed DynamicArray | 28.479 | 284.79 | 100,000 | 3 |
| BinaryInsert | Delegate-backed DynamicArray | 13.036 | 26,072.00 | 500 | 3 |
| BinaryDelete | Delegate-backed DynamicArray | 31.379 | 62,758.20 | 500 | 3 |
| BinaryUpdate | Delegate-backed DynamicArray | 55.583 | 111,165.80 | 500 | 3 |

## Coverage and exclusions

All measured collection implementations expose the shared Monsajem IArray<T> contract from Array/_Base:
- DynamicSize.Array<T>
- FixedSize.Array<T>
- MultiplierSize.Array<T> (created through reflection because the implementation type is internal; library visibility is not changed)
- Hyper.Array<T> and ArrayHuge<T>
- TreeBased.Array<T> (AVL tree)
- BTreeBased.Array<T> (B+ tree)
- Base.DynamicArray<T> (measured with a delegate-backed System.Array store)

Shared _Base workloads include index access, enumeration, in-place updates, positional insertion/deletion, ToArray, Browse, Count, FromTo, IPointerArray views, IQueryable pipelines, BinarySearch, BinaryInsert, BinaryDelete and BinaryUpdate.

The Array/Stream/Array_.cs source is currently commented out and does not provide a compiled implementation. The Array/Extentions folder provides helper methods over CLR arrays rather than another IArray<T> storage implementation; those helpers are not counted as a separate array implementation.

Abstract base classes such as Array/_Base and Array/Array/OneArrayBase are exercised through their concrete descendants, not as standalone data structures.

Raw JSON results are uploaded as a workflow artifact. The latest Markdown and CSV reports are committed to Benchmarks/Results/ArrayPerformance.
