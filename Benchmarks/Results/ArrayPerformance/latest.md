# Array performance benchmarks

- Benchmark combinations: **40**
- Passed: **40**
- Failed: **0**
- Branch: main
- Commit: 59b6a8b028ee21c68b2235c25baf80dec69fc823
- Run ID: 52922750079
- Event: workflow_dispatch
- CPU: AMD EPYC 9V74 80-Core Processor                
- RAM: 15.99 GB
- Logical processors: 4
- Run note: —

Each workload reports the median of three measured samples. Operation counts are per sample.
All implementations are built and exercised sequentially on the same runner. Compare results from the same run; runner hardware and load affect absolute timings.

## Results

### 100 items

| Workload | Implementation | Median (ms) | ns / operation | Operations / sample | Samples |
|---|---|---:|---:|---:|---:|
| AppendBuild | Dynamic-size array | 0.008 | 78.00 | 100 | 3 |
| RandomIndexRead | Dynamic-size array | 0.128 | 2.57 | 50,000 | 3 |
| SequentialEnumeration | Dynamic-size array | 0.003 | 33.00 | 100 | 3 |
| InPlaceUpdate | Dynamic-size array | 0.018 | 18.30 | 1,000 | 3 |
| RandomInsert | Dynamic-size array | 0.008 | 160.00 | 50 | 3 |
| RandomDeleteInsertedItems | Dynamic-size array | 0.005 | 96.00 | 50 | 3 |
| RandomDelete | Dynamic-size array | 0.004 | 86.00 | 50 | 3 |
| ToArrayCopy | Dynamic-size array | 0.000 | 1.00 | 100 | 3 |
| BrowseProjection | Dynamic-size array | 0.001 | 13.00 | 100 | 3 |
| PredicateCount | Dynamic-size array | 0.002 | 16.00 | 100 | 3 |
| RangeCopyAndTraversal | Dynamic-size array | 0.002 | 38.00 | 50 | 3 |
| QueryablePipeline | Dynamic-size array | 0.004 | 88.00 | 50 | 3 |
| PointerViewTraversal | Dynamic-size array | 0.001 | 20.00 | 50 | 3 |
| BinarySearch | Dynamic-size array | 0.054 | 53.60 | 1,000 | 3 |
| BinaryInsert | Dynamic-size array | 0.008 | 164.00 | 50 | 3 |
| BinaryDelete | Dynamic-size array | 0.007 | 136.00 | 50 | 3 |
| BinaryUpdate | Dynamic-size array | 0.014 | 272.00 | 50 | 3 |
| AppendBuild | Fixed-capacity array | 0.005 | 55.00 | 100 | 3 |
| RandomIndexRead | Fixed-capacity array | 0.095 | 1.91 | 50,000 | 3 |
| SequentialEnumeration | Fixed-capacity array | 0.003 | 27.00 | 100 | 3 |
| InPlaceUpdate | Fixed-capacity array | 0.014 | 13.80 | 1,000 | 3 |
| RandomInsert | Fixed-capacity array | 0.006 | 120.00 | 50 | 3 |
| RandomDeleteInsertedItems | Fixed-capacity array | 0.003 | 66.00 | 50 | 3 |
| RandomDelete | Fixed-capacity array | 0.003 | 56.00 | 50 | 3 |
| ToArrayCopy | Fixed-capacity array | 0.000 | 2.00 | 100 | 3 |
| BrowseProjection | Fixed-capacity array | 0.001 | 10.00 | 100 | 3 |
| PredicateCount | Fixed-capacity array | 0.001 | 11.00 | 100 | 3 |
| RangeCopyAndTraversal | Fixed-capacity array | 0.002 | 30.00 | 50 | 3 |
| QueryablePipeline | Fixed-capacity array | 0.005 | 92.00 | 50 | 3 |
| PointerViewTraversal | Fixed-capacity array | 0.001 | 22.00 | 50 | 3 |
| BinarySearch | Fixed-capacity array | 0.054 | 53.80 | 1,000 | 3 |
| BinaryInsert | Fixed-capacity array | 0.008 | 166.00 | 50 | 3 |
| BinaryDelete | Fixed-capacity array | 0.007 | 136.00 | 50 | 3 |
| BinaryUpdate | Fixed-capacity array | 0.014 | 272.00 | 50 | 3 |
| AppendBuild | Multiplier-size array (internal, reflection-created) | 0.009 | 86.00 | 100 | 3 |
| RandomIndexRead | Multiplier-size array (internal, reflection-created) | 0.096 | 1.91 | 50,000 | 3 |
| SequentialEnumeration | Multiplier-size array (internal, reflection-created) | 0.003 | 28.00 | 100 | 3 |
| InPlaceUpdate | Multiplier-size array (internal, reflection-created) | 0.016 | 15.70 | 1,000 | 3 |
| RandomInsert | Multiplier-size array (internal, reflection-created) | 0.006 | 124.00 | 50 | 3 |
| RandomDeleteInsertedItems | Multiplier-size array (internal, reflection-created) | 0.134 | 2,676.00 | 50 | 3 |
| RandomDelete | Multiplier-size array (internal, reflection-created) | 0.126 | 2,526.00 | 50 | 3 |
| ToArrayCopy | Multiplier-size array (internal, reflection-created) | 0.000 | 1.00 | 100 | 3 |
| BrowseProjection | Multiplier-size array (internal, reflection-created) | 0.001 | 9.00 | 100 | 3 |
| PredicateCount | Multiplier-size array (internal, reflection-created) | 0.001 | 12.00 | 100 | 3 |
| RangeCopyAndTraversal | Multiplier-size array (internal, reflection-created) | 0.003 | 68.00 | 50 | 3 |
| QueryablePipeline | Multiplier-size array (internal, reflection-created) | 0.006 | 112.00 | 50 | 3 |
| PointerViewTraversal | Multiplier-size array (internal, reflection-created) | 0.003 | 50.00 | 50 | 3 |
| BinarySearch | Multiplier-size array (internal, reflection-created) | 0.078 | 78.40 | 1,000 | 3 |
| BinaryInsert | Multiplier-size array (internal, reflection-created) | 0.012 | 242.00 | 50 | 3 |
| BinaryDelete | Multiplier-size array (internal, reflection-created) | 0.201 | 4,018.00 | 50 | 3 |
| BinaryUpdate | Multiplier-size array (internal, reflection-created) | 0.020 | 406.00 | 50 | 3 |
| AppendBuild | Segmented Hyper.Array | 0.009 | 90.00 | 100 | 3 |
| RandomIndexRead | Segmented Hyper.Array | 1.601 | 32.02 | 50,000 | 3 |
| SequentialEnumeration | Segmented Hyper.Array | 0.009 | 91.00 | 100 | 3 |
| InPlaceUpdate | Segmented Hyper.Array | 0.044 | 44.20 | 1,000 | 3 |
| RandomInsert | Segmented Hyper.Array | 0.008 | 156.00 | 50 | 3 |
| RandomDeleteInsertedItems | Segmented Hyper.Array | 0.008 | 152.00 | 50 | 3 |
| RandomDelete | Segmented Hyper.Array | 0.007 | 144.00 | 50 | 3 |
| ToArrayCopy | Segmented Hyper.Array | 0.005 | 49.00 | 100 | 3 |
| BrowseProjection | Segmented Hyper.Array | 0.003 | 30.00 | 100 | 3 |
| PredicateCount | Segmented Hyper.Array | 0.008 | 83.00 | 100 | 3 |
| RangeCopyAndTraversal | Segmented Hyper.Array | 0.017 | 340.00 | 50 | 3 |
| QueryablePipeline | Segmented Hyper.Array | 0.016 | 314.00 | 50 | 3 |
| PointerViewTraversal | Segmented Hyper.Array | 0.003 | 54.00 | 50 | 3 |
| BinarySearch | Segmented Hyper.Array | 0.327 | 327.10 | 1,000 | 3 |
| BinaryInsert | Segmented Hyper.Array | 0.027 | 542.00 | 50 | 3 |
| BinaryDelete | Segmented Hyper.Array | 0.025 | 492.00 | 50 | 3 |
| BinaryUpdate | Segmented Hyper.Array | 0.044 | 876.00 | 50 | 3 |
| AppendBuild | ArrayHuge (segmented preset) | 0.018 | 185.00 | 100 | 3 |
| RandomIndexRead | ArrayHuge (segmented preset) | 3.100 | 62.00 | 50,000 | 3 |
| SequentialEnumeration | ArrayHuge (segmented preset) | 0.016 | 158.00 | 100 | 3 |
| InPlaceUpdate | ArrayHuge (segmented preset) | 0.083 | 82.90 | 1,000 | 3 |
| RandomInsert | ArrayHuge (segmented preset) | 0.034 | 682.00 | 50 | 3 |
| RandomDeleteInsertedItems | ArrayHuge (segmented preset) | 0.012 | 248.00 | 50 | 3 |
| RandomDelete | ArrayHuge (segmented preset) | 0.016 | 322.00 | 50 | 3 |
| ToArrayCopy | ArrayHuge (segmented preset) | 0.012 | 122.00 | 100 | 3 |
| BrowseProjection | ArrayHuge (segmented preset) | 0.007 | 68.00 | 100 | 3 |
| PredicateCount | ArrayHuge (segmented preset) | 0.014 | 141.00 | 100 | 3 |
| RangeCopyAndTraversal | ArrayHuge (segmented preset) | 0.036 | 714.00 | 50 | 3 |
| QueryablePipeline | ArrayHuge (segmented preset) | 0.023 | 454.00 | 50 | 3 |
| PointerViewTraversal | ArrayHuge (segmented preset) | 0.004 | 76.00 | 50 | 3 |
| BinarySearch | ArrayHuge (segmented preset) | 0.562 | 562.00 | 1,000 | 3 |
| BinaryInsert | ArrayHuge (segmented preset) | 0.036 | 712.00 | 50 | 3 |
| BinaryDelete | ArrayHuge (segmented preset) | 0.043 | 858.00 | 50 | 3 |
| BinaryUpdate | ArrayHuge (segmented preset) | 0.075 | 1,494.00 | 50 | 3 |
| AppendBuild | Tree-based array (AVL) | 0.047 | 469.00 | 100 | 3 |
| RandomIndexRead | Tree-based array (AVL) | 0.158 | 3.16 | 50,000 | 3 |
| SequentialEnumeration | Tree-based array (AVL) | 0.003 | 34.00 | 100 | 3 |
| InPlaceUpdate | Tree-based array (AVL) | 0.175 | 174.60 | 1,000 | 3 |
| RandomInsert | Tree-based array (AVL) | 0.026 | 518.00 | 50 | 3 |
| RandomDeleteInsertedItems | Tree-based array (AVL) | 0.026 | 516.00 | 50 | 3 |
| RandomDelete | Tree-based array (AVL) | 0.024 | 470.00 | 50 | 3 |
| ToArrayCopy | Tree-based array (AVL) | 0.001 | 10.00 | 100 | 3 |
| BrowseProjection | Tree-based array (AVL) | 0.002 | 18.00 | 100 | 3 |
| PredicateCount | Tree-based array (AVL) | 0.002 | 20.00 | 100 | 3 |
| RangeCopyAndTraversal | Tree-based array (AVL) | 0.026 | 518.00 | 50 | 3 |
| QueryablePipeline | Tree-based array (AVL) | 0.006 | 114.00 | 50 | 3 |
| PointerViewTraversal | Tree-based array (AVL) | 0.002 | 32.00 | 50 | 3 |
| BinarySearch | Tree-based array (AVL) | 0.256 | 255.70 | 1,000 | 3 |
| BinaryInsert | Tree-based array (AVL) | 0.029 | 590.00 | 50 | 3 |
| BinaryDelete | Tree-based array (AVL) | 0.026 | 512.00 | 50 | 3 |
| BinaryUpdate | Tree-based array (AVL) | 0.053 | 1,068.00 | 50 | 3 |
| AppendBuild | B+ tree-based array | 0.006 | 58.00 | 100 | 3 |
| RandomIndexRead | B+ tree-based array | 2.783 | 55.66 | 50,000 | 3 |
| SequentialEnumeration | B+ tree-based array | 0.003 | 27.00 | 100 | 3 |
| InPlaceUpdate | B+ tree-based array | 0.071 | 71.00 | 1,000 | 3 |
| RandomInsert | B+ tree-based array | 0.010 | 200.00 | 50 | 3 |
| RandomDeleteInsertedItems | B+ tree-based array | 0.009 | 176.00 | 50 | 3 |
| RandomDelete | B+ tree-based array | 0.007 | 136.00 | 50 | 3 |
| ToArrayCopy | B+ tree-based array | 0.000 | 1.00 | 100 | 3 |
| BrowseProjection | B+ tree-based array | 0.003 | 32.00 | 100 | 3 |
| PredicateCount | B+ tree-based array | 0.001 | 14.00 | 100 | 3 |
| RangeCopyAndTraversal | B+ tree-based array | 0.004 | 76.00 | 50 | 3 |
| QueryablePipeline | B+ tree-based array | 0.004 | 86.00 | 50 | 3 |
| PointerViewTraversal | B+ tree-based array | 0.002 | 42.00 | 50 | 3 |
| BinarySearch | B+ tree-based array | 0.198 | 197.60 | 1,000 | 3 |
| BinaryInsert | B+ tree-based array | 0.020 | 394.00 | 50 | 3 |
| BinaryDelete | B+ tree-based array | 0.018 | 356.00 | 50 | 3 |
| BinaryUpdate | B+ tree-based array | 0.038 | 768.00 | 50 | 3 |
| AppendBuild | Delegate-backed DynamicArray | 0.005 | 55.00 | 100 | 3 |
| RandomIndexRead | Delegate-backed DynamicArray | 0.324 | 6.47 | 50,000 | 3 |
| SequentialEnumeration | Delegate-backed DynamicArray | 0.006 | 62.00 | 100 | 3 |
| InPlaceUpdate | Delegate-backed DynamicArray | 0.024 | 24.10 | 1,000 | 3 |
| RandomInsert | Delegate-backed DynamicArray | 0.003 | 60.00 | 50 | 3 |
| RandomDeleteInsertedItems | Delegate-backed DynamicArray | 0.003 | 52.00 | 50 | 3 |
| RandomDelete | Delegate-backed DynamicArray | 0.002 | 44.00 | 50 | 3 |
| ToArrayCopy | Delegate-backed DynamicArray | 0.001 | 8.00 | 100 | 3 |
| BrowseProjection | Delegate-backed DynamicArray | 0.002 | 16.00 | 100 | 3 |
| PredicateCount | Delegate-backed DynamicArray | 0.006 | 56.00 | 100 | 3 |
| RangeCopyAndTraversal | Delegate-backed DynamicArray | 0.005 | 102.00 | 50 | 3 |
| QueryablePipeline | Delegate-backed DynamicArray | 0.006 | 124.00 | 50 | 3 |
| PointerViewTraversal | Delegate-backed DynamicArray | 0.001 | 22.00 | 50 | 3 |
| BinarySearch | Delegate-backed DynamicArray | 0.056 | 56.30 | 1,000 | 3 |
| BinaryInsert | Delegate-backed DynamicArray | 0.007 | 134.00 | 50 | 3 |
| BinaryDelete | Delegate-backed DynamicArray | 0.006 | 130.00 | 50 | 3 |
| BinaryUpdate | Delegate-backed DynamicArray | 0.012 | 240.00 | 50 | 3 |

