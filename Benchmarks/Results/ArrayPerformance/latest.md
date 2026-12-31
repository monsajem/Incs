# Array performance benchmarks

- Benchmark combinations: **24**
- Passed: **24**
- Failed: **0**
- Branch: main
- Commit: 94c7d82a39f7be9ed397df453935837e08d2e5ef
- Run ID: 52900141040
- CPU: AMD EPYC 7763 64-Core Processor                
- RAM: 15.99 GB
- Logical processors: 4
- Run note: —

Each workload reports the median of three measured samples. Operation counts are per sample.
All implementations are built and exercised sequentially on the same runner. Compare results from the same run; runner hardware and load affect absolute timings.

## Results

### 1,000 items

| Workload | Implementation | Median (ms) | ns / operation | Operations / sample | Samples |
|---|---|---:|---:|---:|---:|
| AppendBuild | Dynamic-size array | 0.058 | 58.10 | 1,000 | 3 |
| RandomIndexRead | Dynamic-size array | 0.128 | 2.56 | 50,000 | 3 |
| SequentialEnumeration | Dynamic-size array | 0.038 | 38.10 | 1,000 | 3 |
| InPlaceUpdate | Dynamic-size array | 0.017 | 16.70 | 1,000 | 3 |
| RandomInsert | Dynamic-size array | 0.008 | 168.00 | 50 | 3 |
| RandomDeleteInsertedItems | Dynamic-size array | 0.005 | 94.00 | 50 | 3 |
| RandomDelete | Dynamic-size array | 0.004 | 90.00 | 50 | 3 |
| ToArrayCopy | Dynamic-size array | 0.004 | 3.80 | 1,000 | 3 |
| PointerViewTraversal | Dynamic-size array | 0.010 | 20.20 | 500 | 3 |
| BinarySearch | Dynamic-size array | 0.101 | 100.90 | 1,000 | 3 |
| AppendBuild | Fixed-capacity array | 0.043 | 42.60 | 1,000 | 3 |
| RandomIndexRead | Fixed-capacity array | 0.127 | 2.54 | 50,000 | 3 |
| SequentialEnumeration | Fixed-capacity array | 0.040 | 39.60 | 1,000 | 3 |
| InPlaceUpdate | Fixed-capacity array | 0.017 | 16.50 | 1,000 | 3 |
| RandomInsert | Fixed-capacity array | 0.009 | 172.00 | 50 | 3 |
| RandomDeleteInsertedItems | Fixed-capacity array | 0.005 | 96.00 | 50 | 3 |
| RandomDelete | Fixed-capacity array | 0.005 | 92.00 | 50 | 3 |
| ToArrayCopy | Fixed-capacity array | 0.006 | 6.30 | 1,000 | 3 |
| PointerViewTraversal | Fixed-capacity array | 0.011 | 21.20 | 500 | 3 |
| BinarySearch | Fixed-capacity array | 0.098 | 98.30 | 1,000 | 3 |
| AppendBuild | Segmented Hyper.Array | 0.091 | 91.50 | 1,000 | 3 |
| RandomIndexRead | Segmented Hyper.Array | 2.701 | 54.03 | 50,000 | 3 |
| SequentialEnumeration | Segmented Hyper.Array | 0.168 | 168.10 | 1,000 | 3 |
| InPlaceUpdate | Segmented Hyper.Array | 0.067 | 67.20 | 1,000 | 3 |
| RandomInsert | Segmented Hyper.Array | 0.012 | 238.00 | 50 | 3 |
| RandomDeleteInsertedItems | Segmented Hyper.Array | 0.014 | 276.00 | 50 | 3 |
| RandomDelete | Segmented Hyper.Array | 0.014 | 280.00 | 50 | 3 |
| ToArrayCopy | Segmented Hyper.Array | 0.062 | 62.00 | 1,000 | 3 |
| PointerViewTraversal | Segmented Hyper.Array | 0.040 | 79.60 | 500 | 3 |
| BinarySearch | Segmented Hyper.Array | 0.652 | 652.20 | 1,000 | 3 |
| AppendBuild | ArrayHuge (segmented preset) | 0.203 | 203.00 | 1,000 | 3 |
| RandomIndexRead | ArrayHuge (segmented preset) | 4.662 | 93.25 | 50,000 | 3 |
| SequentialEnumeration | ArrayHuge (segmented preset) | 0.153 | 153.20 | 1,000 | 3 |
| InPlaceUpdate | ArrayHuge (segmented preset) | 0.107 | 107.40 | 1,000 | 3 |
| RandomInsert | ArrayHuge (segmented preset) | 0.021 | 422.00 | 50 | 3 |
| RandomDeleteInsertedItems | ArrayHuge (segmented preset) | 0.037 | 746.00 | 50 | 3 |
| RandomDelete | ArrayHuge (segmented preset) | 0.032 | 638.00 | 50 | 3 |
| ToArrayCopy | ArrayHuge (segmented preset) | 0.168 | 167.50 | 1,000 | 3 |
| PointerViewTraversal | ArrayHuge (segmented preset) | 0.100 | 199.20 | 500 | 3 |
| BinarySearch | ArrayHuge (segmented preset) | 1.416 | 1,416.20 | 1,000 | 3 |
| AppendBuild | Tree-based array | 0.991 | 990.90 | 1,000 | 3 |
| RandomIndexRead | Tree-based array | 0.225 | 4.50 | 50,000 | 3 |
| SequentialEnumeration | Tree-based array | 0.046 | 45.70 | 1,000 | 3 |
| InPlaceUpdate | Tree-based array | 0.353 | 353.40 | 1,000 | 3 |
| RandomInsert | Tree-based array | 0.050 | 998.00 | 50 | 3 |
| RandomDeleteInsertedItems | Tree-based array | 0.059 | 1,184.00 | 50 | 3 |
| RandomDelete | Tree-based array | 0.064 | 1,280.00 | 50 | 3 |
| ToArrayCopy | Tree-based array | 0.013 | 12.60 | 1,000 | 3 |
| PointerViewTraversal | Tree-based array | 0.019 | 38.40 | 500 | 3 |
| BinarySearch | Tree-based array | 0.477 | 477.10 | 1,000 | 3 |
| AppendBuild | Delegate-backed DynamicArray | 0.041 | 41.00 | 1,000 | 3 |
| RandomIndexRead | Delegate-backed DynamicArray | 0.253 | 5.06 | 50,000 | 3 |
| SequentialEnumeration | Delegate-backed DynamicArray | 0.058 | 57.80 | 1,000 | 3 |
| InPlaceUpdate | Delegate-backed DynamicArray | 0.029 | 29.30 | 1,000 | 3 |
| RandomInsert | Delegate-backed DynamicArray | 0.004 | 88.00 | 50 | 3 |
| RandomDeleteInsertedItems | Delegate-backed DynamicArray | 0.004 | 70.00 | 50 | 3 |
| RandomDelete | Delegate-backed DynamicArray | 0.003 | 68.00 | 50 | 3 |
| ToArrayCopy | Delegate-backed DynamicArray | 0.010 | 10.00 | 1,000 | 3 |
| PointerViewTraversal | Delegate-backed DynamicArray | 0.015 | 30.60 | 500 | 3 |
| BinarySearch | Delegate-backed DynamicArray | 0.150 | 149.60 | 1,000 | 3 |

