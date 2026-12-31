# Array performance benchmarks

- Benchmark combinations: **40**
- Passed: **40**
- Failed: **0**
- Branch: perf/btree-array-global-index-cache
- Commit: ed6ec79ed0d8dd03eec6cd413b72998d357a0165
- Run ID: 52925582791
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
| AppendBuild | Dynamic-size array | 0.008 | 81.00 | 100 | 3 |
| RandomIndexRead | Dynamic-size array | 0.128 | 2.57 | 50,000 | 3 |
| SequentialEnumeration | Dynamic-size array | 0.003 | 30.00 | 100 | 3 |
| InPlaceUpdate | Dynamic-size array | 0.019 | 19.50 | 1,000 | 3 |
| RandomInsert | Dynamic-size array | 0.038 | 762.00 | 50 | 3 |
| RandomDeleteInsertedItems | Dynamic-size array | 0.005 | 96.00 | 50 | 3 |
| RandomDelete | Dynamic-size array | 0.004 | 84.00 | 50 | 3 |
| ToArrayCopy | Dynamic-size array | 0.000 | 2.00 | 100 | 3 |
| BrowseProjection | Dynamic-size array | 0.001 | 13.00 | 100 | 3 |
| PredicateCount | Dynamic-size array | 0.002 | 17.00 | 100 | 3 |
| RangeCopyAndTraversal | Dynamic-size array | 0.002 | 40.00 | 50 | 3 |
| QueryablePipeline | Dynamic-size array | 0.006 | 118.00 | 50 | 3 |
| PointerViewTraversal | Dynamic-size array | 0.002 | 30.00 | 50 | 3 |
| BinarySearch | Dynamic-size array | 0.074 | 74.00 | 1,000 | 3 |
| BinaryInsert | Dynamic-size array | 0.011 | 226.00 | 50 | 3 |
| BinaryDelete | Dynamic-size array | 0.010 | 194.00 | 50 | 3 |
| BinaryUpdate | Dynamic-size array | 0.019 | 388.00 | 50 | 3 |
| AppendBuild | Fixed-capacity array | 0.006 | 60.00 | 100 | 3 |
| RandomIndexRead | Fixed-capacity array | 0.097 | 1.93 | 50,000 | 3 |
| SequentialEnumeration | Fixed-capacity array | 0.003 | 25.00 | 100 | 3 |
| InPlaceUpdate | Fixed-capacity array | 0.014 | 13.70 | 1,000 | 3 |
| RandomInsert | Fixed-capacity array | 0.006 | 122.00 | 50 | 3 |
| RandomDeleteInsertedItems | Fixed-capacity array | 0.003 | 62.00 | 50 | 3 |
| RandomDelete | Fixed-capacity array | 0.003 | 56.00 | 50 | 3 |
| ToArrayCopy | Fixed-capacity array | 0.000 | 1.00 | 100 | 3 |
| BrowseProjection | Fixed-capacity array | 0.001 | 10.00 | 100 | 3 |
| PredicateCount | Fixed-capacity array | 0.001 | 12.00 | 100 | 3 |
| RangeCopyAndTraversal | Fixed-capacity array | 0.002 | 38.00 | 50 | 3 |
| QueryablePipeline | Fixed-capacity array | 0.004 | 86.00 | 50 | 3 |
| PointerViewTraversal | Fixed-capacity array | 0.001 | 20.00 | 50 | 3 |
| BinarySearch | Fixed-capacity array | 0.053 | 53.40 | 1,000 | 3 |
| BinaryInsert | Fixed-capacity array | 0.008 | 166.00 | 50 | 3 |
| BinaryDelete | Fixed-capacity array | 0.007 | 138.00 | 50 | 3 |
| BinaryUpdate | Fixed-capacity array | 0.013 | 264.00 | 50 | 3 |
| AppendBuild | Multiplier-size array (internal, reflection-created) | 0.008 | 82.00 | 100 | 3 |
| RandomIndexRead | Multiplier-size array (internal, reflection-created) | 0.096 | 1.92 | 50,000 | 3 |
| SequentialEnumeration | Multiplier-size array (internal, reflection-created) | 0.003 | 27.00 | 100 | 3 |
| InPlaceUpdate | Multiplier-size array (internal, reflection-created) | 0.014 | 14.30 | 1,000 | 3 |
| RandomInsert | Multiplier-size array (internal, reflection-created) | 0.007 | 144.00 | 50 | 3 |
| RandomDeleteInsertedItems | Multiplier-size array (internal, reflection-created) | 0.196 | 3,916.00 | 50 | 3 |
| RandomDelete | Multiplier-size array (internal, reflection-created) | 0.133 | 2,662.00 | 50 | 3 |
| ToArrayCopy | Multiplier-size array (internal, reflection-created) | 0.000 | 2.00 | 100 | 3 |
| BrowseProjection | Multiplier-size array (internal, reflection-created) | 0.001 | 9.00 | 100 | 3 |
| PredicateCount | Multiplier-size array (internal, reflection-created) | 0.001 | 12.00 | 100 | 3 |
| RangeCopyAndTraversal | Multiplier-size array (internal, reflection-created) | 0.004 | 74.00 | 50 | 3 |
| QueryablePipeline | Multiplier-size array (internal, reflection-created) | 0.004 | 90.00 | 50 | 3 |
| PointerViewTraversal | Multiplier-size array (internal, reflection-created) | 0.002 | 42.00 | 50 | 3 |
| BinarySearch | Multiplier-size array (internal, reflection-created) | 0.052 | 52.00 | 1,000 | 3 |
| BinaryInsert | Multiplier-size array (internal, reflection-created) | 0.008 | 162.00 | 50 | 3 |
| BinaryDelete | Multiplier-size array (internal, reflection-created) | 0.164 | 3,284.00 | 50 | 3 |
| BinaryUpdate | Multiplier-size array (internal, reflection-created) | 0.013 | 264.00 | 50 | 3 |
| AppendBuild | Segmented Hyper.Array | 0.009 | 93.00 | 100 | 3 |
| RandomIndexRead | Segmented Hyper.Array | 1.590 | 31.80 | 50,000 | 3 |
| SequentialEnumeration | Segmented Hyper.Array | 0.009 | 89.00 | 100 | 3 |
| InPlaceUpdate | Segmented Hyper.Array | 0.046 | 46.40 | 1,000 | 3 |
| RandomInsert | Segmented Hyper.Array | 0.007 | 142.00 | 50 | 3 |
| RandomDeleteInsertedItems | Segmented Hyper.Array | 0.007 | 150.00 | 50 | 3 |
| RandomDelete | Segmented Hyper.Array | 0.007 | 144.00 | 50 | 3 |
| ToArrayCopy | Segmented Hyper.Array | 0.005 | 52.00 | 100 | 3 |
| BrowseProjection | Segmented Hyper.Array | 0.003 | 30.00 | 100 | 3 |
| PredicateCount | Segmented Hyper.Array | 0.008 | 82.00 | 100 | 3 |
| RangeCopyAndTraversal | Segmented Hyper.Array | 0.018 | 352.00 | 50 | 3 |
| QueryablePipeline | Segmented Hyper.Array | 0.016 | 326.00 | 50 | 3 |
| PointerViewTraversal | Segmented Hyper.Array | 0.003 | 54.00 | 50 | 3 |
| BinarySearch | Segmented Hyper.Array | 0.320 | 320.30 | 1,000 | 3 |
| BinaryInsert | Segmented Hyper.Array | 0.027 | 532.00 | 50 | 3 |
| BinaryDelete | Segmented Hyper.Array | 0.026 | 526.00 | 50 | 3 |
| BinaryUpdate | Segmented Hyper.Array | 0.046 | 920.00 | 50 | 3 |
| AppendBuild | ArrayHuge (segmented preset) | 0.019 | 194.00 | 100 | 3 |
| RandomIndexRead | ArrayHuge (segmented preset) | 3.293 | 65.85 | 50,000 | 3 |
| SequentialEnumeration | ArrayHuge (segmented preset) | 0.015 | 145.00 | 100 | 3 |
| InPlaceUpdate | ArrayHuge (segmented preset) | 0.087 | 86.70 | 1,000 | 3 |
| RandomInsert | ArrayHuge (segmented preset) | 0.013 | 252.00 | 50 | 3 |
| RandomDeleteInsertedItems | ArrayHuge (segmented preset) | 0.012 | 244.00 | 50 | 3 |
| RandomDelete | ArrayHuge (segmented preset) | 0.014 | 272.00 | 50 | 3 |
| ToArrayCopy | ArrayHuge (segmented preset) | 0.009 | 95.00 | 100 | 3 |
| BrowseProjection | ArrayHuge (segmented preset) | 0.009 | 92.00 | 100 | 3 |
| PredicateCount | ArrayHuge (segmented preset) | 0.012 | 123.00 | 100 | 3 |
| RangeCopyAndTraversal | ArrayHuge (segmented preset) | 0.028 | 552.00 | 50 | 3 |
| QueryablePipeline | ArrayHuge (segmented preset) | 0.016 | 322.00 | 50 | 3 |
| PointerViewTraversal | ArrayHuge (segmented preset) | 0.004 | 82.00 | 50 | 3 |
| BinarySearch | ArrayHuge (segmented preset) | 0.571 | 570.80 | 1,000 | 3 |
| BinaryInsert | ArrayHuge (segmented preset) | 0.037 | 738.00 | 50 | 3 |
| BinaryDelete | ArrayHuge (segmented preset) | 0.045 | 896.00 | 50 | 3 |
| BinaryUpdate | ArrayHuge (segmented preset) | 0.078 | 1,556.00 | 50 | 3 |
| AppendBuild | Tree-based array (AVL) | 0.047 | 472.00 | 100 | 3 |
| RandomIndexRead | Tree-based array (AVL) | 0.158 | 3.16 | 50,000 | 3 |
| SequentialEnumeration | Tree-based array (AVL) | 0.004 | 36.00 | 100 | 3 |
| InPlaceUpdate | Tree-based array (AVL) | 0.180 | 180.20 | 1,000 | 3 |
| RandomInsert | Tree-based array (AVL) | 0.026 | 528.00 | 50 | 3 |
| RandomDeleteInsertedItems | Tree-based array (AVL) | 0.026 | 516.00 | 50 | 3 |
| RandomDelete | Tree-based array (AVL) | 0.023 | 468.00 | 50 | 3 |
| ToArrayCopy | Tree-based array (AVL) | 0.001 | 9.00 | 100 | 3 |
| BrowseProjection | Tree-based array (AVL) | 0.002 | 20.00 | 100 | 3 |
| PredicateCount | Tree-based array (AVL) | 0.002 | 20.00 | 100 | 3 |
| RangeCopyAndTraversal | Tree-based array (AVL) | 0.025 | 504.00 | 50 | 3 |
| QueryablePipeline | Tree-based array (AVL) | 0.006 | 118.00 | 50 | 3 |
| PointerViewTraversal | Tree-based array (AVL) | 0.002 | 30.00 | 50 | 3 |
| BinarySearch | Tree-based array (AVL) | 0.279 | 278.90 | 1,000 | 3 |
| BinaryInsert | Tree-based array (AVL) | 0.029 | 578.00 | 50 | 3 |
| BinaryDelete | Tree-based array (AVL) | 0.026 | 512.00 | 50 | 3 |
| BinaryUpdate | Tree-based array (AVL) | 0.053 | 1,060.00 | 50 | 3 |
| AppendBuild | B+ tree-based array | 0.012 | 118.00 | 100 | 3 |
| RandomIndexRead | B+ tree-based array | 1.000 | 19.99 | 50,000 | 3 |
| SequentialEnumeration | B+ tree-based array | 0.003 | 28.00 | 100 | 3 |
| InPlaceUpdate | B+ tree-based array | 0.030 | 30.40 | 1,000 | 3 |
| RandomInsert | B+ tree-based array | 0.018 | 368.00 | 50 | 3 |
| RandomDeleteInsertedItems | B+ tree-based array | 0.017 | 340.00 | 50 | 3 |
| RandomDelete | B+ tree-based array | 0.022 | 450.00 | 50 | 3 |
| ToArrayCopy | B+ tree-based array | 0.000 | 1.00 | 100 | 3 |
| BrowseProjection | B+ tree-based array | 0.003 | 27.00 | 100 | 3 |
| PredicateCount | B+ tree-based array | 0.001 | 14.00 | 100 | 3 |
| RangeCopyAndTraversal | B+ tree-based array | 0.004 | 82.00 | 50 | 3 |
| QueryablePipeline | B+ tree-based array | 0.005 | 92.00 | 50 | 3 |
| PointerViewTraversal | B+ tree-based array | 0.002 | 36.00 | 50 | 3 |
| BinarySearch | B+ tree-based array | 0.194 | 193.90 | 1,000 | 3 |
| BinaryInsert | B+ tree-based array | 0.032 | 630.00 | 50 | 3 |
| BinaryDelete | B+ tree-based array | 0.031 | 618.00 | 50 | 3 |
| BinaryUpdate | B+ tree-based array | 0.061 | 1,222.00 | 50 | 3 |
| AppendBuild | Delegate-backed DynamicArray | 0.006 | 63.00 | 100 | 3 |
| RandomIndexRead | Delegate-backed DynamicArray | 0.188 | 3.75 | 50,000 | 3 |
| SequentialEnumeration | Delegate-backed DynamicArray | 0.005 | 48.00 | 100 | 3 |
| InPlaceUpdate | Delegate-backed DynamicArray | 0.016 | 16.30 | 1,000 | 3 |
| RandomInsert | Delegate-backed DynamicArray | 0.004 | 72.00 | 50 | 3 |
| RandomDeleteInsertedItems | Delegate-backed DynamicArray | 0.002 | 38.00 | 50 | 3 |
| RandomDelete | Delegate-backed DynamicArray | 0.002 | 30.00 | 50 | 3 |
| ToArrayCopy | Delegate-backed DynamicArray | 0.000 | 4.00 | 100 | 3 |
| BrowseProjection | Delegate-backed DynamicArray | 0.001 | 10.00 | 100 | 3 |
| PredicateCount | Delegate-backed DynamicArray | 0.004 | 38.00 | 100 | 3 |
| RangeCopyAndTraversal | Delegate-backed DynamicArray | 0.004 | 70.00 | 50 | 3 |
| QueryablePipeline | Delegate-backed DynamicArray | 0.006 | 122.00 | 50 | 3 |
| PointerViewTraversal | Delegate-backed DynamicArray | 0.001 | 20.00 | 50 | 3 |
| BinarySearch | Delegate-backed DynamicArray | 0.067 | 66.70 | 1,000 | 3 |
| BinaryInsert | Delegate-backed DynamicArray | 0.006 | 126.00 | 50 | 3 |
| BinaryDelete | Delegate-backed DynamicArray | 0.006 | 124.00 | 50 | 3 |
| BinaryUpdate | Delegate-backed DynamicArray | 0.011 | 218.00 | 50 | 3 |