### 1,000 items

| Workload | Implementation | Median (ms) | ns / operation | Operations / sample | Samples |
|---|---|---:|---:|---:|---:|
| AppendBuild | Dynamic-size array | 0.055 | 55.10 | 1,000 | 3 |
| RandomIndexRead | Dynamic-size array | 0.147 | 2.94 | 50,000 | 3 |
| SequentialEnumeration | Dynamic-size array | 0.035 | 35.20 | 1,000 | 3 |
| InPlaceUpdate | Dynamic-size array | 0.019 | 18.90 | 1,000 | 3 |
| RandomInsert | Dynamic-size array | 0.010 | 200.00 | 50 | 3 |
| RandomDeleteInsertedItems | Dynamic-size array | 0.006 | 120.00 | 50 | 3 |
| RandomDelete | Dynamic-size array | 0.005 | 106.00 | 50 | 3 |
| ToArrayCopy | Dynamic-size array | 0.000 | 0.30 | 1,000 | 3 |
| BrowseProjection | Dynamic-size array | 0.012 | 12.30 | 1,000 | 3 |
| PredicateCount | Dynamic-size array | 0.016 | 16.10 | 1,000 | 3 |
| RangeCopyAndTraversal | Dynamic-size array | 0.023 | 45.80 | 500 | 3 |
| QueryablePipeline | Dynamic-size array | 0.030 | 59.40 | 500 | 3 |
| PointerViewTraversal | Dynamic-size array | 0.009 | 17.20 | 500 | 3 |
| BinarySearch | Dynamic-size array | 0.082 | 82.30 | 1,000 | 3 |
| BinaryInsert | Dynamic-size array | 0.010 | 202.00 | 50 | 3 |
| BinaryDelete | Dynamic-size array | 0.008 | 166.00 | 50 | 3 |
| BinaryUpdate | Dynamic-size array | 0.018 | 350.00 | 50 | 3 |
| AppendBuild | Fixed-capacity array | 0.047 | 46.70 | 1,000 | 3 |
| RandomIndexRead | Fixed-capacity array | 0.132 | 2.64 | 50,000 | 3 |
| SequentialEnumeration | Fixed-capacity array | 0.037 | 37.20 | 1,000 | 3 |
| InPlaceUpdate | Fixed-capacity array | 0.020 | 19.80 | 1,000 | 3 |
| RandomInsert | Fixed-capacity array | 0.010 | 198.00 | 50 | 3 |
| RandomDeleteInsertedItems | Fixed-capacity array | 0.006 | 122.00 | 50 | 3 |
| RandomDelete | Fixed-capacity array | 0.005 | 110.00 | 50 | 3 |
| ToArrayCopy | Fixed-capacity array | 0.000 | 0.40 | 1,000 | 3 |
| BrowseProjection | Fixed-capacity array | 0.012 | 12.20 | 1,000 | 3 |
| PredicateCount | Fixed-capacity array | 0.017 | 16.70 | 1,000 | 3 |
| RangeCopyAndTraversal | Fixed-capacity array | 0.023 | 45.40 | 500 | 3 |
| QueryablePipeline | Fixed-capacity array | 0.042 | 83.20 | 500 | 3 |
| PointerViewTraversal | Fixed-capacity array | 0.013 | 26.00 | 500 | 3 |
| BinarySearch | Fixed-capacity array | 0.120 | 119.80 | 1,000 | 3 |
| BinaryInsert | Fixed-capacity array | 0.015 | 298.00 | 50 | 3 |
| BinaryDelete | Fixed-capacity array | 0.012 | 242.00 | 50 | 3 |
| BinaryUpdate | Fixed-capacity array | 0.026 | 528.00 | 50 | 3 |
| AppendBuild | Multiplier-size array (internal, reflection-created) | 0.034 | 34.00 | 1,000 | 3 |
| RandomIndexRead | Multiplier-size array (internal, reflection-created) | 0.096 | 1.91 | 50,000 | 3 |
| SequentialEnumeration | Multiplier-size array (internal, reflection-created) | 0.035 | 34.80 | 1,000 | 3 |
| InPlaceUpdate | Multiplier-size array (internal, reflection-created) | 0.015 | 14.50 | 1,000 | 3 |
| RandomInsert | Multiplier-size array (internal, reflection-created) | 0.007 | 140.00 | 50 | 3 |
| RandomDeleteInsertedItems | Multiplier-size array (internal, reflection-created) | 0.004 | 78.00 | 50 | 3 |
| RandomDelete | Multiplier-size array (internal, reflection-created) | 0.003 | 66.00 | 50 | 3 |
| ToArrayCopy | Multiplier-size array (internal, reflection-created) | 0.000 | 0.40 | 1,000 | 3 |
| BrowseProjection | Multiplier-size array (internal, reflection-created) | 0.009 | 9.10 | 1,000 | 3 |
| PredicateCount | Multiplier-size array (internal, reflection-created) | 0.013 | 13.00 | 1,000 | 3 |
| RangeCopyAndTraversal | Multiplier-size array (internal, reflection-created) | 0.020 | 39.80 | 500 | 3 |
| QueryablePipeline | Multiplier-size array (internal, reflection-created) | 0.030 | 60.80 | 500 | 3 |
| PointerViewTraversal | Multiplier-size array (internal, reflection-created) | 0.010 | 19.60 | 500 | 3 |
| BinarySearch | Multiplier-size array (internal, reflection-created) | 0.070 | 70.50 | 1,000 | 3 |
| BinaryInsert | Multiplier-size array (internal, reflection-created) | 0.010 | 198.00 | 50 | 3 |
| BinaryDelete | Multiplier-size array (internal, reflection-created) | 0.008 | 160.00 | 50 | 3 |
| BinaryUpdate | Multiplier-size array (internal, reflection-created) | 0.018 | 368.00 | 50 | 3 |
| AppendBuild | Segmented Hyper.Array | 0.076 | 75.60 | 1,000 | 3 |
| RandomIndexRead | Segmented Hyper.Array | 2.124 | 42.48 | 50,000 | 3 |
| SequentialEnumeration | Segmented Hyper.Array | 0.101 | 100.90 | 1,000 | 3 |
| InPlaceUpdate | Segmented Hyper.Array | 0.056 | 55.50 | 1,000 | 3 |
| RandomInsert | Segmented Hyper.Array | 0.010 | 202.00 | 50 | 3 |
| RandomDeleteInsertedItems | Segmented Hyper.Array | 0.011 | 216.00 | 50 | 3 |
| RandomDelete | Segmented Hyper.Array | 0.010 | 200.00 | 50 | 3 |
| ToArrayCopy | Segmented Hyper.Array | 0.048 | 47.70 | 1,000 | 3 |
| BrowseProjection | Segmented Hyper.Array | 0.049 | 48.70 | 1,000 | 3 |
| PredicateCount | Segmented Hyper.Array | 0.060 | 60.50 | 1,000 | 3 |
| RangeCopyAndTraversal | Segmented Hyper.Array | 0.071 | 142.20 | 500 | 3 |
| QueryablePipeline | Segmented Hyper.Array | 0.114 | 227.80 | 500 | 3 |
| PointerViewTraversal | Segmented Hyper.Array | 0.029 | 59.00 | 500 | 3 |
| BinarySearch | Segmented Hyper.Array | 0.553 | 553.50 | 1,000 | 3 |
| BinaryInsert | Segmented Hyper.Array | 0.039 | 776.00 | 50 | 3 |
| BinaryDelete | Segmented Hyper.Array | 0.041 | 816.00 | 50 | 3 |
| BinaryUpdate | Segmented Hyper.Array | 0.078 | 1,552.00 | 50 | 3 |
| AppendBuild | ArrayHuge (segmented preset) | 0.110 | 109.90 | 1,000 | 3 |
| RandomIndexRead | ArrayHuge (segmented preset) | 3.787 | 75.73 | 50,000 | 3 |
| SequentialEnumeration | ArrayHuge (segmented preset) | 0.138 | 137.70 | 1,000 | 3 |
| InPlaceUpdate | ArrayHuge (segmented preset) | 0.092 | 91.60 | 1,000 | 3 |
| RandomInsert | ArrayHuge (segmented preset) | 0.012 | 244.00 | 50 | 3 |
| RandomDeleteInsertedItems | ArrayHuge (segmented preset) | 0.019 | 372.00 | 50 | 3 |
| RandomDelete | ArrayHuge (segmented preset) | 0.015 | 294.00 | 50 | 3 |
| ToArrayCopy | ArrayHuge (segmented preset) | 0.086 | 85.70 | 1,000 | 3 |
| BrowseProjection | ArrayHuge (segmented preset) | 0.084 | 84.10 | 1,000 | 3 |
| PredicateCount | ArrayHuge (segmented preset) | 0.088 | 88.40 | 1,000 | 3 |
| RangeCopyAndTraversal | ArrayHuge (segmented preset) | 0.112 | 223.20 | 500 | 3 |
| QueryablePipeline | ArrayHuge (segmented preset) | 0.106 | 211.60 | 500 | 3 |
| PointerViewTraversal | ArrayHuge (segmented preset) | 0.045 | 90.00 | 500 | 3 |
| BinarySearch | ArrayHuge (segmented preset) | 0.629 | 629.50 | 1,000 | 3 |
| BinaryInsert | ArrayHuge (segmented preset) | 0.043 | 862.00 | 50 | 3 |
| BinaryDelete | ArrayHuge (segmented preset) | 0.049 | 978.00 | 50 | 3 |
| BinaryUpdate | ArrayHuge (segmented preset) | 0.091 | 1,824.00 | 50 | 3 |
| AppendBuild | Tree-based array (AVL) | 0.661 | 661.10 | 1,000 | 3 |
| RandomIndexRead | Tree-based array (AVL) | 0.178 | 3.55 | 50,000 | 3 |
| SequentialEnumeration | Tree-based array (AVL) | 0.029 | 29.50 | 1,000 | 3 |
| InPlaceUpdate | Tree-based array (AVL) | 0.242 | 242.20 | 1,000 | 3 |
| RandomInsert | Tree-based array (AVL) | 0.035 | 694.00 | 50 | 3 |
| RandomDeleteInsertedItems | Tree-based array (AVL) | 0.031 | 616.00 | 50 | 3 |
| RandomDelete | Tree-based array (AVL) | 0.033 | 650.00 | 50 | 3 |
| ToArrayCopy | Tree-based array (AVL) | 0.012 | 11.80 | 1,000 | 3 |
| BrowseProjection | Tree-based array (AVL) | 0.019 | 19.10 | 1,000 | 3 |
| PredicateCount | Tree-based array (AVL) | 0.020 | 20.00 | 1,000 | 3 |
| RangeCopyAndTraversal | Tree-based array (AVL) | 0.297 | 594.00 | 500 | 3 |
| QueryablePipeline | Tree-based array (AVL) | 0.034 | 68.20 | 500 | 3 |
| PointerViewTraversal | Tree-based array (AVL) | 0.015 | 29.60 | 500 | 3 |
| BinarySearch | Tree-based array (AVL) | 0.377 | 376.70 | 1,000 | 3 |
| BinaryInsert | Tree-based array (AVL) | 0.039 | 788.00 | 50 | 3 |
| BinaryDelete | Tree-based array (AVL) | 0.035 | 694.00 | 50 | 3 |
| BinaryUpdate | Tree-based array (AVL) | 0.077 | 1,548.00 | 50 | 3 |
| AppendBuild | B+ tree-based array | 0.082 | 81.80 | 1,000 | 3 |
| RandomIndexRead | B+ tree-based array | 5.296 | 105.92 | 50,000 | 3 |
| SequentialEnumeration | B+ tree-based array | 0.027 | 27.10 | 1,000 | 3 |
| InPlaceUpdate | B+ tree-based array | 0.117 | 117.10 | 1,000 | 3 |
| RandomInsert | B+ tree-based array | 0.023 | 462.00 | 50 | 3 |
| RandomDeleteInsertedItems | B+ tree-based array | 0.022 | 440.00 | 50 | 3 |
| RandomDelete | B+ tree-based array | 0.021 | 418.00 | 50 | 3 |
| ToArrayCopy | B+ tree-based array | 0.001 | 1.00 | 1,000 | 3 |
| BrowseProjection | B+ tree-based array | 0.029 | 29.00 | 1,000 | 3 |
| PredicateCount | B+ tree-based array | 0.015 | 15.10 | 1,000 | 3 |
| RangeCopyAndTraversal | B+ tree-based array | 0.024 | 47.00 | 500 | 3 |
| QueryablePipeline | B+ tree-based array | 0.030 | 59.40 | 500 | 3 |
| PointerViewTraversal | B+ tree-based array | 0.018 | 37.00 | 500 | 3 |
| BinarySearch | B+ tree-based array | 0.299 | 299.30 | 1,000 | 3 |
| BinaryInsert | B+ tree-based array | 0.038 | 764.00 | 50 | 3 |
| BinaryDelete | B+ tree-based array | 0.038 | 754.00 | 50 | 3 |
| BinaryUpdate | B+ tree-based array | 0.075 | 1,502.00 | 50 | 3 |
| AppendBuild | Delegate-backed DynamicArray | 0.031 | 31.10 | 1,000 | 3 |
| RandomIndexRead | Delegate-backed DynamicArray | 0.187 | 3.74 | 50,000 | 3 |
| SequentialEnumeration | Delegate-backed DynamicArray | 0.045 | 44.90 | 1,000 | 3 |
| InPlaceUpdate | Delegate-backed DynamicArray | 0.016 | 16.00 | 1,000 | 3 |
| RandomInsert | Delegate-backed DynamicArray | 0.004 | 76.00 | 50 | 3 |
| RandomDeleteInsertedItems | Delegate-backed DynamicArray | 0.003 | 52.00 | 50 | 3 |
| RandomDelete | Delegate-backed DynamicArray | 0.002 | 44.00 | 50 | 3 |
| ToArrayCopy | Delegate-backed DynamicArray | 0.007 | 6.90 | 1,000 | 3 |
| BrowseProjection | Delegate-backed DynamicArray | 0.012 | 12.10 | 1,000 | 3 |
| PredicateCount | Delegate-backed DynamicArray | 0.034 | 34.40 | 1,000 | 3 |
| RangeCopyAndTraversal | Delegate-backed DynamicArray | 0.037 | 74.60 | 500 | 3 |
| QueryablePipeline | Delegate-backed DynamicArray | 0.043 | 86.60 | 500 | 3 |
| PointerViewTraversal | Delegate-backed DynamicArray | 0.009 | 18.40 | 500 | 3 |
| BinarySearch | Delegate-backed DynamicArray | 0.076 | 76.50 | 1,000 | 3 |
| BinaryInsert | Delegate-backed DynamicArray | 0.009 | 170.00 | 50 | 3 |
| BinaryDelete | Delegate-backed DynamicArray | 0.008 | 156.00 | 50 | 3 |
| BinaryUpdate | Delegate-backed DynamicArray | 0.015 | 298.00 | 50 | 3 |