### 10,000 items

| Workload | Implementation | Median (ms) | ns / operation | Operations / sample | Samples |
|---|---|---:|---:|---:|---:|
| AppendBuild | Dynamic-size array | 0.082 | 8.22 | 10,000 | 3 |
| RandomIndexRead | Dynamic-size array | 0.173 | 3.46 | 50,000 | 3 |
| SequentialEnumeration | Dynamic-size array | 0.141 | 14.06 | 10,000 | 3 |
| InPlaceUpdate | Dynamic-size array | 0.017 | 16.50 | 1,000 | 3 |
| RandomInsert | Dynamic-size array | 0.079 | 786.00 | 100 | 3 |
| RandomDeleteInsertedItems | Dynamic-size array | 0.050 | 495.00 | 100 | 3 |
| RandomDelete | Dynamic-size array | 0.030 | 302.00 | 100 | 3 |
| ToArrayCopy | Dynamic-size array | 0.010 | 1.03 | 10,000 | 3 |
| PointerViewTraversal | Dynamic-size array | 1.516 | 303.28 | 5,000 | 3 |
| BinarySearch | Dynamic-size array | 0.171 | 170.70 | 1,000 | 3 |
| AppendBuild | Fixed-capacity array | 0.088 | 8.78 | 10,000 | 3 |
| RandomIndexRead | Fixed-capacity array | 0.196 | 3.92 | 50,000 | 3 |
| SequentialEnumeration | Fixed-capacity array | 0.085 | 8.52 | 10,000 | 3 |
| InPlaceUpdate | Fixed-capacity array | 0.017 | 16.50 | 1,000 | 3 |
| RandomInsert | Fixed-capacity array | 0.055 | 552.00 | 100 | 3 |
| RandomDeleteInsertedItems | Fixed-capacity array | 0.031 | 309.00 | 100 | 3 |
| RandomDelete | Fixed-capacity array | 0.030 | 298.00 | 100 | 3 |
| ToArrayCopy | Fixed-capacity array | 0.011 | 1.05 | 10,000 | 3 |
| PointerViewTraversal | Fixed-capacity array | 1.482 | 296.48 | 5,000 | 3 |
| BinarySearch | Fixed-capacity array | 0.128 | 128.00 | 1,000 | 3 |
| AppendBuild | Segmented Hyper.Array | 1.304 | 130.39 | 10,000 | 3 |
| RandomIndexRead | Segmented Hyper.Array | 5.099 | 101.99 | 50,000 | 3 |
| SequentialEnumeration | Segmented Hyper.Array | 1.536 | 153.57 | 10,000 | 3 |
| InPlaceUpdate | Segmented Hyper.Array | 0.181 | 181.00 | 1,000 | 3 |
| RandomInsert | Segmented Hyper.Array | 0.040 | 400.00 | 100 | 3 |
| RandomDeleteInsertedItems | Segmented Hyper.Array | 0.079 | 788.00 | 100 | 3 |
| RandomDelete | Segmented Hyper.Array | 0.085 | 845.00 | 100 | 3 |
| ToArrayCopy | Segmented Hyper.Array | 0.895 | 89.49 | 10,000 | 3 |
| PointerViewTraversal | Segmented Hyper.Array | 1.973 | 394.56 | 5,000 | 3 |
| BinarySearch | Segmented Hyper.Array | 1.275 | 1,274.90 | 1,000 | 3 |
| AppendBuild | ArrayHuge (segmented preset) | 1.405 | 140.50 | 10,000 | 3 |
| RandomIndexRead | ArrayHuge (segmented preset) | 7.027 | 140.54 | 50,000 | 3 |
| SequentialEnumeration | ArrayHuge (segmented preset) | 1.279 | 127.86 | 10,000 | 3 |
| InPlaceUpdate | ArrayHuge (segmented preset) | 0.152 | 152.40 | 1,000 | 3 |
| RandomInsert | ArrayHuge (segmented preset) | 0.042 | 422.00 | 100 | 3 |
| RandomDeleteInsertedItems | ArrayHuge (segmented preset) | 0.097 | 965.00 | 100 | 3 |
| RandomDelete | ArrayHuge (segmented preset) | 0.102 | 1,020.00 | 100 | 3 |
| ToArrayCopy | ArrayHuge (segmented preset) | 0.987 | 98.74 | 10,000 | 3 |
| PointerViewTraversal | ArrayHuge (segmented preset) | 2.035 | 407.06 | 5,000 | 3 |
| BinarySearch | ArrayHuge (segmented preset) | 1.436 | 1,435.80 | 1,000 | 3 |
| AppendBuild | Tree-based array | 10.081 | 1,008.08 | 10,000 | 3 |
| RandomIndexRead | Tree-based array | 0.404 | 8.08 | 50,000 | 3 |
| SequentialEnumeration | Tree-based array | 0.142 | 14.24 | 10,000 | 3 |
| InPlaceUpdate | Tree-based array | 0.414 | 413.70 | 1,000 | 3 |
| RandomInsert | Tree-based array | 0.128 | 1,276.00 | 100 | 3 |
| RandomDeleteInsertedItems | Tree-based array | 0.160 | 1,596.00 | 100 | 3 |
| RandomDelete | Tree-based array | 0.175 | 1,746.00 | 100 | 3 |
| ToArrayCopy | Tree-based array | 0.114 | 11.38 | 10,000 | 3 |
| PointerViewTraversal | Tree-based array | 1.611 | 322.20 | 5,000 | 3 |
| BinarySearch | Tree-based array | 0.628 | 627.80 | 1,000 | 3 |
| AppendBuild | Delegate-backed DynamicArray | 0.208 | 20.78 | 10,000 | 3 |
| RandomIndexRead | Delegate-backed DynamicArray | 0.295 | 5.90 | 50,000 | 3 |
| SequentialEnumeration | Delegate-backed DynamicArray | 0.134 | 13.42 | 10,000 | 3 |
| InPlaceUpdate | Delegate-backed DynamicArray | 0.024 | 23.90 | 1,000 | 3 |
| RandomInsert | Delegate-backed DynamicArray | 0.047 | 474.00 | 100 | 3 |
| RandomDeleteInsertedItems | Delegate-backed DynamicArray | 0.029 | 288.00 | 100 | 3 |
| RandomDelete | Delegate-backed DynamicArray | 0.027 | 273.00 | 100 | 3 |
| ToArrayCopy | Delegate-backed DynamicArray | 0.058 | 5.83 | 10,000 | 3 |
| PointerViewTraversal | Delegate-backed DynamicArray | 1.544 | 308.76 | 5,000 | 3 |
| BinarySearch | Delegate-backed DynamicArray | 0.172 | 171.80 | 1,000 | 3 |