### 1,000 items

| Workload | Implementation | Median (ms) | ns / operation | Operations / sample | Samples |
|---|---|---:|---:|---:|---:|
| AppendBuild | Dynamic-size array | 0.043 | 42.60 | 1,000 | 3 |
| RandomIndexRead | Dynamic-size array | 0.133 | 2.66 | 50,000 | 3 |
| SequentialEnumeration | Dynamic-size array | 0.035 | 35.40 | 1,000 | 3 |
| InPlaceUpdate | Dynamic-size array | 0.019 | 19.00 | 1,000 | 3 |
| RandomInsert | Dynamic-size array | 0.010 | 200.00 | 50 | 3 |
| RandomDeleteInsertedItems | Dynamic-size array | 0.006 | 126.00 | 50 | 3 |
| RandomDelete | Dynamic-size array | 0.006 | 112.00 | 50 | 3 |
| ToArrayCopy | Dynamic-size array | 0.000 | 0.30 | 1,000 | 3 |
| BrowseProjection | Dynamic-size array | 0.012 | 12.00 | 1,000 | 3 |
| PredicateCount | Dynamic-size array | 0.017 | 16.50 | 1,000 | 3 |
| RangeCopyAndTraversal | Dynamic-size array | 0.022 | 45.00 | 500 | 3 |
| QueryablePipeline | Dynamic-size array | 0.040 | 80.20 | 500 | 3 |
| PointerViewTraversal | Dynamic-size array | 0.012 | 24.40 | 500 | 3 |
| BinarySearch | Dynamic-size array | 0.108 | 108.10 | 1,000 | 3 |
| BinaryInsert | Dynamic-size array | 0.014 | 286.00 | 50 | 3 |
| BinaryDelete | Dynamic-size array | 0.011 | 228.00 | 50 | 3 |
| BinaryUpdate | Dynamic-size array | 0.026 | 530.00 | 50 | 3 |
| AppendBuild | Fixed-capacity array | 0.047 | 47.10 | 1,000 | 3 |
| RandomIndexRead | Fixed-capacity array | 0.123 | 2.46 | 50,000 | 3 |
| SequentialEnumeration | Fixed-capacity array | 0.038 | 38.10 | 1,000 | 3 |
| InPlaceUpdate | Fixed-capacity array | 0.019 | 19.50 | 1,000 | 3 |
| RandomInsert | Fixed-capacity array | 0.010 | 208.00 | 50 | 3 |
| RandomDeleteInsertedItems | Fixed-capacity array | 0.006 | 118.00 | 50 | 3 |
| RandomDelete | Fixed-capacity array | 0.005 | 104.00 | 50 | 3 |
| ToArrayCopy | Fixed-capacity array | 0.000 | 0.30 | 1,000 | 3 |
| BrowseProjection | Fixed-capacity array | 0.013 | 12.50 | 1,000 | 3 |
| PredicateCount | Fixed-capacity array | 0.017 | 17.40 | 1,000 | 3 |
| RangeCopyAndTraversal | Fixed-capacity array | 0.024 | 47.00 | 500 | 3 |
| QueryablePipeline | Fixed-capacity array | 0.043 | 86.00 | 500 | 3 |
| PointerViewTraversal | Fixed-capacity array | 0.013 | 25.80 | 500 | 3 |
| BinarySearch | Fixed-capacity array | 0.106 | 105.90 | 1,000 | 3 |
| BinaryInsert | Fixed-capacity array | 0.015 | 294.00 | 50 | 3 |
| BinaryDelete | Fixed-capacity array | 0.012 | 234.00 | 50 | 3 |
| BinaryUpdate | Fixed-capacity array | 0.027 | 534.00 | 50 | 3 |
| AppendBuild | Multiplier-size array (internal, reflection-created) | 0.035 | 34.70 | 1,000 | 3 |
| RandomIndexRead | Multiplier-size array (internal, reflection-created) | 0.097 | 1.94 | 50,000 | 3 |
| SequentialEnumeration | Multiplier-size array (internal, reflection-created) | 0.026 | 26.00 | 1,000 | 3 |
| InPlaceUpdate | Multiplier-size array (internal, reflection-created) | 0.014 | 14.20 | 1,000 | 3 |
| RandomInsert | Multiplier-size array (internal, reflection-created) | 0.007 | 136.00 | 50 | 3 |
| RandomDeleteInsertedItems | Multiplier-size array (internal, reflection-created) | 0.004 | 78.00 | 50 | 3 |
| RandomDelete | Multiplier-size array (internal, reflection-created) | 0.003 | 64.00 | 50 | 3 |
| ToArrayCopy | Multiplier-size array (internal, reflection-created) | 0.000 | 0.30 | 1,000 | 3 |
| BrowseProjection | Multiplier-size array (internal, reflection-created) | 0.009 | 9.00 | 1,000 | 3 |
| PredicateCount | Multiplier-size array (internal, reflection-created) | 0.013 | 13.10 | 1,000 | 3 |
| RangeCopyAndTraversal | Multiplier-size array (internal, reflection-created) | 0.020 | 39.80 | 500 | 3 |
| QueryablePipeline | Multiplier-size array (internal, reflection-created) | 0.041 | 82.40 | 500 | 3 |
| PointerViewTraversal | Multiplier-size array (internal, reflection-created) | 0.013 | 26.80 | 500 | 3 |
| BinarySearch | Multiplier-size array (internal, reflection-created) | 0.099 | 98.70 | 1,000 | 3 |
| BinaryInsert | Multiplier-size array (internal, reflection-created) | 0.013 | 264.00 | 50 | 3 |
| BinaryDelete | Multiplier-size array (internal, reflection-created) | 0.010 | 206.00 | 50 | 3 |
| BinaryUpdate | Multiplier-size array (internal, reflection-created) | 0.024 | 480.00 | 50 | 3 |
| AppendBuild | Segmented Hyper.Array | 0.078 | 78.40 | 1,000 | 3 |
| RandomIndexRead | Segmented Hyper.Array | 2.119 | 42.39 | 50,000 | 3 |
| SequentialEnumeration | Segmented Hyper.Array | 0.070 | 70.10 | 1,000 | 3 |
| InPlaceUpdate | Segmented Hyper.Array | 0.061 | 60.90 | 1,000 | 3 |
| RandomInsert | Segmented Hyper.Array | 0.010 | 206.00 | 50 | 3 |
| RandomDeleteInsertedItems | Segmented Hyper.Array | 0.014 | 284.00 | 50 | 3 |
| RandomDelete | Segmented Hyper.Array | 0.011 | 214.00 | 50 | 3 |
| ToArrayCopy | Segmented Hyper.Array | 0.053 | 52.80 | 1,000 | 3 |
| BrowseProjection | Segmented Hyper.Array | 0.052 | 51.60 | 1,000 | 3 |
| PredicateCount | Segmented Hyper.Array | 0.062 | 61.60 | 1,000 | 3 |
| RangeCopyAndTraversal | Segmented Hyper.Array | 0.086 | 171.60 | 500 | 3 |
| QueryablePipeline | Segmented Hyper.Array | 0.107 | 213.60 | 500 | 3 |
| PointerViewTraversal | Segmented Hyper.Array | 0.030 | 59.40 | 500 | 3 |
| BinarySearch | Segmented Hyper.Array | 0.523 | 522.90 | 1,000 | 3 |
| BinaryInsert | Segmented Hyper.Array | 0.039 | 782.00 | 50 | 3 |
| BinaryDelete | Segmented Hyper.Array | 0.042 | 832.00 | 50 | 3 |
| BinaryUpdate | Segmented Hyper.Array | 0.074 | 1,490.00 | 50 | 3 |
| AppendBuild | ArrayHuge (segmented preset) | 0.117 | 116.80 | 1,000 | 3 |
| RandomIndexRead | ArrayHuge (segmented preset) | 3.700 | 74.00 | 50,000 | 3 |
| SequentialEnumeration | ArrayHuge (segmented preset) | 0.124 | 124.30 | 1,000 | 3 |
| InPlaceUpdate | ArrayHuge (segmented preset) | 0.104 | 104.50 | 1,000 | 3 |
| RandomInsert | ArrayHuge (segmented preset) | 0.013 | 262.00 | 50 | 3 |
| RandomDeleteInsertedItems | ArrayHuge (segmented preset) | 0.046 | 926.00 | 50 | 3 |
| RandomDelete | ArrayHuge (segmented preset) | 0.015 | 298.00 | 50 | 3 |
| ToArrayCopy | ArrayHuge (segmented preset) | 0.090 | 89.80 | 1,000 | 3 |
| BrowseProjection | ArrayHuge (segmented preset) | 0.092 | 92.20 | 1,000 | 3 |
| PredicateCount | ArrayHuge (segmented preset) | 0.097 | 97.00 | 1,000 | 3 |
| RangeCopyAndTraversal | ArrayHuge (segmented preset) | 0.115 | 230.00 | 500 | 3 |
| QueryablePipeline | ArrayHuge (segmented preset) | 0.114 | 228.60 | 500 | 3 |
| PointerViewTraversal | ArrayHuge (segmented preset) | 0.048 | 95.40 | 500 | 3 |
| BinarySearch | ArrayHuge (segmented preset) | 0.634 | 633.80 | 1,000 | 3 |
| BinaryInsert | ArrayHuge (segmented preset) | 0.043 | 854.00 | 50 | 3 |
| BinaryDelete | ArrayHuge (segmented preset) | 0.048 | 962.00 | 50 | 3 |
| BinaryUpdate | ArrayHuge (segmented preset) | 0.093 | 1,854.00 | 50 | 3 |
| AppendBuild | Tree-based array (AVL) | 0.712 | 711.60 | 1,000 | 3 |
| RandomIndexRead | Tree-based array (AVL) | 0.171 | 3.41 | 50,000 | 3 |
| SequentialEnumeration | Tree-based array (AVL) | 0.029 | 29.00 | 1,000 | 3 |
| InPlaceUpdate | Tree-based array (AVL) | 0.233 | 233.40 | 1,000 | 3 |
| RandomInsert | Tree-based array (AVL) | 0.036 | 728.00 | 50 | 3 |
| RandomDeleteInsertedItems | Tree-based array (AVL) | 0.031 | 624.00 | 50 | 3 |
| RandomDelete | Tree-based array (AVL) | 0.033 | 658.00 | 50 | 3 |
| ToArrayCopy | Tree-based array (AVL) | 0.012 | 12.00 | 1,000 | 3 |
| BrowseProjection | Tree-based array (AVL) | 0.020 | 19.70 | 1,000 | 3 |
| PredicateCount | Tree-based array (AVL) | 0.020 | 20.10 | 1,000 | 3 |
| RangeCopyAndTraversal | Tree-based array (AVL) | 0.297 | 593.40 | 500 | 3 |
| QueryablePipeline | Tree-based array (AVL) | 0.035 | 70.20 | 500 | 3 |
| PointerViewTraversal | Tree-based array (AVL) | 0.015 | 29.20 | 500 | 3 |
| BinarySearch | Tree-based array (AVL) | 0.366 | 366.50 | 1,000 | 3 |
| BinaryInsert | Tree-based array (AVL) | 0.038 | 764.00 | 50 | 3 |
| BinaryDelete | Tree-based array (AVL) | 0.034 | 686.00 | 50 | 3 |
| BinaryUpdate | Tree-based array (AVL) | 0.076 | 1,514.00 | 50 | 3 |
| AppendBuild | B+ tree-based array | 0.116 | 116.40 | 1,000 | 3 |
| RandomIndexRead | B+ tree-based array | 1.037 | 20.73 | 50,000 | 3 |
| SequentialEnumeration | B+ tree-based array | 0.027 | 27.00 | 1,000 | 3 |
| InPlaceUpdate | B+ tree-based array | 0.032 | 31.80 | 1,000 | 3 |
| RandomInsert | B+ tree-based array | 0.031 | 612.00 | 50 | 3 |
| RandomDeleteInsertedItems | B+ tree-based array | 0.030 | 608.00 | 50 | 3 |
| RandomDelete | B+ tree-based array | 0.064 | 1,270.00 | 50 | 3 |
| ToArrayCopy | B+ tree-based array | 0.002 | 1.50 | 1,000 | 3 |
| BrowseProjection | B+ tree-based array | 0.026 | 25.60 | 1,000 | 3 |
| PredicateCount | B+ tree-based array | 0.016 | 15.70 | 1,000 | 3 |
| RangeCopyAndTraversal | B+ tree-based array | 0.025 | 50.80 | 500 | 3 |
| QueryablePipeline | B+ tree-based array | 0.030 | 60.00 | 500 | 3 |
| PointerViewTraversal | B+ tree-based array | 0.016 | 31.60 | 500 | 3 |
| BinarySearch | B+ tree-based array | 0.401 | 401.10 | 1,000 | 3 |
| BinaryInsert | B+ tree-based array | 0.068 | 1,356.00 | 50 | 3 |
| BinaryDelete | B+ tree-based array | 0.066 | 1,328.00 | 50 | 3 |
| BinaryUpdate | B+ tree-based array | 0.139 | 2,778.00 | 50 | 3 |
| AppendBuild | Delegate-backed DynamicArray | 0.030 | 30.50 | 1,000 | 3 |
| RandomIndexRead | Delegate-backed DynamicArray | 0.187 | 3.74 | 50,000 | 3 |
| SequentialEnumeration | Delegate-backed DynamicArray | 0.045 | 45.20 | 1,000 | 3 |
| InPlaceUpdate | Delegate-backed DynamicArray | 0.017 | 16.50 | 1,000 | 3 |
| RandomInsert | Delegate-backed DynamicArray | 0.004 | 76.00 | 50 | 3 |
| RandomDeleteInsertedItems | Delegate-backed DynamicArray | 0.003 | 52.00 | 50 | 3 |
| RandomDelete | Delegate-backed DynamicArray | 0.002 | 44.00 | 50 | 3 |
| ToArrayCopy | Delegate-backed DynamicArray | 0.009 | 9.00 | 1,000 | 3 |
| BrowseProjection | Delegate-backed DynamicArray | 0.013 | 12.50 | 1,000 | 3 |
| PredicateCount | Delegate-backed DynamicArray | 0.035 | 35.10 | 1,000 | 3 |
| RangeCopyAndTraversal | Delegate-backed DynamicArray | 0.037 | 73.80 | 500 | 3 |
| QueryablePipeline | Delegate-backed DynamicArray | 0.054 | 107.80 | 500 | 3 |
| PointerViewTraversal | Delegate-backed DynamicArray | 0.013 | 25.80 | 500 | 3 |
| BinarySearch | Delegate-backed DynamicArray | 0.076 | 76.50 | 1,000 | 3 |
| BinaryInsert | Delegate-backed DynamicArray | 0.008 | 166.00 | 50 | 3 |
| BinaryDelete | Delegate-backed DynamicArray | 0.008 | 156.00 | 50 | 3 |
| BinaryUpdate | Delegate-backed DynamicArray | 0.016 | 316.00 | 50 | 3 |