### 10,000 items

| Workload | Implementation | Median (ms) | ns / operation | Operations / sample | Samples |
|---|---|---:|---:|---:|---:|
| AppendBuild | Dynamic-size array | 0.065 | 6.48 | 10,000 | 3 |
| RandomIndexRead | Dynamic-size array | 0.097 | 1.95 | 50,000 | 3 |
| SequentialEnumeration | Dynamic-size array | 0.052 | 5.22 | 10,000 | 3 |
| InPlaceUpdate | Dynamic-size array | 0.014 | 13.60 | 1,000 | 3 |
| RandomInsert | Dynamic-size array | 0.054 | 536.00 | 100 | 3 |
| RandomDeleteInsertedItems | Dynamic-size array | 0.029 | 285.00 | 100 | 3 |
| RandomDelete | Dynamic-size array | 0.024 | 239.00 | 100 | 3 |
| ToArrayCopy | Dynamic-size array | 0.015 | 1.54 | 10,000 | 3 |
| BrowseProjection | Dynamic-size array | 0.073 | 7.27 | 10,000 | 3 |
| PredicateCount | Dynamic-size array | 0.123 | 12.28 | 10,000 | 3 |
| RangeCopyAndTraversal | Dynamic-size array | 0.060 | 12.06 | 5,000 | 3 |
| QueryablePipeline | Dynamic-size array | 0.167 | 33.46 | 5,000 | 3 |
| PointerViewTraversal | Dynamic-size array | 0.071 | 14.22 | 5,000 | 3 |
| BinarySearch | Dynamic-size array | 0.094 | 93.70 | 1,000 | 3 |
| BinaryInsert | Dynamic-size array | 0.056 | 562.00 | 100 | 3 |
| BinaryDelete | Dynamic-size array | 0.037 | 367.00 | 100 | 3 |
| BinaryUpdate | Dynamic-size array | 0.093 | 933.00 | 100 | 3 |
| AppendBuild | Fixed-capacity array | 0.039 | 3.91 | 10,000 | 3 |
| RandomIndexRead | Fixed-capacity array | 0.098 | 1.97 | 50,000 | 3 |
| SequentialEnumeration | Fixed-capacity array | 0.053 | 5.29 | 10,000 | 3 |
| InPlaceUpdate | Fixed-capacity array | 0.014 | 14.00 | 1,000 | 3 |
| RandomInsert | Fixed-capacity array | 0.054 | 541.00 | 100 | 3 |
| RandomDeleteInsertedItems | Fixed-capacity array | 0.028 | 278.00 | 100 | 3 |
| RandomDelete | Fixed-capacity array | 0.023 | 232.00 | 100 | 3 |
| ToArrayCopy | Fixed-capacity array | 0.015 | 1.53 | 10,000 | 3 |
| BrowseProjection | Fixed-capacity array | 0.071 | 7.09 | 10,000 | 3 |
| PredicateCount | Fixed-capacity array | 0.118 | 11.78 | 10,000 | 3 |
| RangeCopyAndTraversal | Fixed-capacity array | 0.058 | 11.50 | 5,000 | 3 |
| QueryablePipeline | Fixed-capacity array | 0.146 | 29.30 | 5,000 | 3 |
| PointerViewTraversal | Fixed-capacity array | 0.072 | 14.42 | 5,000 | 3 |
| BinarySearch | Fixed-capacity array | 0.101 | 100.50 | 1,000 | 3 |
| BinaryInsert | Fixed-capacity array | 0.056 | 557.00 | 100 | 3 |
| BinaryDelete | Fixed-capacity array | 0.036 | 361.00 | 100 | 3 |
| BinaryUpdate | Fixed-capacity array | 0.090 | 902.00 | 100 | 3 |
| AppendBuild | Multiplier-size array (internal, reflection-created) | 0.049 | 4.92 | 10,000 | 3 |
| RandomIndexRead | Multiplier-size array (internal, reflection-created) | 0.099 | 1.99 | 50,000 | 3 |
| SequentialEnumeration | Multiplier-size array (internal, reflection-created) | 0.054 | 5.38 | 10,000 | 3 |
| InPlaceUpdate | Multiplier-size array (internal, reflection-created) | 0.014 | 14.30 | 1,000 | 3 |
| RandomInsert | Multiplier-size array (internal, reflection-created) | 0.052 | 521.00 | 100 | 3 |
| RandomDeleteInsertedItems | Multiplier-size array (internal, reflection-created) | 0.028 | 276.00 | 100 | 3 |
| RandomDelete | Multiplier-size array (internal, reflection-created) | 0.023 | 230.00 | 100 | 3 |
| ToArrayCopy | Multiplier-size array (internal, reflection-created) | 0.015 | 1.50 | 10,000 | 3 |
| BrowseProjection | Multiplier-size array (internal, reflection-created) | 0.074 | 7.36 | 10,000 | 3 |
| PredicateCount | Multiplier-size array (internal, reflection-created) | 0.124 | 12.37 | 10,000 | 3 |
| RangeCopyAndTraversal | Multiplier-size array (internal, reflection-created) | 0.061 | 12.22 | 5,000 | 3 |
| QueryablePipeline | Multiplier-size array (internal, reflection-created) | 0.140 | 27.94 | 5,000 | 3 |
| PointerViewTraversal | Multiplier-size array (internal, reflection-created) | 0.071 | 14.18 | 5,000 | 3 |
| BinarySearch | Multiplier-size array (internal, reflection-created) | 0.094 | 93.80 | 1,000 | 3 |
| BinaryInsert | Multiplier-size array (internal, reflection-created) | 0.056 | 561.00 | 100 | 3 |
| BinaryDelete | Multiplier-size array (internal, reflection-created) | 0.036 | 360.00 | 100 | 3 |
| BinaryUpdate | Multiplier-size array (internal, reflection-created) | 0.091 | 906.00 | 100 | 3 |
| AppendBuild | Segmented Hyper.Array | 0.758 | 75.76 | 10,000 | 3 |
| RandomIndexRead | Segmented Hyper.Array | 3.853 | 77.06 | 50,000 | 3 |
| SequentialEnumeration | Segmented Hyper.Array | 0.713 | 71.28 | 10,000 | 3 |
| InPlaceUpdate | Segmented Hyper.Array | 0.088 | 88.20 | 1,000 | 3 |
| RandomInsert | Segmented Hyper.Array | 0.031 | 308.00 | 100 | 3 |
| RandomDeleteInsertedItems | Segmented Hyper.Array | 0.063 | 634.00 | 100 | 3 |
| RandomDelete | Segmented Hyper.Array | 0.071 | 710.00 | 100 | 3 |
| ToArrayCopy | Segmented Hyper.Array | 0.703 | 70.31 | 10,000 | 3 |
| BrowseProjection | Segmented Hyper.Array | 0.745 | 74.51 | 10,000 | 3 |
| PredicateCount | Segmented Hyper.Array | 0.716 | 71.61 | 10,000 | 3 |
| RangeCopyAndTraversal | Segmented Hyper.Array | 0.480 | 96.04 | 5,000 | 3 |
| QueryablePipeline | Segmented Hyper.Array | 0.770 | 154.02 | 5,000 | 3 |
| PointerViewTraversal | Segmented Hyper.Array | 0.350 | 70.10 | 5,000 | 3 |
| BinarySearch | Segmented Hyper.Array | 0.839 | 838.80 | 1,000 | 3 |
| BinaryInsert | Segmented Hyper.Array | 0.151 | 1,508.00 | 100 | 3 |
| BinaryDelete | Segmented Hyper.Array | 0.168 | 1,682.00 | 100 | 3 |
| BinaryUpdate | Segmented Hyper.Array | 0.287 | 2,868.00 | 100 | 3 |
| AppendBuild | ArrayHuge (segmented preset) | 1.098 | 109.82 | 10,000 | 3 |
| RandomIndexRead | ArrayHuge (segmented preset) | 5.556 | 111.11 | 50,000 | 3 |
| SequentialEnumeration | ArrayHuge (segmented preset) | 0.764 | 76.45 | 10,000 | 3 |
| InPlaceUpdate | ArrayHuge (segmented preset) | 0.096 | 96.10 | 1,000 | 3 |
| RandomInsert | ArrayHuge (segmented preset) | 0.032 | 324.00 | 100 | 3 |
| RandomDeleteInsertedItems | ArrayHuge (segmented preset) | 0.074 | 739.00 | 100 | 3 |
| RandomDelete | ArrayHuge (segmented preset) | 0.077 | 767.00 | 100 | 3 |
| ToArrayCopy | ArrayHuge (segmented preset) | 0.796 | 79.62 | 10,000 | 3 |
| BrowseProjection | ArrayHuge (segmented preset) | 0.826 | 82.62 | 10,000 | 3 |
| PredicateCount | ArrayHuge (segmented preset) | 0.914 | 91.36 | 10,000 | 3 |
| RangeCopyAndTraversal | ArrayHuge (segmented preset) | 0.704 | 140.72 | 5,000 | 3 |
| QueryablePipeline | ArrayHuge (segmented preset) | 0.915 | 183.10 | 5,000 | 3 |
| PointerViewTraversal | ArrayHuge (segmented preset) | 0.465 | 92.90 | 5,000 | 3 |
| BinarySearch | ArrayHuge (segmented preset) | 1.162 | 1,162.10 | 1,000 | 3 |
| BinaryInsert | ArrayHuge (segmented preset) | 0.156 | 1,560.00 | 100 | 3 |
| BinaryDelete | ArrayHuge (segmented preset) | 0.207 | 2,075.00 | 100 | 3 |
| BinaryUpdate | ArrayHuge (segmented preset) | 0.394 | 3,939.00 | 100 | 3 |
| AppendBuild | Tree-based array (AVL) | 7.549 | 754.89 | 10,000 | 3 |
| RandomIndexRead | Tree-based array (AVL) | 0.242 | 4.84 | 50,000 | 3 |
| SequentialEnumeration | Tree-based array (AVL) | 0.081 | 8.07 | 10,000 | 3 |
| InPlaceUpdate | Tree-based array (AVL) | 0.318 | 317.70 | 1,000 | 3 |
| RandomInsert | Tree-based array (AVL) | 0.086 | 856.00 | 100 | 3 |
| RandomDeleteInsertedItems | Tree-based array (AVL) | 0.083 | 832.00 | 100 | 3 |
| RandomDelete | Tree-based array (AVL) | 0.105 | 1,046.00 | 100 | 3 |
| ToArrayCopy | Tree-based array (AVL) | 0.099 | 9.89 | 10,000 | 3 |
| BrowseProjection | Tree-based array (AVL) | 0.130 | 13.02 | 10,000 | 3 |
| PredicateCount | Tree-based array (AVL) | 0.189 | 18.86 | 10,000 | 3 |
| RangeCopyAndTraversal | Tree-based array (AVL) | 3.456 | 691.16 | 5,000 | 3 |
| QueryablePipeline | Tree-based array (AVL) | 0.218 | 43.64 | 5,000 | 3 |
| PointerViewTraversal | Tree-based array (AVL) | 0.142 | 28.38 | 5,000 | 3 |
| BinarySearch | Tree-based array (AVL) | 0.459 | 459.40 | 1,000 | 3 |
| BinaryInsert | Tree-based array (AVL) | 0.093 | 930.00 | 100 | 3 |
| BinaryDelete | Tree-based array (AVL) | 0.099 | 987.00 | 100 | 3 |
| BinaryUpdate | Tree-based array (AVL) | 0.199 | 1,987.00 | 100 | 3 |
| AppendBuild | B+ tree-based array | 0.595 | 59.48 | 10,000 | 3 |
| RandomIndexRead | B+ tree-based array | 7.750 | 155.00 | 50,000 | 3 |
| SequentialEnumeration | B+ tree-based array | 0.063 | 6.27 | 10,000 | 3 |
| InPlaceUpdate | B+ tree-based array | 0.159 | 159.40 | 1,000 | 3 |
| RandomInsert | B+ tree-based array | 0.051 | 510.00 | 100 | 3 |
| RandomDeleteInsertedItems | B+ tree-based array | 0.048 | 483.00 | 100 | 3 |
| RandomDelete | B+ tree-based array | 0.053 | 526.00 | 100 | 3 |
| ToArrayCopy | B+ tree-based array | 0.014 | 1.36 | 10,000 | 3 |
| BrowseProjection | B+ tree-based array | 0.247 | 24.70 | 10,000 | 3 |
| PredicateCount | B+ tree-based array | 0.148 | 14.77 | 10,000 | 3 |
| RangeCopyAndTraversal | B+ tree-based array | 0.100 | 19.94 | 5,000 | 3 |
| QueryablePipeline | B+ tree-based array | 0.209 | 41.88 | 5,000 | 3 |
| PointerViewTraversal | B+ tree-based array | 0.184 | 36.88 | 5,000 | 3 |
| BinarySearch | B+ tree-based array | 0.468 | 467.60 | 1,000 | 3 |
| BinaryInsert | B+ tree-based array | 0.097 | 966.00 | 100 | 3 |
| BinaryDelete | B+ tree-based array | 0.096 | 963.00 | 100 | 3 |
| BinaryUpdate | B+ tree-based array | 0.195 | 1,953.00 | 100 | 3 |
| AppendBuild | Delegate-backed DynamicArray | 0.150 | 15.02 | 10,000 | 3 |
| RandomIndexRead | Delegate-backed DynamicArray | 0.191 | 3.82 | 50,000 | 3 |
| SequentialEnumeration | Delegate-backed DynamicArray | 0.097 | 9.73 | 10,000 | 3 |
| InPlaceUpdate | Delegate-backed DynamicArray | 0.017 | 16.50 | 1,000 | 3 |
| RandomInsert | Delegate-backed DynamicArray | 0.045 | 454.00 | 100 | 3 |
| RandomDeleteInsertedItems | Delegate-backed DynamicArray | 0.026 | 256.00 | 100 | 3 |
| RandomDelete | Delegate-backed DynamicArray | 0.021 | 210.00 | 100 | 3 |
| ToArrayCopy | Delegate-backed DynamicArray | 0.046 | 4.59 | 10,000 | 3 |
| BrowseProjection | Delegate-backed DynamicArray | 0.084 | 8.36 | 10,000 | 3 |
| PredicateCount | Delegate-backed DynamicArray | 0.346 | 34.56 | 10,000 | 3 |
| RangeCopyAndTraversal | Delegate-backed DynamicArray | 0.172 | 34.42 | 5,000 | 3 |
| QueryablePipeline | Delegate-backed DynamicArray | 0.302 | 60.46 | 5,000 | 3 |
| PointerViewTraversal | Delegate-backed DynamicArray | 0.076 | 15.12 | 5,000 | 3 |
| BinarySearch | Delegate-backed DynamicArray | 0.106 | 106.50 | 1,000 | 3 |
| BinaryInsert | Delegate-backed DynamicArray | 0.054 | 538.00 | 100 | 3 |
| BinaryDelete | Delegate-backed DynamicArray | 0.037 | 368.00 | 100 | 3 |
| BinaryUpdate | Delegate-backed DynamicArray | 0.089 | 887.00 | 100 | 3 |