### 100,000 items

| Workload | Implementation | Median (ms) | ns / operation | Operations / sample | Samples |
|---|---|---:|---:|---:|---:|
| AppendBuild | Dynamic-size array | 0.346 | 3.46 | 100,000 | 3 |
| RandomIndexRead | Dynamic-size array | 0.847 | 4.24 | 200,000 | 3 |
| SequentialEnumeration | Dynamic-size array | 1.315 | 13.15 | 100,000 | 3 |
| InPlaceUpdate | Dynamic-size array | 0.074 | 7.37 | 10,000 | 3 |
| RandomInsert | Dynamic-size array | 3.393 | 6,785.80 | 500 | 3 |
| RandomDeleteInsertedItems | Dynamic-size array | 2.341 | 4,682.00 | 500 | 3 |
| RandomDelete | Dynamic-size array | 2.307 | 4,613.20 | 500 | 3 |
| ToArrayCopy | Dynamic-size array | 0.105 | 1.05 | 100,000 | 3 |
| PointerViewTraversal | Dynamic-size array | 1.315 | 26.30 | 50,000 | 3 |
| BinarySearch | Dynamic-size array | 2.827 | 282.68 | 10,000 | 3 |
| AppendBuild | Fixed-capacity array | 0.401 | 4.01 | 100,000 | 3 |
| RandomIndexRead | Fixed-capacity array | 0.499 | 2.50 | 200,000 | 3 |
| SequentialEnumeration | Fixed-capacity array | 1.186 | 11.86 | 100,000 | 3 |
| InPlaceUpdate | Fixed-capacity array | 0.074 | 7.42 | 10,000 | 3 |
| RandomInsert | Fixed-capacity array | 3.207 | 6,413.80 | 500 | 3 |
| RandomDeleteInsertedItems | Fixed-capacity array | 2.225 | 4,450.80 | 500 | 3 |
| RandomDelete | Fixed-capacity array | 1.627 | 3,254.60 | 500 | 3 |
| ToArrayCopy | Fixed-capacity array | 0.086 | 0.86 | 100,000 | 3 |
| PointerViewTraversal | Fixed-capacity array | 0.700 | 14.00 | 50,000 | 3 |
| BinarySearch | Fixed-capacity array | 2.340 | 234.03 | 10,000 | 3 |
| AppendBuild | Segmented Hyper.Array | 15.319 | 153.19 | 100,000 | 3 |
| RandomIndexRead | Segmented Hyper.Array | 34.587 | 172.94 | 200,000 | 3 |
| SequentialEnumeration | Segmented Hyper.Array | 12.450 | 124.50 | 100,000 | 3 |
| InPlaceUpdate | Segmented Hyper.Array | 1.441 | 144.06 | 10,000 | 3 |
| RandomInsert | Segmented Hyper.Array | 0.587 | 1,174.80 | 500 | 3 |
| RandomDeleteInsertedItems | Segmented Hyper.Array | 3.715 | 7,429.20 | 500 | 3 |
| RandomDelete | Segmented Hyper.Array | 3.812 | 7,625.00 | 500 | 3 |
| ToArrayCopy | Segmented Hyper.Array | 10.335 | 103.35 | 100,000 | 3 |
| PointerViewTraversal | Segmented Hyper.Array | 8.216 | 164.32 | 50,000 | 3 |
| BinarySearch | Segmented Hyper.Array | 18.564 | 1,856.44 | 10,000 | 3 |
| AppendBuild | ArrayHuge (segmented preset) | 14.457 | 144.57 | 100,000 | 3 |
| RandomIndexRead | ArrayHuge (segmented preset) | 35.508 | 177.54 | 200,000 | 3 |
| SequentialEnumeration | ArrayHuge (segmented preset) | 18.199 | 181.99 | 100,000 | 3 |
| InPlaceUpdate | ArrayHuge (segmented preset) | 1.790 | 179.00 | 10,000 | 3 |
| RandomInsert | ArrayHuge (segmented preset) | 0.343 | 686.20 | 500 | 3 |
| RandomDeleteInsertedItems | ArrayHuge (segmented preset) | 1.121 | 2,243.00 | 500 | 3 |
| RandomDelete | ArrayHuge (segmented preset) | 1.097 | 2,194.60 | 500 | 3 |
| ToArrayCopy | ArrayHuge (segmented preset) | 12.971 | 129.71 | 100,000 | 3 |
| PointerViewTraversal | ArrayHuge (segmented preset) | 12.236 | 244.71 | 50,000 | 3 |
| BinarySearch | ArrayHuge (segmented preset) | 24.217 | 2,421.70 | 10,000 | 3 |
| AppendBuild | Tree-based array | 129.818 | 1,298.18 | 100,000 | 3 |
| RandomIndexRead | Tree-based array | 2.548 | 12.74 | 200,000 | 3 |
| SequentialEnumeration | Tree-based array | 0.668 | 6.68 | 100,000 | 3 |
| InPlaceUpdate | Tree-based array | 5.422 | 542.18 | 10,000 | 3 |
| RandomInsert | Tree-based array | 0.750 | 1,501.00 | 500 | 3 |
| RandomDeleteInsertedItems | Tree-based array | 0.917 | 1,833.40 | 500 | 3 |
| RandomDelete | Tree-based array | 0.941 | 1,881.40 | 500 | 3 |
| ToArrayCopy | Tree-based array | 1.126 | 11.26 | 100,000 | 3 |
| PointerViewTraversal | Tree-based array | 1.610 | 32.20 | 50,000 | 3 |
| BinarySearch | Tree-based array | 8.606 | 860.61 | 10,000 | 3 |
| AppendBuild | Delegate-backed DynamicArray | 1.986 | 19.86 | 100,000 | 3 |
| RandomIndexRead | Delegate-backed DynamicArray | 1.041 | 5.20 | 200,000 | 3 |
| SequentialEnumeration | Delegate-backed DynamicArray | 0.691 | 6.91 | 100,000 | 3 |
| InPlaceUpdate | Delegate-backed DynamicArray | 0.093 | 9.26 | 10,000 | 3 |
| RandomInsert | Delegate-backed DynamicArray | 2.195 | 4,390.20 | 500 | 3 |
| RandomDeleteInsertedItems | Delegate-backed DynamicArray | 1.604 | 3,208.80 | 500 | 3 |
| RandomDelete | Delegate-backed DynamicArray | 1.615 | 3,229.00 | 500 | 3 |
| ToArrayCopy | Delegate-backed DynamicArray | 0.829 | 8.29 | 100,000 | 3 |
| PointerViewTraversal | Delegate-backed DynamicArray | 1.076 | 21.53 | 50,000 | 3 |
| BinarySearch | Delegate-backed DynamicArray | 2.354 | 235.40 | 10,000 | 3 |