### 10,000 items

| Workload | Implementation | Median (ms) | ns / operation | Operations / sample | Samples |
|---|---|---:|---:|---:|---:|
| AppendBuild | Dynamic-size array | 0.040 | 4.03 | 10,000 | 3 |
| RandomIndexRead | Dynamic-size array | 0.133 | 2.67 | 50,000 | 3 |
| SequentialEnumeration | Dynamic-size array | 0.064 | 6.39 | 10,000 | 3 |
| InPlaceUpdate | Dynamic-size array | 0.019 | 19.50 | 1,000 | 3 |
| RandomInsert | Dynamic-size array | 0.068 | 682.00 | 100 | 3 |
| RandomDeleteInsertedItems | Dynamic-size array | 0.044 | 437.00 | 100 | 3 |
| RandomDelete | Dynamic-size array | 0.036 | 358.00 | 100 | 3 |
| ToArrayCopy | Dynamic-size array | 0.018 | 1.82 | 10,000 | 3 |
| BrowseProjection | Dynamic-size array | 0.098 | 9.75 | 10,000 | 3 |
| PredicateCount | Dynamic-size array | 0.165 | 16.49 | 10,000 | 3 |
| RangeCopyAndTraversal | Dynamic-size array | 0.074 | 14.74 | 5,000 | 3 |
| QueryablePipeline | Dynamic-size array | 0.171 | 34.12 | 5,000 | 3 |
| PointerViewTraversal | Dynamic-size array | 0.071 | 14.28 | 5,000 | 3 |
| BinarySearch | Dynamic-size array | 0.104 | 103.80 | 1,000 | 3 |
| BinaryInsert | Dynamic-size array | 0.057 | 569.00 | 100 | 3 |
| BinaryDelete | Dynamic-size array | 0.037 | 369.00 | 100 | 3 |
| BinaryUpdate | Dynamic-size array | 0.093 | 930.00 | 100 | 3 |
| AppendBuild | Fixed-capacity array | 0.062 | 6.16 | 10,000 | 3 |
| RandomIndexRead | Fixed-capacity array | 0.107 | 2.15 | 50,000 | 3 |
| SequentialEnumeration | Fixed-capacity array | 0.052 | 5.16 | 10,000 | 3 |
| InPlaceUpdate | Fixed-capacity array | 0.016 | 16.00 | 1,000 | 3 |
| RandomInsert | Fixed-capacity array | 0.061 | 614.00 | 100 | 3 |
| RandomDeleteInsertedItems | Fixed-capacity array | 0.038 | 379.00 | 100 | 3 |
| RandomDelete | Fixed-capacity array | 0.032 | 321.00 | 100 | 3 |
| ToArrayCopy | Fixed-capacity array | 0.018 | 1.82 | 10,000 | 3 |
| BrowseProjection | Fixed-capacity array | 0.103 | 10.31 | 10,000 | 3 |
| PredicateCount | Fixed-capacity array | 0.170 | 17.01 | 10,000 | 3 |
| RangeCopyAndTraversal | Fixed-capacity array | 0.057 | 11.36 | 5,000 | 3 |
| QueryablePipeline | Fixed-capacity array | 0.147 | 29.48 | 5,000 | 3 |
| PointerViewTraversal | Fixed-capacity array | 0.072 | 14.38 | 5,000 | 3 |
| BinarySearch | Fixed-capacity array | 0.090 | 89.90 | 1,000 | 3 |
| BinaryInsert | Fixed-capacity array | 0.064 | 635.00 | 100 | 3 |
| BinaryDelete | Fixed-capacity array | 0.044 | 442.00 | 100 | 3 |
| BinaryUpdate | Fixed-capacity array | 0.091 | 907.00 | 100 | 3 |
| AppendBuild | Multiplier-size array (internal, reflection-created) | 0.053 | 5.32 | 10,000 | 3 |
| RandomIndexRead | Multiplier-size array (internal, reflection-created) | 0.097 | 1.94 | 50,000 | 3 |
| SequentialEnumeration | Multiplier-size array (internal, reflection-created) | 0.053 | 5.32 | 10,000 | 3 |
| InPlaceUpdate | Multiplier-size array (internal, reflection-created) | 0.015 | 14.60 | 1,000 | 3 |
| RandomInsert | Multiplier-size array (internal, reflection-created) | 0.053 | 527.00 | 100 | 3 |
| RandomDeleteInsertedItems | Multiplier-size array (internal, reflection-created) | 0.027 | 273.00 | 100 | 3 |
| RandomDelete | Multiplier-size array (internal, reflection-created) | 0.023 | 230.00 | 100 | 3 |
| ToArrayCopy | Multiplier-size array (internal, reflection-created) | 0.017 | 1.68 | 10,000 | 3 |
| BrowseProjection | Multiplier-size array (internal, reflection-created) | 0.076 | 7.63 | 10,000 | 3 |
| PredicateCount | Multiplier-size array (internal, reflection-created) | 0.124 | 12.36 | 10,000 | 3 |
| RangeCopyAndTraversal | Multiplier-size array (internal, reflection-created) | 0.062 | 12.50 | 5,000 | 3 |
| QueryablePipeline | Multiplier-size array (internal, reflection-created) | 0.146 | 29.22 | 5,000 | 3 |
| PointerViewTraversal | Multiplier-size array (internal, reflection-created) | 0.072 | 14.32 | 5,000 | 3 |
| BinarySearch | Multiplier-size array (internal, reflection-created) | 0.094 | 93.70 | 1,000 | 3 |
| BinaryInsert | Multiplier-size array (internal, reflection-created) | 0.056 | 564.00 | 100 | 3 |
| BinaryDelete | Multiplier-size array (internal, reflection-created) | 0.036 | 362.00 | 100 | 3 |
| BinaryUpdate | Multiplier-size array (internal, reflection-created) | 0.092 | 925.00 | 100 | 3 |
| AppendBuild | Segmented Hyper.Array | 0.763 | 76.30 | 10,000 | 3 |
| RandomIndexRead | Segmented Hyper.Array | 3.935 | 78.70 | 50,000 | 3 |
| SequentialEnumeration | Segmented Hyper.Array | 1.253 | 125.29 | 10,000 | 3 |
| InPlaceUpdate | Segmented Hyper.Array | 0.141 | 141.00 | 1,000 | 3 |
| RandomInsert | Segmented Hyper.Array | 0.032 | 322.00 | 100 | 3 |
| RandomDeleteInsertedItems | Segmented Hyper.Array | 0.069 | 686.00 | 100 | 3 |
| RandomDelete | Segmented Hyper.Array | 0.068 | 679.00 | 100 | 3 |
| ToArrayCopy | Segmented Hyper.Array | 0.730 | 73.04 | 10,000 | 3 |
| BrowseProjection | Segmented Hyper.Array | 0.783 | 78.27 | 10,000 | 3 |
| PredicateCount | Segmented Hyper.Array | 0.741 | 74.06 | 10,000 | 3 |
| RangeCopyAndTraversal | Segmented Hyper.Array | 0.466 | 93.20 | 5,000 | 3 |
| QueryablePipeline | Segmented Hyper.Array | 0.752 | 150.40 | 5,000 | 3 |
| PointerViewTraversal | Segmented Hyper.Array | 0.383 | 76.50 | 5,000 | 3 |
| BinarySearch | Segmented Hyper.Array | 0.898 | 898.30 | 1,000 | 3 |
| BinaryInsert | Segmented Hyper.Array | 0.126 | 1,261.00 | 100 | 3 |
| BinaryDelete | Segmented Hyper.Array | 0.168 | 1,677.00 | 100 | 3 |
| BinaryUpdate | Segmented Hyper.Array | 0.280 | 2,798.00 | 100 | 3 |
| AppendBuild | ArrayHuge (segmented preset) | 1.101 | 110.07 | 10,000 | 3 |
| RandomIndexRead | ArrayHuge (segmented preset) | 5.761 | 115.22 | 50,000 | 3 |
| SequentialEnumeration | ArrayHuge (segmented preset) | 0.767 | 76.74 | 10,000 | 3 |
| InPlaceUpdate | ArrayHuge (segmented preset) | 0.098 | 98.30 | 1,000 | 3 |
| RandomInsert | ArrayHuge (segmented preset) | 0.036 | 358.00 | 100 | 3 |
| RandomDeleteInsertedItems | ArrayHuge (segmented preset) | 0.075 | 751.00 | 100 | 3 |
| RandomDelete | ArrayHuge (segmented preset) | 0.076 | 762.00 | 100 | 3 |
| ToArrayCopy | ArrayHuge (segmented preset) | 0.766 | 76.65 | 10,000 | 3 |
| BrowseProjection | ArrayHuge (segmented preset) | 0.820 | 82.01 | 10,000 | 3 |
| PredicateCount | ArrayHuge (segmented preset) | 0.898 | 89.76 | 10,000 | 3 |
| RangeCopyAndTraversal | ArrayHuge (segmented preset) | 0.680 | 135.92 | 5,000 | 3 |
| QueryablePipeline | ArrayHuge (segmented preset) | 0.931 | 186.20 | 5,000 | 3 |
| PointerViewTraversal | ArrayHuge (segmented preset) | 0.469 | 93.88 | 5,000 | 3 |
| BinarySearch | ArrayHuge (segmented preset) | 1.150 | 1,149.60 | 1,000 | 3 |
| BinaryInsert | ArrayHuge (segmented preset) | 0.158 | 1,584.00 | 100 | 3 |
| BinaryDelete | ArrayHuge (segmented preset) | 0.206 | 2,062.00 | 100 | 3 |
| BinaryUpdate | ArrayHuge (segmented preset) | 0.354 | 3,542.00 | 100 | 3 |
| AppendBuild | Tree-based array (AVL) | 7.869 | 786.87 | 10,000 | 3 |
| RandomIndexRead | Tree-based array (AVL) | 0.248 | 4.97 | 50,000 | 3 |
| SequentialEnumeration | Tree-based array (AVL) | 0.081 | 8.12 | 10,000 | 3 |
| InPlaceUpdate | Tree-based array (AVL) | 0.316 | 316.20 | 1,000 | 3 |
| RandomInsert | Tree-based array (AVL) | 0.096 | 958.00 | 100 | 3 |
| RandomDeleteInsertedItems | Tree-based array (AVL) | 0.088 | 879.00 | 100 | 3 |
| RandomDelete | Tree-based array (AVL) | 0.103 | 1,028.00 | 100 | 3 |
| ToArrayCopy | Tree-based array (AVL) | 0.102 | 10.19 | 10,000 | 3 |
| BrowseProjection | Tree-based array (AVL) | 0.133 | 13.31 | 10,000 | 3 |
| PredicateCount | Tree-based array (AVL) | 0.167 | 16.67 | 10,000 | 3 |
| RangeCopyAndTraversal | Tree-based array (AVL) | 3.662 | 732.32 | 5,000 | 3 |
| QueryablePipeline | Tree-based array (AVL) | 0.190 | 38.02 | 5,000 | 3 |
| PointerViewTraversal | Tree-based array (AVL) | 0.108 | 21.60 | 5,000 | 3 |
| BinarySearch | Tree-based array (AVL) | 0.506 | 506.40 | 1,000 | 3 |
| BinaryInsert | Tree-based array (AVL) | 0.102 | 1,018.00 | 100 | 3 |
| BinaryDelete | Tree-based array (AVL) | 0.103 | 1,030.00 | 100 | 3 |
| BinaryUpdate | Tree-based array (AVL) | 0.249 | 2,488.00 | 100 | 3 |
| AppendBuild | B+ tree-based array | 1.060 | 106.03 | 10,000 | 3 |
| RandomIndexRead | B+ tree-based array | 1.276 | 25.52 | 50,000 | 3 |
| SequentialEnumeration | B+ tree-based array | 0.058 | 5.79 | 10,000 | 3 |
| InPlaceUpdate | B+ tree-based array | 0.035 | 35.00 | 1,000 | 3 |
| RandomInsert | B+ tree-based array | 0.076 | 765.00 | 100 | 3 |
| RandomDeleteInsertedItems | B+ tree-based array | 0.074 | 740.00 | 100 | 3 |
| RandomDelete | B+ tree-based array | 0.085 | 854.00 | 100 | 3 |
| ToArrayCopy | B+ tree-based array | 0.015 | 1.48 | 10,000 | 3 |
| BrowseProjection | B+ tree-based array | 0.247 | 24.71 | 10,000 | 3 |
| PredicateCount | B+ tree-based array | 0.147 | 14.74 | 10,000 | 3 |
| RangeCopyAndTraversal | B+ tree-based array | 0.137 | 27.44 | 5,000 | 3 |
| QueryablePipeline | B+ tree-based array | 0.159 | 31.84 | 5,000 | 3 |
| PointerViewTraversal | B+ tree-based array | 0.151 | 30.30 | 5,000 | 3 |
| BinarySearch | B+ tree-based array | 0.457 | 457.40 | 1,000 | 3 |
| BinaryInsert | B+ tree-based array | 0.124 | 1,238.00 | 100 | 3 |
| BinaryDelete | B+ tree-based array | 0.120 | 1,197.00 | 100 | 3 |
| BinaryUpdate | B+ tree-based array | 0.281 | 2,807.00 | 100 | 3 |
| AppendBuild | Delegate-backed DynamicArray | 0.136 | 13.58 | 10,000 | 3 |
| RandomIndexRead | Delegate-backed DynamicArray | 0.208 | 4.15 | 50,000 | 3 |
| SequentialEnumeration | Delegate-backed DynamicArray | 0.099 | 9.92 | 10,000 | 3 |
| InPlaceUpdate | Delegate-backed DynamicArray | 0.017 | 16.50 | 1,000 | 3 |
| RandomInsert | Delegate-backed DynamicArray | 0.045 | 454.00 | 100 | 3 |
| RandomDeleteInsertedItems | Delegate-backed DynamicArray | 0.026 | 257.00 | 100 | 3 |
| RandomDelete | Delegate-backed DynamicArray | 0.021 | 212.00 | 100 | 3 |
| ToArrayCopy | Delegate-backed DynamicArray | 0.046 | 4.62 | 10,000 | 3 |
| BrowseProjection | Delegate-backed DynamicArray | 0.084 | 8.43 | 10,000 | 3 |
| PredicateCount | Delegate-backed DynamicArray | 0.349 | 34.92 | 10,000 | 3 |
| RangeCopyAndTraversal | Delegate-backed DynamicArray | 0.172 | 34.30 | 5,000 | 3 |
| QueryablePipeline | Delegate-backed DynamicArray | 0.333 | 66.56 | 5,000 | 3 |
| PointerViewTraversal | Delegate-backed DynamicArray | 0.075 | 15.08 | 5,000 | 3 |
| BinarySearch | Delegate-backed DynamicArray | 0.105 | 105.20 | 1,000 | 3 |
| BinaryInsert | Delegate-backed DynamicArray | 0.053 | 535.00 | 100 | 3 |
| BinaryDelete | Delegate-backed DynamicArray | 0.037 | 368.00 | 100 | 3 |
| BinaryUpdate | Delegate-backed DynamicArray | 0.091 | 906.00 | 100 | 3 |