### 100,000 items

| Workload | Implementation | Median (ms) | ns / operation | Operations / sample | Samples |
|---|---|---:|---:|---:|---:|
| AppendBuild | Dynamic-size array | 0.492 | 4.92 | 100,000 | 3 |
| RandomIndexRead | Dynamic-size array | 0.518 | 2.59 | 200,000 | 3 |
| SequentialEnumeration | Dynamic-size array | 0.268 | 2.68 | 100,000 | 3 |
| InPlaceUpdate | Dynamic-size array | 0.054 | 5.37 | 10,000 | 3 |
| RandomInsert | Dynamic-size array | 2.279 | 4,558.40 | 500 | 3 |
| RandomDeleteInsertedItems | Dynamic-size array | 1.487 | 2,974.00 | 500 | 3 |
| RandomDelete | Dynamic-size array | 1.510 | 3,019.20 | 500 | 3 |
| ToArrayCopy | Dynamic-size array | 0.111 | 1.11 | 100,000 | 3 |
| BrowseProjection | Dynamic-size array | 0.918 | 9.18 | 100,000 | 3 |
| PredicateCount | Dynamic-size array | 1.633 | 16.33 | 100,000 | 3 |
| RangeCopyAndTraversal | Dynamic-size array | 0.197 | 3.95 | 50,000 | 3 |
| QueryablePipeline | Dynamic-size array | 1.527 | 30.55 | 50,000 | 3 |
| PointerViewTraversal | Dynamic-size array | 0.908 | 18.16 | 50,000 | 3 |
| BinarySearch | Dynamic-size array | 2.215 | 221.47 | 10,000 | 3 |
| BinaryInsert | Dynamic-size array | 2.438 | 4,875.60 | 500 | 3 |
| BinaryDelete | Dynamic-size array | 1.588 | 3,175.60 | 500 | 3 |
| BinaryUpdate | Dynamic-size array | 4.039 | 8,078.60 | 500 | 3 |
| AppendBuild | Fixed-capacity array | 0.472 | 4.72 | 100,000 | 3 |
| RandomIndexRead | Fixed-capacity array | 0.522 | 2.61 | 200,000 | 3 |
| SequentialEnumeration | Fixed-capacity array | 0.255 | 2.55 | 100,000 | 3 |
| InPlaceUpdate | Fixed-capacity array | 0.056 | 5.56 | 10,000 | 3 |
| RandomInsert | Fixed-capacity array | 2.385 | 4,770.60 | 500 | 3 |
| RandomDeleteInsertedItems | Fixed-capacity array | 1.479 | 2,958.40 | 500 | 3 |
| RandomDelete | Fixed-capacity array | 1.490 | 2,979.80 | 500 | 3 |
| ToArrayCopy | Fixed-capacity array | 0.112 | 1.12 | 100,000 | 3 |
| BrowseProjection | Fixed-capacity array | 0.805 | 8.05 | 100,000 | 3 |
| PredicateCount | Fixed-capacity array | 0.962 | 9.62 | 100,000 | 3 |
| RangeCopyAndTraversal | Fixed-capacity array | 0.112 | 2.24 | 50,000 | 3 |
| QueryablePipeline | Fixed-capacity array | 1.636 | 32.73 | 50,000 | 3 |
| PointerViewTraversal | Fixed-capacity array | 0.944 | 18.88 | 50,000 | 3 |
| BinarySearch | Fixed-capacity array | 2.196 | 219.65 | 10,000 | 3 |
| BinaryInsert | Fixed-capacity array | 2.421 | 4,842.40 | 500 | 3 |
| BinaryDelete | Fixed-capacity array | 1.664 | 3,328.80 | 500 | 3 |
| BinaryUpdate | Fixed-capacity array | 3.987 | 7,973.60 | 500 | 3 |
| AppendBuild | Multiplier-size array (internal, reflection-created) | 0.426 | 4.26 | 100,000 | 3 |
| RandomIndexRead | Multiplier-size array (internal, reflection-created) | 0.372 | 1.86 | 200,000 | 3 |
| SequentialEnumeration | Multiplier-size array (internal, reflection-created) | 0.221 | 2.21 | 100,000 | 3 |
| InPlaceUpdate | Multiplier-size array (internal, reflection-created) | 0.044 | 4.40 | 10,000 | 3 |
| RandomInsert | Multiplier-size array (internal, reflection-created) | 1.769 | 3,538.00 | 500 | 3 |
| RandomDeleteInsertedItems | Multiplier-size array (internal, reflection-created) | 0.970 | 1,940.60 | 500 | 3 |
| RandomDelete | Multiplier-size array (internal, reflection-created) | 0.970 | 1,940.40 | 500 | 3 |
| ToArrayCopy | Multiplier-size array (internal, reflection-created) | 0.027 | 0.27 | 100,000 | 3 |
| BrowseProjection | Multiplier-size array (internal, reflection-created) | 0.662 | 6.62 | 100,000 | 3 |
| PredicateCount | Multiplier-size array (internal, reflection-created) | 1.071 | 10.71 | 100,000 | 3 |
| RangeCopyAndTraversal | Multiplier-size array (internal, reflection-created) | 0.107 | 2.13 | 50,000 | 3 |
| QueryablePipeline | Multiplier-size array (internal, reflection-created) | 0.917 | 18.33 | 50,000 | 3 |
| PointerViewTraversal | Multiplier-size array (internal, reflection-created) | 0.677 | 13.53 | 50,000 | 3 |
| BinarySearch | Multiplier-size array (internal, reflection-created) | 1.566 | 156.61 | 10,000 | 3 |
| BinaryInsert | Multiplier-size array (internal, reflection-created) | 1.839 | 3,678.20 | 500 | 3 |
| BinaryDelete | Multiplier-size array (internal, reflection-created) | 1.040 | 2,080.60 | 500 | 3 |
| BinaryUpdate | Multiplier-size array (internal, reflection-created) | 2.926 | 5,853.00 | 500 | 3 |
| AppendBuild | Segmented Hyper.Array | 11.995 | 119.95 | 100,000 | 3 |
| RandomIndexRead | Segmented Hyper.Array | 21.141 | 105.71 | 200,000 | 3 |
| SequentialEnumeration | Segmented Hyper.Array | 8.046 | 80.46 | 100,000 | 3 |
| InPlaceUpdate | Segmented Hyper.Array | 1.069 | 106.87 | 10,000 | 3 |
| RandomInsert | Segmented Hyper.Array | 0.468 | 936.20 | 500 | 3 |
| RandomDeleteInsertedItems | Segmented Hyper.Array | 2.095 | 4,189.00 | 500 | 3 |
| RandomDelete | Segmented Hyper.Array | 2.132 | 4,263.40 | 500 | 3 |
| ToArrayCopy | Segmented Hyper.Array | 7.976 | 79.76 | 100,000 | 3 |
| BrowseProjection | Segmented Hyper.Array | 8.446 | 84.46 | 100,000 | 3 |
| PredicateCount | Segmented Hyper.Array | 8.896 | 88.96 | 100,000 | 3 |
| RangeCopyAndTraversal | Segmented Hyper.Array | 5.221 | 104.42 | 50,000 | 3 |
| QueryablePipeline | Segmented Hyper.Array | 8.989 | 179.78 | 50,000 | 3 |
| PointerViewTraversal | Segmented Hyper.Array | 4.483 | 89.67 | 50,000 | 3 |
| BinarySearch | Segmented Hyper.Array | 15.590 | 1,558.98 | 10,000 | 3 |
| BinaryInsert | Segmented Hyper.Array | 1.353 | 2,706.40 | 500 | 3 |
| BinaryDelete | Segmented Hyper.Array | 2.993 | 5,985.80 | 500 | 3 |
| BinaryUpdate | Segmented Hyper.Array | 4.445 | 8,889.60 | 500 | 3 |
| AppendBuild | ArrayHuge (segmented preset) | 12.509 | 125.09 | 100,000 | 3 |
| RandomIndexRead | ArrayHuge (segmented preset) | 25.648 | 128.24 | 200,000 | 3 |
| SequentialEnumeration | ArrayHuge (segmented preset) | 9.565 | 95.65 | 100,000 | 3 |
| InPlaceUpdate | ArrayHuge (segmented preset) | 1.300 | 130.04 | 10,000 | 3 |
| RandomInsert | ArrayHuge (segmented preset) | 0.260 | 519.80 | 500 | 3 |
| RandomDeleteInsertedItems | ArrayHuge (segmented preset) | 0.791 | 1,582.00 | 500 | 3 |
| RandomDelete | ArrayHuge (segmented preset) | 0.821 | 1,641.60 | 500 | 3 |
| ToArrayCopy | ArrayHuge (segmented preset) | 10.098 | 100.98 | 100,000 | 3 |
| BrowseProjection | ArrayHuge (segmented preset) | 10.366 | 103.66 | 100,000 | 3 |
| PredicateCount | ArrayHuge (segmented preset) | 11.034 | 110.34 | 100,000 | 3 |
| RangeCopyAndTraversal | ArrayHuge (segmented preset) | 6.812 | 136.25 | 50,000 | 3 |
| QueryablePipeline | ArrayHuge (segmented preset) | 11.146 | 222.91 | 50,000 | 3 |
| PointerViewTraversal | ArrayHuge (segmented preset) | 5.456 | 109.11 | 50,000 | 3 |
| BinarySearch | ArrayHuge (segmented preset) | 18.948 | 1,894.80 | 10,000 | 3 |
| BinaryInsert | ArrayHuge (segmented preset) | 1.349 | 2,697.80 | 500 | 3 |
| BinaryDelete | ArrayHuge (segmented preset) | 1.946 | 3,892.40 | 500 | 3 |
| BinaryUpdate | ArrayHuge (segmented preset) | 3.373 | 6,746.80 | 500 | 3 |
| AppendBuild | Tree-based array (AVL) | 88.852 | 888.52 | 100,000 | 3 |
| RandomIndexRead | Tree-based array (AVL) | 1.877 | 9.39 | 200,000 | 3 |
| SequentialEnumeration | Tree-based array (AVL) | 0.467 | 4.67 | 100,000 | 3 |
| InPlaceUpdate | Tree-based array (AVL) | 4.114 | 411.45 | 10,000 | 3 |
| RandomInsert | Tree-based array (AVL) | 0.635 | 1,270.20 | 500 | 3 |
| RandomDeleteInsertedItems | Tree-based array (AVL) | 0.617 | 1,233.80 | 500 | 3 |
| RandomDelete | Tree-based array (AVL) | 0.769 | 1,538.40 | 500 | 3 |
| ToArrayCopy | Tree-based array (AVL) | 0.950 | 9.50 | 100,000 | 3 |
| BrowseProjection | Tree-based array (AVL) | 1.277 | 12.77 | 100,000 | 3 |
| PredicateCount | Tree-based array (AVL) | 1.528 | 15.28 | 100,000 | 3 |
| RangeCopyAndTraversal | Tree-based array (AVL) | 40.491 | 809.83 | 50,000 | 3 |
| QueryablePipeline | Tree-based array (AVL) | 1.345 | 26.89 | 50,000 | 3 |
| PointerViewTraversal | Tree-based array (AVL) | 0.981 | 19.62 | 50,000 | 3 |
| BinarySearch | Tree-based array (AVL) | 5.689 | 568.87 | 10,000 | 3 |
| BinaryInsert | Tree-based array (AVL) | 0.570 | 1,140.20 | 500 | 3 |
| BinaryDelete | Tree-based array (AVL) | 0.589 | 1,177.60 | 500 | 3 |
| BinaryUpdate | Tree-based array (AVL) | 1.239 | 2,478.60 | 500 | 3 |
| AppendBuild | B+ tree-based array | 6.341 | 63.41 | 100,000 | 3 |
| RandomIndexRead | B+ tree-based array | 39.014 | 195.07 | 200,000 | 3 |
| SequentialEnumeration | B+ tree-based array | 0.273 | 2.73 | 100,000 | 3 |
| InPlaceUpdate | B+ tree-based array | 2.047 | 204.69 | 10,000 | 3 |
| RandomInsert | B+ tree-based array | 0.314 | 627.20 | 500 | 3 |
| RandomDeleteInsertedItems | B+ tree-based array | 0.297 | 593.60 | 500 | 3 |
| RandomDelete | B+ tree-based array | 0.308 | 616.80 | 500 | 3 |
| ToArrayCopy | B+ tree-based array | 0.122 | 1.22 | 100,000 | 3 |
| BrowseProjection | B+ tree-based array | 2.389 | 23.89 | 100,000 | 3 |
| PredicateCount | B+ tree-based array | 1.341 | 13.41 | 100,000 | 3 |
| RangeCopyAndTraversal | B+ tree-based array | 0.359 | 7.19 | 50,000 | 3 |
| QueryablePipeline | B+ tree-based array | 1.399 | 27.97 | 50,000 | 3 |
| PointerViewTraversal | B+ tree-based array | 1.407 | 28.14 | 50,000 | 3 |
| BinarySearch | B+ tree-based array | 4.885 | 488.52 | 10,000 | 3 |
| BinaryInsert | B+ tree-based array | 0.560 | 1,120.20 | 500 | 3 |
| BinaryDelete | B+ tree-based array | 0.522 | 1,045.00 | 500 | 3 |
| BinaryUpdate | B+ tree-based array | 1.084 | 2,167.20 | 500 | 3 |
| AppendBuild | Delegate-backed DynamicArray | 1.264 | 12.64 | 100,000 | 3 |
| RandomIndexRead | Delegate-backed DynamicArray | 0.718 | 3.59 | 200,000 | 3 |
| SequentialEnumeration | Delegate-backed DynamicArray | 0.505 | 5.05 | 100,000 | 3 |
| InPlaceUpdate | Delegate-backed DynamicArray | 0.067 | 6.71 | 10,000 | 3 |
| RandomInsert | Delegate-backed DynamicArray | 1.734 | 3,467.00 | 500 | 3 |
| RandomDeleteInsertedItems | Delegate-backed DynamicArray | 0.935 | 1,869.80 | 500 | 3 |
| RandomDelete | Delegate-backed DynamicArray | 0.947 | 1,893.60 | 500 | 3 |
| ToArrayCopy | Delegate-backed DynamicArray | 0.468 | 4.68 | 100,000 | 3 |
| BrowseProjection | Delegate-backed DynamicArray | 0.735 | 7.34 | 100,000 | 3 |
| PredicateCount | Delegate-backed DynamicArray | 3.256 | 32.56 | 100,000 | 3 |
| RangeCopyAndTraversal | Delegate-backed DynamicArray | 1.256 | 25.12 | 50,000 | 3 |
| QueryablePipeline | Delegate-backed DynamicArray | 2.683 | 53.65 | 50,000 | 3 |
| PointerViewTraversal | Delegate-backed DynamicArray | 0.660 | 13.21 | 50,000 | 3 |
| BinarySearch | Delegate-backed DynamicArray | 1.937 | 193.69 | 10,000 | 3 |
| BinaryInsert | Delegate-backed DynamicArray | 1.849 | 3,698.40 | 500 | 3 |
| BinaryDelete | Delegate-backed DynamicArray | 1.039 | 2,078.80 | 500 | 3 |
| BinaryUpdate | Delegate-backed DynamicArray | 2.881 | 5,761.20 | 500 | 3 |