### 1,000,000 items

| Workload | Implementation | Median (ms) | ns / operation | Operations / sample | Samples |
|---|---|---:|---:|---:|---:|
| AppendBuild | Dynamic-size array | 4.100 | 4.10 | 1,000,000 | 3 |
| RandomIndexRead | Dynamic-size array | 5.726 | 5.73 | 1,000,000 | 3 |
| SequentialEnumeration | Dynamic-size array | 4.013 | 4.01 | 1,000,000 | 3 |
| InPlaceUpdate | Dynamic-size array | 0.533 | 5.33 | 100,000 | 3 |
| RandomInsert | Dynamic-size array | 31.939 | 63,879.00 | 500 | 3 |
| RandomDeleteInsertedItems | Dynamic-size array | 65.404 | 130,808.60 | 500 | 3 |
| RandomDelete | Dynamic-size array | 68.372 | 136,743.40 | 500 | 3 |
| ToArrayCopy | Dynamic-size array | 0.713 | 0.71 | 1,000,000 | 3 |
| PointerViewTraversal | Dynamic-size array | 13.468 | 26.94 | 500,000 | 3 |
| BinarySearch | Dynamic-size array | 33.146 | 331.46 | 100,000 | 3 |
| AppendBuild | Fixed-capacity array | 4.554 | 4.55 | 1,000,000 | 3 |
| RandomIndexRead | Fixed-capacity array | 4.169 | 4.17 | 1,000,000 | 3 |
| SequentialEnumeration | Fixed-capacity array | 3.513 | 3.51 | 1,000,000 | 3 |
| InPlaceUpdate | Fixed-capacity array | 0.524 | 5.24 | 100,000 | 3 |
| RandomInsert | Fixed-capacity array | 25.482 | 50,964.00 | 500 | 3 |
| RandomDeleteInsertedItems | Fixed-capacity array | 62.675 | 125,350.00 | 500 | 3 |
| RandomDelete | Fixed-capacity array | 66.798 | 133,595.40 | 500 | 3 |
| ToArrayCopy | Fixed-capacity array | 0.729 | 0.73 | 1,000,000 | 3 |
| PointerViewTraversal | Fixed-capacity array | 12.493 | 24.99 | 500,000 | 3 |
| BinarySearch | Fixed-capacity array | 35.576 | 355.76 | 100,000 | 3 |
| AppendBuild | Segmented Hyper.Array | 122.192 | 122.19 | 1,000,000 | 3 |
| RandomIndexRead | Segmented Hyper.Array | 188.075 | 188.08 | 1,000,000 | 3 |
| SequentialEnumeration | Segmented Hyper.Array | 137.390 | 137.39 | 1,000,000 | 3 |
| InPlaceUpdate | Segmented Hyper.Array | 20.891 | 208.91 | 100,000 | 3 |
| RandomInsert | Segmented Hyper.Array | 3.001 | 6,001.20 | 500 | 3 |
| RandomDeleteInsertedItems | Segmented Hyper.Array | 14.892 | 29,783.40 | 500 | 3 |
| RandomDelete | Segmented Hyper.Array | 1.716 | 3,432.80 | 500 | 3 |
| ToArrayCopy | Segmented Hyper.Array | 104.434 | 104.43 | 1,000,000 | 3 |
| PointerViewTraversal | Segmented Hyper.Array | 58.025 | 116.05 | 500,000 | 3 |
| BinarySearch | Segmented Hyper.Array | 282.912 | 2,829.12 | 100,000 | 3 |
| AppendBuild | ArrayHuge (segmented preset) | 134.851 | 134.85 | 1,000,000 | 3 |
| RandomIndexRead | ArrayHuge (segmented preset) | 193.062 | 193.06 | 1,000,000 | 3 |
| SequentialEnumeration | ArrayHuge (segmented preset) | 128.131 | 128.13 | 1,000,000 | 3 |
| InPlaceUpdate | ArrayHuge (segmented preset) | 18.743 | 187.43 | 100,000 | 3 |
| RandomInsert | ArrayHuge (segmented preset) | 0.355 | 709.40 | 500 | 3 |
| RandomDeleteInsertedItems | ArrayHuge (segmented preset) | 0.918 | 1,837.00 | 500 | 3 |
| RandomDelete | ArrayHuge (segmented preset) | 2.329 | 4,658.00 | 500 | 3 |
| ToArrayCopy | ArrayHuge (segmented preset) | 126.783 | 126.78 | 1,000,000 | 3 |
| PointerViewTraversal | ArrayHuge (segmented preset) | 70.988 | 141.98 | 500,000 | 3 |
| BinarySearch | ArrayHuge (segmented preset) | 345.134 | 3,451.34 | 100,000 | 3 |
| AppendBuild | Tree-based array | 370.304 | 370.30 | 1,000,000 | 3 |
| RandomIndexRead | Tree-based array | 51.272 | 51.27 | 1,000,000 | 3 |
| SequentialEnumeration | Tree-based array | 13.391 | 13.39 | 1,000,000 | 3 |
| InPlaceUpdate | Tree-based array | 65.162 | 651.62 | 100,000 | 3 |
| RandomInsert | Tree-based array | 0.277 | 554.20 | 500 | 3 |
| RandomDeleteInsertedItems | Tree-based array | 0.677 | 1,354.20 | 500 | 3 |
| RandomDelete | Tree-based array | 0.680 | 1,360.00 | 500 | 3 |
| ToArrayCopy | Tree-based array | 6.071 | 6.07 | 1,000,000 | 3 |
| PointerViewTraversal | Tree-based array | 11.197 | 22.39 | 500,000 | 3 |
| BinarySearch | Tree-based array | 82.700 | 827.00 | 100,000 | 3 |
| AppendBuild | Delegate-backed DynamicArray | 20.350 | 20.35 | 1,000,000 | 3 |
| RandomIndexRead | Delegate-backed DynamicArray | 8.439 | 8.44 | 1,000,000 | 3 |
| SequentialEnumeration | Delegate-backed DynamicArray | 5.944 | 5.94 | 1,000,000 | 3 |
| InPlaceUpdate | Delegate-backed DynamicArray | 0.783 | 7.83 | 100,000 | 3 |
| RandomInsert | Delegate-backed DynamicArray | 22.407 | 44,814.20 | 500 | 3 |
| RandomDeleteInsertedItems | Delegate-backed DynamicArray | 56.979 | 113,958.80 | 500 | 3 |
| RandomDelete | Delegate-backed DynamicArray | 61.673 | 123,345.80 | 500 | 3 |
| ToArrayCopy | Delegate-backed DynamicArray | 3.720 | 3.72 | 1,000,000 | 3 |
| PointerViewTraversal | Delegate-backed DynamicArray | 7.638 | 15.28 | 500,000 | 3 |
| BinarySearch | Delegate-backed DynamicArray | 27.131 | 271.31 | 100,000 | 3 |

## Coverage and exclusions

The benchmark covers the active concrete implementations that share the Monsajem Array base contract:
- DynamicSize.Array<T>
- FixedSize.Array<T>
- Hyper.Array<T> and ArrayHuge<T>
- TreeBased.Array<T>
- Base.DynamicArray<T> (measured with a delegate-backed System.Array store)

The internal MultiplierSize.Array<T> cannot be instantiated by this external benchmark project. The Array/Stream/Array_.cs source is currently commented out and does not provide a compiled implementation. Abstract base classes are exercised through their concrete descendants, not as standalone data structures.

Raw JSON results are uploaded as a workflow artifact. The latest Markdown and CSV reports are committed to Benchmarks/Results/ArrayPerformance.