### 100,000 items

| Workload | Implementation | Median (ms) | ns / operation | Operations / sample | Samples |
|---|---|---:|---:|---:|---:|
| AppendBuild | Dynamic-size array | 0.499 | 4.99 | 100,000 | 3 |
| RandomIndexRead | Dynamic-size array | 0.497 | 2.48 | 200,000 | 3 |
| SequentialEnumeration | Dynamic-size array | 0.224 | 2.24 | 100,000 | 3 |
| InPlaceUpdate | Dynamic-size array | 0.054 | 5.45 | 10,000 | 3 |
| RandomInsert | Dynamic-size array | 2.420 | 4,839.20 | 500 | 3 |
| RandomDeleteInsertedItems | Dynamic-size array | 1.508 | 3,015.00 | 500 | 3 |
| RandomDelete | Dynamic-size array | 1.514 | 3,027.00 | 500 | 3 |
| ToArrayCopy | Dynamic-size array | 0.096 | 0.96 | 100,000 | 3 |
| BrowseProjection | Dynamic-size array | 0.975 | 9.75 | 100,000 | 3 |
| PredicateCount | Dynamic-size array | 1.476 | 14.76 | 100,000 | 3 |
| RangeCopyAndTraversal | Dynamic-size array | 0.169 | 3.38 | 50,000 | 3 |
| QueryablePipeline | Dynamic-size array | 1.525 | 30.49 | 50,000 | 3 |
| PointerViewTraversal | Dynamic-size array | 0.889 | 17.77 | 50,000 | 3 |
| BinarySearch | Dynamic-size array | 2.316 | 231.62 | 10,000 | 3 |
| BinaryInsert | Dynamic-size array | 2.430 | 4,860.40 | 500 | 3 |
| BinaryDelete | Dynamic-size array | 1.581 | 3,162.20 | 500 | 3 |
| BinaryUpdate | Dynamic-size array | 4.012 | 8,023.60 | 500 | 3 |
| AppendBuild | Fixed-capacity array | 0.504 | 5.04 | 100,000 | 3 |
| RandomIndexRead | Fixed-capacity array | 0.522 | 2.61 | 200,000 | 3 |
| SequentialEnumeration | Fixed-capacity array | 0.218 | 2.18 | 100,000 | 3 |
| InPlaceUpdate | Fixed-capacity array | 0.053 | 5.28 | 10,000 | 3 |
| RandomInsert | Fixed-capacity array | 2.291 | 4,582.00 | 500 | 3 |
| RandomDeleteInsertedItems | Fixed-capacity array | 1.470 | 2,939.60 | 500 | 3 |
| RandomDelete | Fixed-capacity array | 1.456 | 2,911.00 | 500 | 3 |
| ToArrayCopy | Fixed-capacity array | 0.104 | 1.04 | 100,000 | 3 |
| BrowseProjection | Fixed-capacity array | 0.564 | 5.64 | 100,000 | 3 |
| PredicateCount | Fixed-capacity array | 1.013 | 10.13 | 100,000 | 3 |
| RangeCopyAndTraversal | Fixed-capacity array | 0.108 | 2.16 | 50,000 | 3 |
| QueryablePipeline | Fixed-capacity array | 0.980 | 19.60 | 50,000 | 3 |
| PointerViewTraversal | Fixed-capacity array | 0.620 | 12.40 | 50,000 | 3 |
| BinarySearch | Fixed-capacity array | 2.135 | 213.51 | 10,000 | 3 |
| BinaryInsert | Fixed-capacity array | 2.470 | 4,940.60 | 500 | 3 |
| BinaryDelete | Fixed-capacity array | 1.552 | 3,104.80 | 500 | 3 |
| BinaryUpdate | Fixed-capacity array | 4.016 | 8,031.00 | 500 | 3 |
| AppendBuild | Multiplier-size array (internal, reflection-created) | 0.439 | 4.39 | 100,000 | 3 |
| RandomIndexRead | Multiplier-size array (internal, reflection-created) | 0.360 | 1.80 | 200,000 | 3 |
| SequentialEnumeration | Multiplier-size array (internal, reflection-created) | 0.239 | 2.39 | 100,000 | 3 |
| InPlaceUpdate | Multiplier-size array (internal, reflection-created) | 0.044 | 4.45 | 10,000 | 3 |
| RandomInsert | Multiplier-size array (internal, reflection-created) | 1.769 | 3,538.80 | 500 | 3 |
| RandomDeleteInsertedItems | Multiplier-size array (internal, reflection-created) | 0.968 | 1,935.40 | 500 | 3 |
| RandomDelete | Multiplier-size array (internal, reflection-created) | 0.955 | 1,909.60 | 500 | 3 |
| ToArrayCopy | Multiplier-size array (internal, reflection-created) | 0.025 | 0.25 | 100,000 | 3 |
| BrowseProjection | Multiplier-size array (internal, reflection-created) | 0.670 | 6.70 | 100,000 | 3 |
| PredicateCount | Multiplier-size array (internal, reflection-created) | 1.054 | 10.54 | 100,000 | 3 |
| RangeCopyAndTraversal | Multiplier-size array (internal, reflection-created) | 0.122 | 2.44 | 50,000 | 3 |
| QueryablePipeline | Multiplier-size array (internal, reflection-created) | 0.940 | 18.79 | 50,000 | 3 |
| PointerViewTraversal | Multiplier-size array (internal, reflection-created) | 0.639 | 12.78 | 50,000 | 3 |
| BinarySearch | Multiplier-size array (internal, reflection-created) | 1.561 | 156.07 | 10,000 | 3 |
| BinaryInsert | Multiplier-size array (internal, reflection-created) | 1.846 | 3,691.20 | 500 | 3 |
| BinaryDelete | Multiplier-size array (internal, reflection-created) | 1.045 | 2,090.60 | 500 | 3 |
| BinaryUpdate | Multiplier-size array (internal, reflection-created) | 2.884 | 5,768.40 | 500 | 3 |
| AppendBuild | Segmented Hyper.Array | 9.693 | 96.93 | 100,000 | 3 |
| RandomIndexRead | Segmented Hyper.Array | 21.472 | 107.36 | 200,000 | 3 |
| SequentialEnumeration | Segmented Hyper.Array | 8.151 | 81.51 | 100,000 | 3 |
| InPlaceUpdate | Segmented Hyper.Array | 1.101 | 110.14 | 10,000 | 3 |
| RandomInsert | Segmented Hyper.Array | 0.507 | 1,015.00 | 500 | 3 |
| RandomDeleteInsertedItems | Segmented Hyper.Array | 2.090 | 4,179.00 | 500 | 3 |
| RandomDelete | Segmented Hyper.Array | 2.133 | 4,265.60 | 500 | 3 |
| ToArrayCopy | Segmented Hyper.Array | 8.143 | 81.43 | 100,000 | 3 |
| BrowseProjection | Segmented Hyper.Array | 8.958 | 89.58 | 100,000 | 3 |
| PredicateCount | Segmented Hyper.Array | 9.195 | 91.95 | 100,000 | 3 |
| RangeCopyAndTraversal | Segmented Hyper.Array | 6.156 | 123.12 | 50,000 | 3 |
| QueryablePipeline | Segmented Hyper.Array | 9.149 | 182.97 | 50,000 | 3 |
| PointerViewTraversal | Segmented Hyper.Array | 4.516 | 90.32 | 50,000 | 3 |
| BinarySearch | Segmented Hyper.Array | 15.603 | 1,560.27 | 10,000 | 3 |
| BinaryInsert | Segmented Hyper.Array | 1.403 | 2,805.60 | 500 | 3 |
| BinaryDelete | Segmented Hyper.Array | 3.059 | 6,118.40 | 500 | 3 |
| BinaryUpdate | Segmented Hyper.Array | 4.456 | 8,911.60 | 500 | 3 |
| AppendBuild | ArrayHuge (segmented preset) | 12.361 | 123.61 | 100,000 | 3 |
| RandomIndexRead | ArrayHuge (segmented preset) | 25.727 | 128.64 | 200,000 | 3 |
| SequentialEnumeration | ArrayHuge (segmented preset) | 9.809 | 98.09 | 100,000 | 3 |
| InPlaceUpdate | ArrayHuge (segmented preset) | 1.270 | 127.02 | 10,000 | 3 |
| RandomInsert | ArrayHuge (segmented preset) | 0.309 | 617.80 | 500 | 3 |
| RandomDeleteInsertedItems | ArrayHuge (segmented preset) | 0.784 | 1,568.40 | 500 | 3 |
| RandomDelete | ArrayHuge (segmented preset) | 0.824 | 1,648.80 | 500 | 3 |
| ToArrayCopy | ArrayHuge (segmented preset) | 10.354 | 103.54 | 100,000 | 3 |
| BrowseProjection | ArrayHuge (segmented preset) | 10.401 | 104.01 | 100,000 | 3 |
| PredicateCount | ArrayHuge (segmented preset) | 11.231 | 112.31 | 100,000 | 3 |
| RangeCopyAndTraversal | ArrayHuge (segmented preset) | 6.913 | 138.27 | 50,000 | 3 |
| QueryablePipeline | ArrayHuge (segmented preset) | 11.488 | 229.75 | 50,000 | 3 |
| PointerViewTraversal | ArrayHuge (segmented preset) | 5.674 | 113.48 | 50,000 | 3 |
| BinarySearch | ArrayHuge (segmented preset) | 19.722 | 1,972.16 | 10,000 | 3 |
| BinaryInsert | ArrayHuge (segmented preset) | 1.421 | 2,843.00 | 500 | 3 |
| BinaryDelete | ArrayHuge (segmented preset) | 1.987 | 3,974.00 | 500 | 3 |
| BinaryUpdate | ArrayHuge (segmented preset) | 3.446 | 6,892.00 | 500 | 3 |
| AppendBuild | Tree-based array (AVL) | 91.395 | 913.95 | 100,000 | 3 |
| RandomIndexRead | Tree-based array (AVL) | 1.738 | 8.69 | 200,000 | 3 |
| SequentialEnumeration | Tree-based array (AVL) | 0.439 | 4.39 | 100,000 | 3 |
| InPlaceUpdate | Tree-based array (AVL) | 4.300 | 430.03 | 10,000 | 3 |
| RandomInsert | Tree-based array (AVL) | 0.713 | 1,426.20 | 500 | 3 |
| RandomDeleteInsertedItems | Tree-based array (AVL) | 0.647 | 1,293.40 | 500 | 3 |
| RandomDelete | Tree-based array (AVL) | 1.197 | 2,394.60 | 500 | 3 |
| ToArrayCopy | Tree-based array (AVL) | 0.976 | 9.76 | 100,000 | 3 |
| BrowseProjection | Tree-based array (AVL) | 1.424 | 14.24 | 100,000 | 3 |
| PredicateCount | Tree-based array (AVL) | 1.567 | 15.67 | 100,000 | 3 |
| RangeCopyAndTraversal | Tree-based array (AVL) | 41.898 | 837.95 | 50,000 | 3 |
| QueryablePipeline | Tree-based array (AVL) | 1.549 | 30.99 | 50,000 | 3 |
| PointerViewTraversal | Tree-based array (AVL) | 0.996 | 19.92 | 50,000 | 3 |
| BinarySearch | Tree-based array (AVL) | 6.133 | 613.27 | 10,000 | 3 |
| BinaryInsert | Tree-based array (AVL) | 0.585 | 1,169.60 | 500 | 3 |
| BinaryDelete | Tree-based array (AVL) | 0.622 | 1,244.00 | 500 | 3 |
| BinaryUpdate | Tree-based array (AVL) | 1.377 | 2,753.40 | 500 | 3 |
| AppendBuild | B+ tree-based array | 9.552 | 95.52 | 100,000 | 3 |
| RandomIndexRead | B+ tree-based array | 15.318 | 76.59 | 200,000 | 3 |
| SequentialEnumeration | B+ tree-based array | 0.271 | 2.71 | 100,000 | 3 |
| InPlaceUpdate | B+ tree-based array | 0.401 | 40.06 | 10,000 | 3 |
| RandomInsert | B+ tree-based array | 0.435 | 870.40 | 500 | 3 |
| RandomDeleteInsertedItems | B+ tree-based array | 0.438 | 875.60 | 500 | 3 |
| RandomDelete | B+ tree-based array | 0.542 | 1,085.00 | 500 | 3 |
| ToArrayCopy | B+ tree-based array | 0.134 | 1.33 | 100,000 | 3 |
| BrowseProjection | B+ tree-based array | 2.443 | 24.43 | 100,000 | 3 |
| PredicateCount | B+ tree-based array | 1.379 | 13.79 | 100,000 | 3 |
| RangeCopyAndTraversal | B+ tree-based array | 0.717 | 14.33 | 50,000 | 3 |
| QueryablePipeline | B+ tree-based array | 1.262 | 25.25 | 50,000 | 3 |
| PointerViewTraversal | B+ tree-based array | 1.440 | 28.79 | 50,000 | 3 |
| BinarySearch | B+ tree-based array | 4.815 | 481.50 | 10,000 | 3 |
| BinaryInsert | B+ tree-based array | 0.722 | 1,444.40 | 500 | 3 |
| BinaryDelete | B+ tree-based array | 0.694 | 1,388.60 | 500 | 3 |
| BinaryUpdate | B+ tree-based array | 1.557 | 3,113.40 | 500 | 3 |
| AppendBuild | Delegate-backed DynamicArray | 1.335 | 13.35 | 100,000 | 3 |
| RandomIndexRead | Delegate-backed DynamicArray | 0.822 | 4.11 | 200,000 | 3 |
| SequentialEnumeration | Delegate-backed DynamicArray | 0.511 | 5.11 | 100,000 | 3 |
| InPlaceUpdate | Delegate-backed DynamicArray | 0.068 | 6.76 | 10,000 | 3 |
| RandomInsert | Delegate-backed DynamicArray | 1.725 | 3,449.60 | 500 | 3 |
| RandomDeleteInsertedItems | Delegate-backed DynamicArray | 0.962 | 1,924.60 | 500 | 3 |
| RandomDelete | Delegate-backed DynamicArray | 0.972 | 1,944.00 | 500 | 3 |
| ToArrayCopy | Delegate-backed DynamicArray | 0.474 | 4.75 | 100,000 | 3 |
| BrowseProjection | Delegate-backed DynamicArray | 0.788 | 7.88 | 100,000 | 3 |
| PredicateCount | Delegate-backed DynamicArray | 3.269 | 32.69 | 100,000 | 3 |
| RangeCopyAndTraversal | Delegate-backed DynamicArray | 1.257 | 25.13 | 50,000 | 3 |
| QueryablePipeline | Delegate-backed DynamicArray | 2.700 | 53.99 | 50,000 | 3 |
| PointerViewTraversal | Delegate-backed DynamicArray | 0.662 | 13.24 | 50,000 | 3 |
| BinarySearch | Delegate-backed DynamicArray | 1.925 | 192.48 | 10,000 | 3 |
| BinaryInsert | Delegate-backed DynamicArray | 1.833 | 3,665.40 | 500 | 3 |
| BinaryDelete | Delegate-backed DynamicArray | 1.038 | 2,076.20 | 500 | 3 |
| BinaryUpdate | Delegate-backed DynamicArray | 2.904 | 5,808.80 | 500 | 3 |