### 1,000,000 items

| Workload | Implementation | Median (ms) | ns / operation | Operations / sample | Samples |
|---|---|---:|---:|---:|---:|
| AppendBuild | Dynamic-size array | 5.540 | 5.54 | 1,000,000 | 3 |
| RandomIndexRead | Dynamic-size array | 3.955 | 3.95 | 1,000,000 | 3 |
| SequentialEnumeration | Dynamic-size array | 2.111 | 2.11 | 1,000,000 | 3 |
| InPlaceUpdate | Dynamic-size array | 0.390 | 3.90 | 100,000 | 3 |
| RandomInsert | Dynamic-size array | 23.067 | 46,133.20 | 500 | 3 |
| RandomDeleteInsertedItems | Dynamic-size array | 55.306 | 110,611.80 | 500 | 3 |
| RandomDelete | Dynamic-size array | 53.741 | 107,481.80 | 500 | 3 |
| ToArrayCopy | Dynamic-size array | 0.454 | 0.45 | 1,000,000 | 3 |
| BrowseProjection | Dynamic-size array | 6.390 | 6.39 | 1,000,000 | 3 |
| PredicateCount | Dynamic-size array | 12.260 | 12.26 | 1,000,000 | 3 |
| RangeCopyAndTraversal | Dynamic-size array | 1.124 | 2.25 | 500,000 | 3 |
| QueryablePipeline | Dynamic-size array | 9.278 | 18.56 | 500,000 | 3 |
| PointerViewTraversal | Dynamic-size array | 8.695 | 17.39 | 500,000 | 3 |
| BinarySearch | Dynamic-size array | 21.901 | 219.01 | 100,000 | 3 |
| BinaryInsert | Dynamic-size array | 16.719 | 33,437.80 | 500 | 3 |
| BinaryDelete | Dynamic-size array | 40.496 | 80,992.40 | 500 | 3 |
| BinaryUpdate | Dynamic-size array | 78.609 | 157,217.40 | 500 | 3 |
| AppendBuild | Fixed-capacity array | 3.511 | 3.51 | 1,000,000 | 3 |
| RandomIndexRead | Fixed-capacity array | 3.639 | 3.64 | 1,000,000 | 3 |
| SequentialEnumeration | Fixed-capacity array | 1.665 | 1.67 | 1,000,000 | 3 |
| InPlaceUpdate | Fixed-capacity array | 0.340 | 3.40 | 100,000 | 3 |
| RandomInsert | Fixed-capacity array | 22.392 | 44,783.40 | 500 | 3 |
| RandomDeleteInsertedItems | Fixed-capacity array | 46.368 | 92,736.00 | 500 | 3 |
| RandomDelete | Fixed-capacity array | 44.546 | 89,092.40 | 500 | 3 |
| ToArrayCopy | Fixed-capacity array | 0.716 | 0.72 | 1,000,000 | 3 |
| BrowseProjection | Fixed-capacity array | 6.193 | 6.19 | 1,000,000 | 3 |
| PredicateCount | Fixed-capacity array | 12.011 | 12.01 | 1,000,000 | 3 |
| RangeCopyAndTraversal | Fixed-capacity array | 1.125 | 2.25 | 500,000 | 3 |
| QueryablePipeline | Fixed-capacity array | 9.815 | 19.63 | 500,000 | 3 |
| PointerViewTraversal | Fixed-capacity array | 6.588 | 13.18 | 500,000 | 3 |
| BinarySearch | Fixed-capacity array | 20.807 | 208.07 | 100,000 | 3 |
| BinaryInsert | Fixed-capacity array | 16.872 | 33,744.80 | 500 | 3 |
| BinaryDelete | Fixed-capacity array | 40.188 | 80,376.40 | 500 | 3 |
| BinaryUpdate | Fixed-capacity array | 79.835 | 159,670.40 | 500 | 3 |
| AppendBuild | Multiplier-size array (internal, reflection-created) | 4.503 | 4.50 | 1,000,000 | 3 |
| RandomIndexRead | Multiplier-size array (internal, reflection-created) | 3.390 | 3.39 | 1,000,000 | 3 |
| SequentialEnumeration | Multiplier-size array (internal, reflection-created) | 1.699 | 1.70 | 1,000,000 | 3 |
| InPlaceUpdate | Multiplier-size array (internal, reflection-created) | 0.290 | 2.90 | 100,000 | 3 |
| RandomInsert | Multiplier-size array (internal, reflection-created) | 17.486 | 34,971.80 | 500 | 3 |
| RandomDeleteInsertedItems | Multiplier-size array (internal, reflection-created) | 41.240 | 82,479.80 | 500 | 3 |
| RandomDelete | Multiplier-size array (internal, reflection-created) | 42.042 | 84,084.20 | 500 | 3 |
| ToArrayCopy | Multiplier-size array (internal, reflection-created) | 0.553 | 0.55 | 1,000,000 | 3 |
| BrowseProjection | Multiplier-size array (internal, reflection-created) | 5.874 | 5.87 | 1,000,000 | 3 |
| PredicateCount | Multiplier-size array (internal, reflection-created) | 10.637 | 10.64 | 1,000,000 | 3 |
| RangeCopyAndTraversal | Multiplier-size array (internal, reflection-created) | 1.143 | 2.29 | 500,000 | 3 |
| QueryablePipeline | Multiplier-size array (internal, reflection-created) | 9.727 | 19.45 | 500,000 | 3 |
| PointerViewTraversal | Multiplier-size array (internal, reflection-created) | 6.041 | 12.08 | 500,000 | 3 |
| BinarySearch | Multiplier-size array (internal, reflection-created) | 21.131 | 211.31 | 100,000 | 3 |
| BinaryInsert | Multiplier-size array (internal, reflection-created) | 16.833 | 33,666.00 | 500 | 3 |
| BinaryDelete | Multiplier-size array (internal, reflection-created) | 40.005 | 80,009.80 | 500 | 3 |
| BinaryUpdate | Multiplier-size array (internal, reflection-created) | 78.940 | 157,880.80 | 500 | 3 |
| AppendBuild | Segmented Hyper.Array | 103.292 | 103.29 | 1,000,000 | 3 |
| RandomIndexRead | Segmented Hyper.Array | 151.892 | 151.89 | 1,000,000 | 3 |
| SequentialEnumeration | Segmented Hyper.Array | 83.022 | 83.02 | 1,000,000 | 3 |
| InPlaceUpdate | Segmented Hyper.Array | 15.171 | 151.71 | 100,000 | 3 |
| RandomInsert | Segmented Hyper.Array | 2.624 | 5,248.80 | 500 | 3 |
| RandomDeleteInsertedItems | Segmented Hyper.Array | 9.307 | 18,614.20 | 500 | 3 |
| RandomDelete | Segmented Hyper.Array | 9.408 | 18,815.40 | 500 | 3 |
| ToArrayCopy | Segmented Hyper.Array | 83.684 | 83.68 | 1,000,000 | 3 |
| BrowseProjection | Segmented Hyper.Array | 85.629 | 85.63 | 1,000,000 | 3 |
| PredicateCount | Segmented Hyper.Array | 89.608 | 89.61 | 1,000,000 | 3 |
| RangeCopyAndTraversal | Segmented Hyper.Array | 54.133 | 108.27 | 500,000 | 3 |
| QueryablePipeline | Segmented Hyper.Array | 90.083 | 180.17 | 500,000 | 3 |
| PointerViewTraversal | Segmented Hyper.Array | 46.158 | 92.32 | 500,000 | 3 |
| BinarySearch | Segmented Hyper.Array | 220.361 | 2,203.61 | 100,000 | 3 |
| BinaryInsert | Segmented Hyper.Array | 3.558 | 7,116.20 | 500 | 3 |
| BinaryDelete | Segmented Hyper.Array | 2.309 | 4,617.80 | 500 | 3 |
| BinaryUpdate | Segmented Hyper.Array | 5.773 | 11,546.60 | 500 | 3 |
| AppendBuild | ArrayHuge (segmented preset) | 113.420 | 113.42 | 1,000,000 | 3 |
| RandomIndexRead | ArrayHuge (segmented preset) | 165.336 | 165.34 | 1,000,000 | 3 |
| SequentialEnumeration | ArrayHuge (segmented preset) | 101.778 | 101.78 | 1,000,000 | 3 |
| InPlaceUpdate | ArrayHuge (segmented preset) | 16.291 | 162.91 | 100,000 | 3 |
| RandomInsert | ArrayHuge (segmented preset) | 0.590 | 1,179.40 | 500 | 3 |
| RandomDeleteInsertedItems | ArrayHuge (segmented preset) | 0.802 | 1,603.80 | 500 | 3 |
| RandomDelete | ArrayHuge (segmented preset) | 1.574 | 3,147.20 | 500 | 3 |
| ToArrayCopy | ArrayHuge (segmented preset) | 100.663 | 100.66 | 1,000,000 | 3 |
| BrowseProjection | ArrayHuge (segmented preset) | 103.164 | 103.16 | 1,000,000 | 3 |
| PredicateCount | ArrayHuge (segmented preset) | 106.327 | 106.33 | 1,000,000 | 3 |
| RangeCopyAndTraversal | ArrayHuge (segmented preset) | 62.905 | 125.81 | 500,000 | 3 |
| QueryablePipeline | ArrayHuge (segmented preset) | 109.754 | 219.51 | 500,000 | 3 |
| PointerViewTraversal | ArrayHuge (segmented preset) | 54.508 | 109.02 | 500,000 | 3 |
| BinarySearch | ArrayHuge (segmented preset) | 267.867 | 2,678.67 | 100,000 | 3 |
| BinaryInsert | ArrayHuge (segmented preset) | 1.677 | 3,354.40 | 500 | 3 |
| BinaryDelete | ArrayHuge (segmented preset) | 1.547 | 3,093.20 | 500 | 3 |
| BinaryUpdate | ArrayHuge (segmented preset) | 4.720 | 9,439.80 | 500 | 3 |
| AppendBuild | Tree-based array (AVL) | 275.907 | 275.91 | 1,000,000 | 3 |
| RandomIndexRead | Tree-based array (AVL) | 48.394 | 48.39 | 1,000,000 | 3 |
| SequentialEnumeration | Tree-based array (AVL) | 6.917 | 6.92 | 1,000,000 | 3 |
| InPlaceUpdate | Tree-based array (AVL) | 69.372 | 693.72 | 100,000 | 3 |
| RandomInsert | Tree-based array (AVL) | 0.793 | 1,586.00 | 500 | 3 |
| RandomDeleteInsertedItems | Tree-based array (AVL) | 0.681 | 1,361.40 | 500 | 3 |
| RandomDelete | Tree-based array (AVL) | 0.870 | 1,739.00 | 500 | 3 |
| ToArrayCopy | Tree-based array (AVL) | 4.481 | 4.48 | 1,000,000 | 3 |
| BrowseProjection | Tree-based array (AVL) | 6.146 | 6.15 | 1,000,000 | 3 |
| PredicateCount | Tree-based array (AVL) | 19.006 | 19.01 | 1,000,000 | 3 |
| RangeCopyAndTraversal | Tree-based array (AVL) | 124.950 | 249.90 | 500,000 | 3 |
| QueryablePipeline | Tree-based array (AVL) | 11.219 | 22.44 | 500,000 | 3 |
| PointerViewTraversal | Tree-based array (AVL) | 6.425 | 12.85 | 500,000 | 3 |
| BinarySearch | Tree-based array (AVL) | 85.414 | 854.14 | 100,000 | 3 |
| BinaryInsert | Tree-based array (AVL) | 0.263 | 525.00 | 500 | 3 |
| BinaryDelete | Tree-based array (AVL) | 0.239 | 477.60 | 500 | 3 |
| BinaryUpdate | Tree-based array (AVL) | 0.545 | 1,090.60 | 500 | 3 |
| AppendBuild | B+ tree-based array | 76.839 | 76.84 | 1,000,000 | 3 |
| RandomIndexRead | B+ tree-based array | 165.702 | 165.70 | 1,000,000 | 3 |
| SequentialEnumeration | B+ tree-based array | 2.531 | 2.53 | 1,000,000 | 3 |
| InPlaceUpdate | B+ tree-based array | 16.751 | 167.51 | 100,000 | 3 |
| RandomInsert | B+ tree-based array | 0.200 | 400.40 | 500 | 3 |
| RandomDeleteInsertedItems | B+ tree-based array | 0.155 | 310.40 | 500 | 3 |
| RandomDelete | B+ tree-based array | 0.205 | 410.40 | 500 | 3 |
| ToArrayCopy | B+ tree-based array | 1.217 | 1.22 | 1,000,000 | 3 |
| BrowseProjection | B+ tree-based array | 9.021 | 9.02 | 1,000,000 | 3 |
| PredicateCount | B+ tree-based array | 13.160 | 13.16 | 1,000,000 | 3 |
| RangeCopyAndTraversal | B+ tree-based array | 4.628 | 9.26 | 500,000 | 3 |
| QueryablePipeline | B+ tree-based array | 12.139 | 24.28 | 500,000 | 3 |
| PointerViewTraversal | B+ tree-based array | 7.822 | 15.64 | 500,000 | 3 |
| BinarySearch | B+ tree-based array | 65.556 | 655.56 | 100,000 | 3 |
| BinaryInsert | B+ tree-based array | 0.272 | 544.80 | 500 | 3 |
| BinaryDelete | B+ tree-based array | 0.267 | 533.60 | 500 | 3 |
| BinaryUpdate | B+ tree-based array | 0.616 | 1,231.80 | 500 | 3 |
| AppendBuild | Delegate-backed DynamicArray | 13.367 | 13.37 | 1,000,000 | 3 |
| RandomIndexRead | Delegate-backed DynamicArray | 5.742 | 5.74 | 1,000,000 | 3 |
| SequentialEnumeration | Delegate-backed DynamicArray | 4.580 | 4.58 | 1,000,000 | 3 |
| InPlaceUpdate | Delegate-backed DynamicArray | 0.535 | 5.35 | 100,000 | 3 |
| RandomInsert | Delegate-backed DynamicArray | 17.314 | 34,628.20 | 500 | 3 |
| RandomDeleteInsertedItems | Delegate-backed DynamicArray | 41.036 | 82,072.60 | 500 | 3 |
| RandomDelete | Delegate-backed DynamicArray | 42.394 | 84,788.00 | 500 | 3 |
| ToArrayCopy | Delegate-backed DynamicArray | 2.520 | 2.52 | 1,000,000 | 3 |
| BrowseProjection | Delegate-backed DynamicArray | 5.414 | 5.41 | 1,000,000 | 3 |
| PredicateCount | Delegate-backed DynamicArray | 32.233 | 32.23 | 1,000,000 | 3 |
| RangeCopyAndTraversal | Delegate-backed DynamicArray | 5.835 | 11.67 | 500,000 | 3 |
| QueryablePipeline | Delegate-backed DynamicArray | 25.631 | 51.26 | 500,000 | 3 |
| PointerViewTraversal | Delegate-backed DynamicArray | 5.498 | 11.00 | 500,000 | 3 |
| BinarySearch | Delegate-backed DynamicArray | 21.601 | 216.01 | 100,000 | 3 |
| BinaryInsert | Delegate-backed DynamicArray | 16.684 | 33,367.60 | 500 | 3 |
| BinaryDelete | Delegate-backed DynamicArray | 39.988 | 79,976.60 | 500 | 3 |
| BinaryUpdate | Delegate-backed DynamicArray | 78.250 | 156,500.80 | 500 | 3 |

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