### 1,000,000 items

| Workload | Implementation | Median (ms) | ns / operation | Operations / sample | Samples |
|---|---|---:|---:|---:|---:|
| AppendBuild | Dynamic-size array | 3.599 | 3.60 | 1,000,000 | 3 |
| RandomIndexRead | Dynamic-size array | 3.246 | 3.25 | 1,000,000 | 3 |
| SequentialEnumeration | Dynamic-size array | 1.741 | 1.74 | 1,000,000 | 3 |
| InPlaceUpdate | Dynamic-size array | 0.339 | 3.39 | 100,000 | 3 |
| RandomInsert | Dynamic-size array | 22.693 | 45,385.40 | 500 | 3 |
| RandomDeleteInsertedItems | Dynamic-size array | 54.484 | 108,968.60 | 500 | 3 |
| RandomDelete | Dynamic-size array | 57.449 | 114,897.00 | 500 | 3 |
| ToArrayCopy | Dynamic-size array | 0.478 | 0.48 | 1,000,000 | 3 |
| BrowseProjection | Dynamic-size array | 6.573 | 6.57 | 1,000,000 | 3 |
| PredicateCount | Dynamic-size array | 11.841 | 11.84 | 1,000,000 | 3 |
| RangeCopyAndTraversal | Dynamic-size array | 1.113 | 2.23 | 500,000 | 3 |
| QueryablePipeline | Dynamic-size array | 9.609 | 19.22 | 500,000 | 3 |
| PointerViewTraversal | Dynamic-size array | 6.313 | 12.63 | 500,000 | 3 |
| BinarySearch | Dynamic-size array | 22.747 | 227.47 | 100,000 | 3 |
| BinaryInsert | Dynamic-size array | 20.963 | 41,925.80 | 500 | 3 |
| BinaryDelete | Dynamic-size array | 44.556 | 89,113.00 | 500 | 3 |
| BinaryUpdate | Dynamic-size array | 82.688 | 165,375.60 | 500 | 3 |
| AppendBuild | Fixed-capacity array | 3.921 | 3.92 | 1,000,000 | 3 |
| RandomIndexRead | Fixed-capacity array | 3.790 | 3.79 | 1,000,000 | 3 |
| SequentialEnumeration | Fixed-capacity array | 2.226 | 2.23 | 1,000,000 | 3 |
| InPlaceUpdate | Fixed-capacity array | 0.361 | 3.61 | 100,000 | 3 |
| RandomInsert | Fixed-capacity array | 22.821 | 45,641.60 | 500 | 3 |
| RandomDeleteInsertedItems | Fixed-capacity array | 48.292 | 96,585.00 | 500 | 3 |
| RandomDelete | Fixed-capacity array | 45.444 | 90,887.60 | 500 | 3 |
| ToArrayCopy | Fixed-capacity array | 0.619 | 0.62 | 1,000,000 | 3 |
| BrowseProjection | Fixed-capacity array | 6.348 | 6.35 | 1,000,000 | 3 |
| PredicateCount | Fixed-capacity array | 11.096 | 11.10 | 1,000,000 | 3 |
| RangeCopyAndTraversal | Fixed-capacity array | 1.368 | 2.74 | 500,000 | 3 |
| QueryablePipeline | Fixed-capacity array | 13.597 | 27.19 | 500,000 | 3 |
| PointerViewTraversal | Fixed-capacity array | 6.153 | 12.31 | 500,000 | 3 |
| BinarySearch | Fixed-capacity array | 21.096 | 210.96 | 100,000 | 3 |
| BinaryInsert | Fixed-capacity array | 16.702 | 33,404.60 | 500 | 3 |
| BinaryDelete | Fixed-capacity array | 42.882 | 85,764.40 | 500 | 3 |
| BinaryUpdate | Fixed-capacity array | 83.100 | 166,200.60 | 500 | 3 |
| AppendBuild | Multiplier-size array (internal, reflection-created) | 4.369 | 4.37 | 1,000,000 | 3 |
| RandomIndexRead | Multiplier-size array (internal, reflection-created) | 3.472 | 3.47 | 1,000,000 | 3 |
| SequentialEnumeration | Multiplier-size array (internal, reflection-created) | 1.728 | 1.73 | 1,000,000 | 3 |
| InPlaceUpdate | Multiplier-size array (internal, reflection-created) | 0.302 | 3.02 | 100,000 | 3 |
| RandomInsert | Multiplier-size array (internal, reflection-created) | 17.447 | 34,893.20 | 500 | 3 |
| RandomDeleteInsertedItems | Multiplier-size array (internal, reflection-created) | 43.756 | 87,512.40 | 500 | 3 |
| RandomDelete | Multiplier-size array (internal, reflection-created) | 46.073 | 92,146.00 | 500 | 3 |
| ToArrayCopy | Multiplier-size array (internal, reflection-created) | 0.610 | 0.61 | 1,000,000 | 3 |
| BrowseProjection | Multiplier-size array (internal, reflection-created) | 5.940 | 5.94 | 1,000,000 | 3 |
| PredicateCount | Multiplier-size array (internal, reflection-created) | 12.382 | 12.38 | 1,000,000 | 3 |
| RangeCopyAndTraversal | Multiplier-size array (internal, reflection-created) | 1.123 | 2.25 | 500,000 | 3 |
| QueryablePipeline | Multiplier-size array (internal, reflection-created) | 10.310 | 20.62 | 500,000 | 3 |
| PointerViewTraversal | Multiplier-size array (internal, reflection-created) | 6.067 | 12.13 | 500,000 | 3 |
| BinarySearch | Multiplier-size array (internal, reflection-created) | 21.459 | 214.59 | 100,000 | 3 |
| BinaryInsert | Multiplier-size array (internal, reflection-created) | 17.048 | 34,095.20 | 500 | 3 |
| BinaryDelete | Multiplier-size array (internal, reflection-created) | 44.340 | 88,680.00 | 500 | 3 |
| BinaryUpdate | Multiplier-size array (internal, reflection-created) | 82.111 | 164,221.40 | 500 | 3 |
| AppendBuild | Segmented Hyper.Array | 104.369 | 104.37 | 1,000,000 | 3 |
| RandomIndexRead | Segmented Hyper.Array | 170.493 | 170.49 | 1,000,000 | 3 |
| SequentialEnumeration | Segmented Hyper.Array | 83.687 | 83.69 | 1,000,000 | 3 |
| InPlaceUpdate | Segmented Hyper.Array | 15.982 | 159.82 | 100,000 | 3 |
| RandomInsert | Segmented Hyper.Array | 2.670 | 5,340.40 | 500 | 3 |
| RandomDeleteInsertedItems | Segmented Hyper.Array | 9.829 | 19,658.60 | 500 | 3 |
| RandomDelete | Segmented Hyper.Array | 9.495 | 18,991.00 | 500 | 3 |
| ToArrayCopy | Segmented Hyper.Array | 86.847 | 86.85 | 1,000,000 | 3 |
| BrowseProjection | Segmented Hyper.Array | 86.416 | 86.42 | 1,000,000 | 3 |
| PredicateCount | Segmented Hyper.Array | 87.802 | 87.80 | 1,000,000 | 3 |
| RangeCopyAndTraversal | Segmented Hyper.Array | 54.517 | 109.03 | 500,000 | 3 |
| QueryablePipeline | Segmented Hyper.Array | 89.165 | 178.33 | 500,000 | 3 |
| PointerViewTraversal | Segmented Hyper.Array | 46.171 | 92.34 | 500,000 | 3 |
| BinarySearch | Segmented Hyper.Array | 240.507 | 2,405.07 | 100,000 | 3 |
| BinaryInsert | Segmented Hyper.Array | 3.703 | 7,406.60 | 500 | 3 |
| BinaryDelete | Segmented Hyper.Array | 2.335 | 4,670.20 | 500 | 3 |
| BinaryUpdate | Segmented Hyper.Array | 6.262 | 12,524.40 | 500 | 3 |
| AppendBuild | ArrayHuge (segmented preset) | 115.759 | 115.76 | 1,000,000 | 3 |
| RandomIndexRead | ArrayHuge (segmented preset) | 199.437 | 199.44 | 1,000,000 | 3 |
| SequentialEnumeration | ArrayHuge (segmented preset) | 101.431 | 101.43 | 1,000,000 | 3 |
| InPlaceUpdate | ArrayHuge (segmented preset) | 19.186 | 191.86 | 100,000 | 3 |
| RandomInsert | ArrayHuge (segmented preset) | 0.564 | 1,127.00 | 500 | 3 |
| RandomDeleteInsertedItems | ArrayHuge (segmented preset) | 0.955 | 1,910.40 | 500 | 3 |
| RandomDelete | ArrayHuge (segmented preset) | 1.806 | 3,611.40 | 500 | 3 |
| ToArrayCopy | ArrayHuge (segmented preset) | 102.380 | 102.38 | 1,000,000 | 3 |
| BrowseProjection | ArrayHuge (segmented preset) | 102.860 | 102.86 | 1,000,000 | 3 |
| PredicateCount | ArrayHuge (segmented preset) | 107.282 | 107.28 | 1,000,000 | 3 |
| RangeCopyAndTraversal | ArrayHuge (segmented preset) | 63.897 | 127.79 | 500,000 | 3 |
| QueryablePipeline | ArrayHuge (segmented preset) | 107.886 | 215.77 | 500,000 | 3 |
| PointerViewTraversal | ArrayHuge (segmented preset) | 55.287 | 110.57 | 500,000 | 3 |
| BinarySearch | ArrayHuge (segmented preset) | 294.182 | 2,941.82 | 100,000 | 3 |
| BinaryInsert | ArrayHuge (segmented preset) | 2.051 | 4,102.00 | 500 | 3 |
| BinaryDelete | ArrayHuge (segmented preset) | 2.039 | 4,077.80 | 500 | 3 |
| BinaryUpdate | ArrayHuge (segmented preset) | 5.236 | 10,472.20 | 500 | 3 |
| AppendBuild | Tree-based array (AVL) | 302.397 | 302.40 | 1,000,000 | 3 |
| RandomIndexRead | Tree-based array (AVL) | 57.402 | 57.40 | 1,000,000 | 3 |
| SequentialEnumeration | Tree-based array (AVL) | 7.667 | 7.67 | 1,000,000 | 3 |
| InPlaceUpdate | Tree-based array (AVL) | 95.522 | 955.22 | 100,000 | 3 |
| RandomInsert | Tree-based array (AVL) | 1.054 | 2,107.60 | 500 | 3 |
| RandomDeleteInsertedItems | Tree-based array (AVL) | 0.684 | 1,368.00 | 500 | 3 |
| RandomDelete | Tree-based array (AVL) | 1.059 | 2,118.60 | 500 | 3 |
| ToArrayCopy | Tree-based array (AVL) | 4.904 | 4.90 | 1,000,000 | 3 |
| BrowseProjection | Tree-based array (AVL) | 6.443 | 6.44 | 1,000,000 | 3 |
| PredicateCount | Tree-based array (AVL) | 20.050 | 20.05 | 1,000,000 | 3 |
| RangeCopyAndTraversal | Tree-based array (AVL) | 130.025 | 260.05 | 500,000 | 3 |
| QueryablePipeline | Tree-based array (AVL) | 11.176 | 22.35 | 500,000 | 3 |
| PointerViewTraversal | Tree-based array (AVL) | 6.427 | 12.85 | 500,000 | 3 |
| BinarySearch | Tree-based array (AVL) | 93.127 | 931.27 | 100,000 | 3 |
| BinaryInsert | Tree-based array (AVL) | 0.252 | 504.40 | 500 | 3 |
| BinaryDelete | Tree-based array (AVL) | 0.264 | 527.00 | 500 | 3 |
| BinaryUpdate | Tree-based array (AVL) | 0.512 | 1,025.00 | 500 | 3 |
| AppendBuild | B+ tree-based array | 105.650 | 105.65 | 1,000,000 | 3 |
| RandomIndexRead | B+ tree-based array | 48.582 | 48.58 | 1,000,000 | 3 |
| SequentialEnumeration | B+ tree-based array | 3.332 | 3.33 | 1,000,000 | 3 |
| InPlaceUpdate | B+ tree-based array | 5.884 | 58.84 | 100,000 | 3 |
| RandomInsert | B+ tree-based array | 0.581 | 1,161.00 | 500 | 3 |
| RandomDeleteInsertedItems | B+ tree-based array | 0.269 | 537.60 | 500 | 3 |
| RandomDelete | B+ tree-based array | 0.672 | 1,343.80 | 500 | 3 |
| ToArrayCopy | B+ tree-based array | 1.944 | 1.94 | 1,000,000 | 3 |
| BrowseProjection | B+ tree-based array | 9.665 | 9.67 | 1,000,000 | 3 |
| PredicateCount | B+ tree-based array | 13.274 | 13.27 | 1,000,000 | 3 |
| RangeCopyAndTraversal | B+ tree-based array | 7.537 | 15.07 | 500,000 | 3 |
| QueryablePipeline | B+ tree-based array | 12.304 | 24.61 | 500,000 | 3 |
| PointerViewTraversal | B+ tree-based array | 8.132 | 16.26 | 500,000 | 3 |
| BinarySearch | B+ tree-based array | 46.906 | 469.06 | 100,000 | 3 |
| BinaryInsert | B+ tree-based array | 0.498 | 996.20 | 500 | 3 |
| BinaryDelete | B+ tree-based array | 0.428 | 855.20 | 500 | 3 |
| BinaryUpdate | B+ tree-based array | 1.196 | 2,392.80 | 500 | 3 |
| AppendBuild | Delegate-backed DynamicArray | 13.368 | 13.37 | 1,000,000 | 3 |
| RandomIndexRead | Delegate-backed DynamicArray | 5.933 | 5.93 | 1,000,000 | 3 |
| SequentialEnumeration | Delegate-backed DynamicArray | 4.569 | 4.57 | 1,000,000 | 3 |
| InPlaceUpdate | Delegate-backed DynamicArray | 0.556 | 5.56 | 100,000 | 3 |
| RandomInsert | Delegate-backed DynamicArray | 17.270 | 34,539.60 | 500 | 3 |
| RandomDeleteInsertedItems | Delegate-backed DynamicArray | 45.101 | 90,201.20 | 500 | 3 |
| RandomDelete | Delegate-backed DynamicArray | 44.321 | 88,641.20 | 500 | 3 |
| ToArrayCopy | Delegate-backed DynamicArray | 2.621 | 2.62 | 1,000,000 | 3 |
| BrowseProjection | Delegate-backed DynamicArray | 5.619 | 5.62 | 1,000,000 | 3 |
| PredicateCount | Delegate-backed DynamicArray | 30.296 | 30.30 | 1,000,000 | 3 |
| RangeCopyAndTraversal | Delegate-backed DynamicArray | 6.031 | 12.06 | 500,000 | 3 |
| QueryablePipeline | Delegate-backed DynamicArray | 25.607 | 51.21 | 500,000 | 3 |
| PointerViewTraversal | Delegate-backed DynamicArray | 5.507 | 11.01 | 500,000 | 3 |
| BinarySearch | Delegate-backed DynamicArray | 21.770 | 217.71 | 100,000 | 3 |
| BinaryInsert | Delegate-backed DynamicArray | 16.790 | 33,580.00 | 500 | 3 |
| BinaryDelete | Delegate-backed DynamicArray | 43.836 | 87,671.40 | 500 | 3 |
| BinaryUpdate | Delegate-backed DynamicArray | 81.988 | 163,976.00 | 500 | 3 |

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
