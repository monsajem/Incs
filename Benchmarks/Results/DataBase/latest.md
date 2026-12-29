# Incs Database Performance Benchmarks

> **Last Updated:** 2026-12-29 21:54:07 UTC
> **Platform:** Microsoft Windows 10.0.26100
> **Runtime:** .NET 8.0.34
> **CPU:** AMD EPYC 9V74 80-Core Processor                
> **RAM:** 15.99 GB
> **Logical processors:** 4
> **Commit:** [e9ce56761ac422498d2c1bb71d11260d4c3d41b9](https://github.com/rootflood/Incs/commit/e9ce56761ac422498d2c1bb71d11260d4c3d41b9)
> **Workflow run:** [52614531674](https://github.com/rootflood/Incs/actions/runs/52614531674)
> **Run note:** —

---

## Overview

This benchmark compares five concrete Monsajem_Incs database providers using the same record shape, keys, operation order, and input sizes. Insert, read/verify, update, and delete are measured separately. Each provider/count/operation combination is a separate process with its own 120-second wall-clock limit.

### Key Takeaways

- **Insert:** 100: **CDNTable** (0.12 ms); 1000: **CDNTable** (1.39 ms); 10000: **ArrayTable** (3.51 ms); 1000000: no completed result
- **Read and verify:** 100: **ArrayTable** (0.01 ms); 1000: **CDNTable** (0.11 ms); 10000: **CDNTable** (1.12 ms); 1000000: **ArrayTable** (32.63 ms)
- **Update:** 100: **CDNTable** (0.25 ms); 1000: **CDNTable** (2.06 ms); 10000: **CDNTable** (11.56 ms); 1000000: no completed result
- **Delete:** 100: **CDNTable** (0.12 ms); 1000: **ArrayTable** (1.51 ms); 10000: **ArrayTable** (3.89 ms); 1000000: no completed result

- **Test summary:** 56 passed, 18 timed out, 6 failed, 0 missing out of 80.
- **Execution:** manual dispatch only; one Windows runner; one benchmark process at a time; all providers and operations sequential.

---

## Benchmark Record Schema

All providers receive an identical fixed-shape record:

```text
BenchmarkRecord
├── Id       : int       (sequential primary key: 0 .. N-1)
└── Payload  : string    (fixed initial value, replaced by fixed update value)
```

The fixed payload isolates provider lookup/storage/index/update costs from input-generation differences.

## Provider Implementations

| Provider | Storage model | Source |
|:--|:--|:--|
| **ArrayTable** | In-memory tree-based table | [Source](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) |
| **DirectoryTable** | Directory-backed StreamCollection | [Source](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) |
| **KeyValue.DirBased.Table** | One file per key | [Source](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) |
| **StreamTable** | Caller-supplied FileStream | [Source](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) |
| **CDNTable** | In-memory DataRegister in this benchmark | [Source](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) |

- **Benchmark project:** [DatabaseProviders](https://github.com/rootflood/Incs/tree/main/Benchmarks/Datawork/DatabaseProviders)
- **Executed code:** [Program.cs](https://github.com/rootflood/Incs/blob/main/Benchmarks/Datawork/DatabaseProviders/Program.cs)

---

## Insert Performance

Each sample inserts N records into an empty table. Deletion to reset the table is outside the timed section.

### Insert — 100 records

| Provider | Status | Samples | Mean (ms) | Error 95% CI | StdDev (ms) | Median (ms) | Best of last ≤20 (ms) | Ratio vs ArrayTable | Allocated / sample | Gen0 / Gen1 / Gen2 |
|:--|:--:|--:|--:|--:|--:|--:|--:|:--|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 100/100 | 0.26 | ±0.02 | 0.08 | 0.27 | **0.18** | baseline | 41.50 KB | 0.00 / 0.00 / 0.00 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 100/100 | 0.67 | ±0.03 | 0.13 | 0.65 | **0.61** | 3.45x slower | 168.06 KB | 0.01 / 0.00 / 0.00 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 100/100 | 38.79 | ±2.20 | 11.24 | 35.74 | **31.44** | 177.41x slower | 211.81 KB | 0.02 / 0.01 / 0.00 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 100/100 | 0.68 | ±0.03 | 0.15 | 0.67 | **0.61** | 3.45x slower | 168.06 KB | 0.02 / 0.01 / 0.00 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 100/100 | 0.16 | ±0.00 | 0.02 | 0.16 | **0.12** | 1.50x faster | 113.35 KB | 0.00 / 0.00 / 0.00 |

### Insert — 1,000 records

| Provider | Status | Samples | Mean (ms) | Error 95% CI | StdDev (ms) | Median (ms) | Best of last ≤20 (ms) | Ratio vs ArrayTable | Allocated / sample | Gen0 / Gen1 / Gen2 |
|:--|:--:|--:|--:|--:|--:|--:|--:|:--|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 100/100 | 2.81 | ±0.14 | 0.74 | 3.09 | **2.19** | baseline | 414.43 KB | 0.02 / 0.01 / 0.00 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 100/100 | 8.53 | ±2.29 | 11.69 | 7.29 | **6.78** | 3.09x slower | 1,680.06 KB | 0.08 / 0.00 / 0.00 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Failed | 1/100 | 237.41 | ±— | — | 237.41 | **237.41** | 108.32x slower | 2,150.06 KB | 0.00 / 0.00 / 0.00 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 100/100 | 7.50 | ±0.15 | 0.77 | 7.39 | **7.07** | 3.23x slower | 1,680.06 KB | 0.08 / 0.00 / 0.00 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 100/100 | 1.91 | ±0.07 | 0.38 | 1.98 | **1.39** | 1.58x faster | 8,164.27 KB | 0.81 / 0.00 / 0.00 |

### Insert — 10,000 records

| Provider | Status | Samples | Mean (ms) | Error 95% CI | StdDev (ms) | Median (ms) | Best of last ≤20 (ms) | Ratio vs ArrayTable | Allocated / sample | Gen0 / Gen1 / Gen2 |
|:--|:--:|--:|--:|--:|--:|--:|--:|:--|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 100/100 | 7.93 | ±1.41 | 7.19 | 3.88 | **3.51** | baseline | 4,145.80 KB | 0.26 / 0.22 / 0.01 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 100/100 | 49.15 | ±2.94 | 15.00 | 44.66 | **43.16** | 12.30x slower | 16,802.05 KB | 1.03 / 0.31 / 0.05 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Failed | 1/100 | 2,296.62 | ±— | — | 2,296.62 | **2,296.62** | 654.55x slower | 21,690.97 KB | 2.00 / 1.00 / 0.00 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 100/100 | 50.70 | ±2.53 | 12.92 | 45.10 | **42.98** | 12.25x slower | 16,802.05 KB | 1.03 / 0.31 / 0.05 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 100/100 | 118.14 | ±0.91 | 4.66 | 116.80 | **114.23** | 32.56x slower | 784,768.23 KB | 193.32 / 183.32 / 179.34 |

### Insert — 1,000,000 records

| Provider | Status | Samples | Mean (ms) | Error 95% CI | StdDev (ms) | Median (ms) | Best of last ≤20 (ms) | Ratio vs ArrayTable | Allocated / sample | Gen0 / Gen1 / Gen2 |
|:--|:--:|--:|--:|--:|--:|--:|--:|:--|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | TimedOut | 67/100 | 1,198.61 | ±15.73 | 65.69 | 1,198.46 | **1,114.41** | baseline | 414,552.22 KB | 28.15 / 26.69 / 2.70 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | TimedOut | 9/100 | 7,985.50 | ±798.01 | 1,221.44 | 8,057.09 | **6,034.64** | 5.42x slower | 1,683,330.41 KB | 106.22 / 28.56 / 3.56 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | TimedOut | 0/100 | — | ±— | — | — | **—** | — | — KB | — / — / — |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | TimedOut | 11/100 | 5,956.50 | ±211.90 | 358.56 | 5,798.44 | **5,590.64** | 5.02x slower | 1,682,670.57 KB | 105.73 / 28.00 / 3.00 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | TimedOut | 0/100 | — | ±— | — | — | **—** | — | — KB | — / — / — |

---

## Read and verify Performance

Each sample reads N keys and verifies both key and payload. The same seeded dataset is reused, so this is a warm-cache read test.

### Read and verify — 100 records

| Provider | Status | Samples | Mean (ms) | Error 95% CI | StdDev (ms) | Median (ms) | Best of last ≤20 (ms) | Ratio vs ArrayTable | Allocated / sample | Gen0 / Gen1 / Gen2 |
|:--|:--:|--:|--:|--:|--:|--:|--:|:--|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 100/100 | 0.02 | ±0.00 | 0.01 | 0.02 | **0.01** | baseline | 7.86 KB | 0.00 / 0.00 / 0.00 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 100/100 | 0.19 | ±0.02 | 0.12 | 0.18 | **0.10** | 7.18x slower | 164.89 KB | 0.01 / 0.00 / 0.00 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 100/100 | 2.01 | ±0.05 | 0.26 | 1.99 | **1.83** | 127.30x slower | 215.67 KB | 0.01 / 0.00 / 0.00 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 100/100 | 0.18 | ±0.02 | 0.12 | 0.17 | **0.10** | 7.17x slower | 164.89 KB | 0.01 / 0.00 / 0.00 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 100/100 | 0.02 | ±0.00 | 0.01 | 0.02 | **0.02** | 1.58x slower | 7.86 KB | 0.00 / 0.00 / 0.00 |

### Read and verify — 1,000 records

| Provider | Status | Samples | Mean (ms) | Error 95% CI | StdDev (ms) | Median (ms) | Best of last ≤20 (ms) | Ratio vs ArrayTable | Allocated / sample | Gen0 / Gen1 / Gen2 |
|:--|:--:|--:|--:|--:|--:|--:|--:|:--|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 100/100 | 0.19 | ±0.03 | 0.18 | 0.16 | **0.14** | baseline | 78.17 KB | 0.00 / 0.00 / 0.00 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 100/100 | 1.07 | ±0.07 | 0.33 | 0.95 | **0.89** | 6.21x slower | 1,648.48 KB | 0.10 / 0.01 / 0.00 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Failed | 0/100 | — | ±— | — | — | **—** | — | — KB | — / — / — |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 100/100 | 1.02 | ±0.06 | 0.33 | 0.92 | **0.86** | 6.04x slower | 1,648.48 KB | 0.10 / 0.01 / 0.00 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 100/100 | 0.18 | ±0.03 | 0.16 | 0.17 | **0.11** | 1.28x faster | 78.17 KB | 0.01 / 0.00 / 0.00 |

### Read and verify — 10,000 records

| Provider | Status | Samples | Mean (ms) | Error 95% CI | StdDev (ms) | Median (ms) | Best of last ≤20 (ms) | Ratio vs ArrayTable | Allocated / sample | Gen0 / Gen1 / Gen2 |
|:--|:--:|--:|--:|--:|--:|--:|--:|:--|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 100/100 | 1.42 | ±0.17 | 0.87 | 1.24 | **1.20** | baseline | 781.30 KB | 0.05 / 0.01 / 0.00 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 100/100 | 12.29 | ±0.57 | 2.89 | 12.94 | **12.97** | 10.80x slower | 16,484.42 KB | 1.01 / 0.02 / 0.01 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Failed | 0/100 | — | ±— | — | — | **—** | — | — KB | — / — / — |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 100/100 | 10.92 | ±0.60 | 3.04 | 10.33 | **10.07** | 8.39x slower | 16,484.42 KB | 1.01 / 0.02 / 0.01 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 100/100 | 1.26 | ±0.07 | 0.35 | 1.17 | **1.12** | 1.07x faster | 781.30 KB | 0.04 / 0.00 / 0.00 |

### Read and verify — 1,000,000 records

| Provider | Status | Samples | Mean (ms) | Error 95% CI | StdDev (ms) | Median (ms) | Best of last ≤20 (ms) | Ratio vs ArrayTable | Allocated / sample | Gen0 / Gen1 / Gen2 |
|:--|:--:|--:|--:|--:|--:|--:|--:|:--|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 100/100 | 35.70 | ±4.98 | 25.41 | 32.59 | **32.63** | baseline | 78,125.05 KB | 4.79 / 0.02 / 0.00 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 100/100 | 534.02 | ±9.62 | 49.08 | 525.51 | **518.00** | 15.88x slower | 1,648,437.55 KB | 100.93 / 0.07 / 0.01 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | TimedOut | 0/100 | — | ±— | — | — | **—** | — | — KB | — / — / — |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 100/100 | 534.59 | ±9.41 | 48.01 | 531.18 | **506.88** | 15.54x slower | 1,648,437.55 KB | 100.92 / 0.07 / 0.01 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | TimedOut | 0/100 | — | ±— | — | — | **—** | — | — KB | — / — / — |

---

## Update Performance

Each sample updates N records. Values are restored outside the timed section before the next sample.

### Update — 100 records

| Provider | Status | Samples | Mean (ms) | Error 95% CI | StdDev (ms) | Median (ms) | Best of last ≤20 (ms) | Ratio vs ArrayTable | Allocated / sample | Gen0 / Gen1 / Gen2 |
|:--|:--:|--:|--:|--:|--:|--:|--:|:--|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 100/100 | 0.54 | ±0.33 | 1.67 | 0.30 | **0.27** | baseline | 303.95 KB | 0.01 / 0.00 / 0.00 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 100/100 | 1.84 | ±0.05 | 0.23 | 1.72 | **1.78** | 6.48x slower | 817.43 KB | 0.04 / 0.00 / 0.00 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 100/100 | 21.80 | ±1.97 | 10.03 | 19.66 | **18.46** | 67.22x slower | 891.47 KB | 0.07 / 0.00 / 0.00 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 100/100 | 1.81 | ±0.04 | 0.19 | 1.74 | **1.84** | 6.68x slower | 817.43 KB | 0.03 / 0.00 / 0.00 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 100/100 | 0.31 | ±0.03 | 0.14 | 0.26 | **0.25** | 1.09x faster | 303.95 KB | 0.01 / 0.00 / 0.00 |

### Update — 1,000 records

| Provider | Status | Samples | Mean (ms) | Error 95% CI | StdDev (ms) | Median (ms) | Best of last ≤20 (ms) | Ratio vs ArrayTable | Allocated / sample | Gen0 / Gen1 / Gen2 |
|:--|:--:|--:|--:|--:|--:|--:|--:|:--|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 100/100 | 3.75 | ±0.19 | 0.98 | 3.44 | **2.61** | baseline | 3,039.11 KB | 0.20 / 0.01 / 0.00 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 100/100 | 19.02 | ±0.86 | 4.36 | 19.83 | **9.48** | 3.63x slower | 8,185.05 KB | 0.55 / 0.04 / 0.01 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 100/100 | 219.92 | ±11.22 | 57.26 | 197.39 | **192.30** | 73.61x slower | 8,928.64 KB | 0.61 / 0.00 / 0.00 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 100/100 | 19.20 | ±0.95 | 4.84 | 20.40 | **9.71** | 3.72x slower | 8,185.05 KB | 0.55 / 0.04 / 0.01 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 100/100 | 3.18 | ±0.12 | 0.62 | 3.34 | **2.06** | 1.27x faster | 3,039.11 KB | 0.23 / 0.00 / 0.00 |

### Update — 10,000 records

| Provider | Status | Samples | Mean (ms) | Error 95% CI | StdDev (ms) | Median (ms) | Best of last ≤20 (ms) | Ratio vs ArrayTable | Allocated / sample | Gen0 / Gen1 / Gen2 |
|:--|:--:|--:|--:|--:|--:|--:|--:|:--|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 100/100 | 20.77 | ±1.70 | 8.69 | 16.43 | **13.81** | baseline | 30,390.67 KB | 1.85 / 0.01 / 0.00 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 100/100 | 109.08 | ±4.86 | 24.81 | 102.31 | **100.46** | 7.28x slower | 81,866.79 KB | 5.20 / 1.45 / 0.41 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | TimedOut | 23/100 | 2,612.09 | ±141.61 | 346.49 | 2,528.79 | **2,152.20** | 155.89x slower | 89,290.08 KB | 7.91 / 3.39 / 1.22 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 100/100 | 107.75 | ±4.40 | 22.46 | 102.33 | **98.36** | 7.12x slower | 81,866.78 KB | 5.15 / 1.41 / 0.47 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 100/100 | 17.41 | ±1.50 | 7.65 | 12.98 | **11.56** | 1.19x faster | 30,390.67 KB | 1.86 / 0.00 / 0.00 |

### Update — 1,000,000 records

| Provider | Status | Samples | Mean (ms) | Error 95% CI | StdDev (ms) | Median (ms) | Best of last ≤20 (ms) | Ratio vs ArrayTable | Allocated / sample | Gen0 / Gen1 / Gen2 |
|:--|:--:|--:|--:|--:|--:|--:|--:|:--|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | TimedOut | 34/100 | 1,726.08 | ±36.23 | 107.79 | 1,684.00 | **1,627.61** | baseline | 3,039,062.55 KB | 186.24 / 46.71 / 0.21 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | TimedOut | 6/100 | 10,247.15 | ±161.84 | 202.26 | 10,212.97 | **10,028.53** | 6.16x slower | 8,182,697.61 KB | 501.33 / 139.83 / 0.50 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | TimedOut | 0/100 | — | ±— | — | — | **—** | — | — KB | — / — / — |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | TimedOut | 6/100 | 10,244.37 | ±200.73 | 250.86 | 10,233.20 | **9,871.20** | 6.06x slower | 8,182,697.60 KB | 501.33 / 139.83 / 0.50 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | TimedOut | 0/100 | — | ±— | — | — | **—** | — | — KB | — / — / — |

---

## Delete Performance

Each sample deletes N records in descending key order. The table is repopulated outside the timed section before the next sample.

### Delete — 100 records

| Provider | Status | Samples | Mean (ms) | Error 95% CI | StdDev (ms) | Median (ms) | Best of last ≤20 (ms) | Ratio vs ArrayTable | Allocated / sample | Gen0 / Gen1 / Gen2 |
|:--|:--:|--:|--:|--:|--:|--:|--:|:--|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 100/100 | 0.18 | ±0.01 | 0.03 | 0.17 | **0.16** | baseline | 19.58 KB | 0.00 / 0.00 / 0.00 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 100/100 | 0.73 | ±0.03 | 0.15 | 0.69 | **0.64** | 4.00x slower | 179.73 KB | 0.01 / 0.00 / 0.00 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 100/100 | 31.58 | ±5.14 | 26.22 | 22.85 | **19.58** | 121.39x slower | 271.14 KB | 0.02 / 0.00 / 0.00 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 100/100 | 0.69 | ±0.03 | 0.13 | 0.69 | **0.63** | 3.90x slower | 179.73 KB | 0.01 / 0.00 / 0.00 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 100/100 | 0.17 | ±0.03 | 0.13 | 0.15 | **0.12** | 1.39x faster | 99.27 KB | 0.01 / 0.00 / 0.00 |

### Delete — 1,000 records

| Provider | Status | Samples | Mean (ms) | Error 95% CI | StdDev (ms) | Median (ms) | Best of last ≤20 (ms) | Ratio vs ArrayTable | Allocated / sample | Gen0 / Gen1 / Gen2 |
|:--|:--:|--:|--:|--:|--:|--:|--:|:--|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 100/100 | 2.28 | ±0.14 | 0.70 | 2.04 | **1.51** | baseline | 195.36 KB | 0.02 / 0.01 / 0.00 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 100/100 | 8.09 | ±0.17 | 0.86 | 8.09 | **7.70** | 5.11x slower | 1,796.92 KB | 0.14 / 0.01 / 0.00 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Failed | 0/100 | — | ±— | — | — | **—** | — | — KB | — / — / — |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 100/100 | 7.56 | ±0.06 | 0.32 | 7.55 | **7.42** | 4.93x slower | 1,796.92 KB | 0.14 / 0.01 / 0.00 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 100/100 | 2.04 | ±0.08 | 0.42 | 2.03 | **1.70** | 1.13x slower | 8,023.48 KB | 0.17 / 0.01 / 0.00 |

### Delete — 10,000 records

| Provider | Status | Samples | Mean (ms) | Error 95% CI | StdDev (ms) | Median (ms) | Best of last ≤20 (ms) | Ratio vs ArrayTable | Allocated / sample | Gen0 / Gen1 / Gen2 |
|:--|:--:|--:|--:|--:|--:|--:|--:|:--|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 100/100 | 8.15 | ±1.63 | 8.32 | 4.28 | **3.89** | baseline | 1,953.17 KB | 0.11 / 0.07 / 0.00 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 100/100 | 55.32 | ±3.35 | 17.08 | 48.44 | **39.99** | 10.28x slower | 17,968.80 KB | 1.09 / 0.39 / 0.07 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Failed | 0/100 | — | ±— | — | — | **—** | — | — KB | — / — / — |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 100/100 | 49.44 | ±2.68 | 13.66 | 44.12 | **42.47** | 10.91x slower | 17,968.80 KB | 1.09 / 0.39 / 0.07 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 100/100 | 110.71 | ±0.81 | 4.12 | 109.80 | **106.30** | 27.31x slower | 783,359.42 KB | 192.00 / 180.69 / 179.00 |

### Delete — 1,000,000 records

| Provider | Status | Samples | Mean (ms) | Error 95% CI | StdDev (ms) | Median (ms) | Best of last ≤20 (ms) | Ratio vs ArrayTable | Allocated / sample | Gen0 / Gen1 / Gen2 |
|:--|:--:|--:|--:|--:|--:|--:|--:|:--|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | TimedOut | 65/100 | 612.75 | ±10.92 | 44.90 | 602.31 | **580.66** | baseline | 195,312.55 KB | 12.00 / 1.08 / 0.02 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | TimedOut | 11/100 | 4,624.00 | ±116.04 | 196.36 | 4,527.26 | **4,493.26** | 7.74x slower | 1,796,875.05 KB | 110.00 / 1.00 / 0.00 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | TimedOut | 0/100 | — | ±— | — | — | **—** | — | — KB | — / — / — |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | TimedOut | 11/100 | 4,644.09 | ±34.95 | 59.15 | 4,625.77 | **4,592.85** | 7.91x slower | 1,796,875.05 KB | 110.00 / 1.00 / 0.00 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | TimedOut | 0/100 | — | ±— | — | — | **—** | — | — KB | — / — / — |

---

## CRUD Code Executed

### Insert

```csharp
private static void InsertRecords(Table<BenchmarkRecord, int> table, int count)
{
    for (var key = 0; key < count; key++)
    {
        var currentKey = key;
        table.Insert(value =>
        {
            value.Id = currentKey;
            value.Payload = InitialPayload;
        });
    }
}
```

### Read and verify

```csharp
private static long ReadAndVerifyRecords(Table<BenchmarkRecord, int> table, int count)
{
    long checksum = 0;
    for (var key = 0; key < count; key++)
    {
        var value = table.GetItem(key).Value;
        if (value.Id != key || value.Payload != InitialPayload)
            throw new InvalidOperationException($"Read verification failed for key {key}.");
        checksum += value.Id;
    }
    return checksum;
}
```

### Update

```csharp
private static void UpdateRecords(Table<BenchmarkRecord, int> table, int count)
{
    for (var key = 0; key < count; key++)
        table.Update(key, value => value.Payload = UpdatedPayload);
}
```

### Delete

```csharp
private static void DeleteRecords(Table<BenchmarkRecord, int> table, int count)
{
    for (var key = count - 1; key >= 0; key--)
        table.Delete(key);
}
```

These methods are maintained in the [executed benchmark source](https://github.com/rootflood/Incs/blob/main/Benchmarks/Datawork/DatabaseProviders/Program.cs).

---

## Measurement Method

- One test means one provider + one record count + one CRUD operation.
- Each independent process has a hard 120-second wall-clock limit, including warm-up, data preparation/reset, JSON persistence, and cleanup. Build time is excluded.
- Each test attempts up to 100 samples. The official best-time metric is the minimum of the last up to 20 completed samples. If fewer than 20 samples complete, all available completed samples are used and the count is shown.
- Mean, median, sample standard deviation, and approximate 95% confidence half-width use all completed samples. The interval is 1.96 × StdDev / square-root(n), a normal approximation rather than BenchmarkDotNet's outlier-adjusted interval.
- Ratio compares best-of-tail time against ArrayTable for the same operation and record count.
- Allocated/sample is managed allocation on the executing thread. Native allocations and allocations on provider-owned background threads are not included.
- Gen0/Gen1/Gen2 are average GC collection-count deltas per measured sample.
- Preparation and reset are excluded from operation timings but count toward the 120-second wall-clock limit; preparation time is also available in the CSV.
- Read uses the same seeded data repeatedly and therefore measures warm-cache behavior, not cold-start I/O.

The report follows the section/table presentation style of the [BLite benchmark report](https://github.com/EntglDb/BLite/blob/main/BENCHMARKS.md). It uses the data providers and workload available in Monsajem_Incs; the sampler is custom and is not BenchmarkDotNet.

---

## Benchmark Environment

| Metric | Value |
|:--|:--|
| OS | Microsoft Windows 10.0.26100 |
| CPU | AMD EPYC 9V74 80-Core Processor                 |
| Logical processors | 4 |
| RAM | 15.99 GB |
| Runtime | .NET 8.0.34 |
| Configuration | Release / Optimize=true |
| Execution | One runner, one process at a time |
| Automatic triggers | Disabled; workflow_dispatch only |

## Running Benchmarks

Open the [database performance workflow](https://github.com/rootflood/Incs/actions/workflows/database-performance.yml), select **Run workflow**, choose a branch, and start it. The optional run description is copied into this report.

```bash
gh workflow run database-performance.yml --ref main
```

Raw per-test JSON, this Markdown report, and the CSV summary are uploaded as one workflow artifact. The latest Markdown and CSV reports are committed to the selected branch.

## Results Summary

- Expected independent tests: **80**
- Passed: **56**
- Timed out: **18**
- Failed: **6**
- Missing: **0**

### Failed, timed-out, or missing tests

- **ArrayTable / 1,000,000 / Insert:** TimedOut. Hard timeout: this provider/count/operation test was stopped after 120 seconds. Completed samples are retained.
- **ArrayTable / 1,000,000 / Update:** TimedOut. Hard timeout: this provider/count/operation test was stopped after 120 seconds. Completed samples are retained.
- **ArrayTable / 1,000,000 / Delete:** TimedOut. Hard timeout: this provider/count/operation test was stopped after 120 seconds. Completed samples are retained.
- **DirectoryTable / 1,000,000 / Insert:** TimedOut. Hard timeout: this provider/count/operation test was stopped after 120 seconds. Completed samples are retained.
- **DirectoryTable / 1,000,000 / Update:** TimedOut. Hard timeout: this provider/count/operation test was stopped after 120 seconds. Completed samples are retained.
- **DirectoryTable / 1,000,000 / Delete:** TimedOut. Hard timeout: this provider/count/operation test was stopped after 120 seconds. Completed samples are retained.
- **KeyValue.DirBased.Table / 1,000 / Insert:** Failed. System.IO.FileNotFoundException: Could not find file 'C:\Users\runneradmin\AppData\Local\Temp\Monsajem-Incs-DatabaseBenchmarks\c523a566a28648ca890d5f52dbd94b68\measured\keyvalue-dirbased-34588fadbc414c1ab8966c835d1980e1\V\ZwMAAA=='.  File name: 'C:\Users\runneradmin\AppData\Local\Temp\Monsajem-Incs-DatabaseBenchmarks\c523a566a28648ca890d5f52dbd94b68\measured\keyvalue-dirbased-34588fadbc414c1ab8966c835d1980e1\V\ZwMAAA=='     at Microsoft.Win32.SafeHandles.SafeFileHandle.CreateFile(String fullPath
- **KeyValue.DirBased.Table / 1,000 / Read and verify:** Failed. System.InvalidOperationException: Read verification failed for key 0.     at Program.ReadAndVerifyRecords(Table`2 table, Int32 count) in D:\a\Incs\Incs\Benchmarks\Datawork\DatabaseProviders\Program.cs:line 254     at Program.MeasureOperation(String operation, Table`2 table, Int32 count) in D:\a\Incs\Incs\Benchmarks\Datawork\DatabaseProviders\Program.cs:line 209     at Program.RunBenchmark(BenchmarkResult result, String output) in D:\a\Incs\Incs\Benchmarks\Datawork\DatabaseProviders\Program.cs:li
- **KeyValue.DirBased.Table / 1,000 / Delete:** Failed. System.IO.FileNotFoundException: Could not find file 'C:\Users\runneradmin\AppData\Local\Temp\Monsajem-Incs-DatabaseBenchmarks\fcde5b8ac1974fcbaed97afd09b15f44\measured\keyvalue-dirbased-64212b13f1d14566ad3bf6c3d2fa9152\V\ZwMAAA=='.  File name: 'C:\Users\runneradmin\AppData\Local\Temp\Monsajem-Incs-DatabaseBenchmarks\fcde5b8ac1974fcbaed97afd09b15f44\measured\keyvalue-dirbased-64212b13f1d14566ad3bf6c3d2fa9152\V\ZwMAAA=='     at Microsoft.Win32.SafeHandles.SafeFileHandle.CreateFile(String fullPath
- **KeyValue.DirBased.Table / 10,000 / Insert:** Failed. System.IO.FileNotFoundException: Could not find file 'C:\Users\runneradmin\AppData\Local\Temp\Monsajem-Incs-DatabaseBenchmarks\7a7d5caf3965411cb5d7d09350f909e2\measured\keyvalue-dirbased-c73bac88b0ec43d3b64ab6adca241230\V\ZyYAAA=='.  File name: 'C:\Users\runneradmin\AppData\Local\Temp\Monsajem-Incs-DatabaseBenchmarks\7a7d5caf3965411cb5d7d09350f909e2\measured\keyvalue-dirbased-c73bac88b0ec43d3b64ab6adca241230\V\ZyYAAA=='     at Microsoft.Win32.SafeHandles.SafeFileHandle.CreateFile(String fullPath
- **KeyValue.DirBased.Table / 10,000 / Read and verify:** Failed. System.InvalidOperationException: Read verification failed for key 0.     at Program.ReadAndVerifyRecords(Table`2 table, Int32 count) in D:\a\Incs\Incs\Benchmarks\Datawork\DatabaseProviders\Program.cs:line 254     at Program.MeasureOperation(String operation, Table`2 table, Int32 count) in D:\a\Incs\Incs\Benchmarks\Datawork\DatabaseProviders\Program.cs:line 209     at Program.RunBenchmark(BenchmarkResult result, String output) in D:\a\Incs\Incs\Benchmarks\Datawork\DatabaseProviders\Program.cs:li
- **KeyValue.DirBased.Table / 10,000 / Update:** TimedOut. Hard timeout: this provider/count/operation test was stopped after 120 seconds. Completed samples are retained.
- **KeyValue.DirBased.Table / 10,000 / Delete:** Failed. System.IO.FileNotFoundException: Could not find file 'C:\Users\runneradmin\AppData\Local\Temp\Monsajem-Incs-DatabaseBenchmarks\9bf111f9f9744cd0b7ca0a8fdc5e9afe\measured\keyvalue-dirbased-8ad39a6781ac4fb5a13ab7a37720a020\V\ZyYAAA=='.  File name: 'C:\Users\runneradmin\AppData\Local\Temp\Monsajem-Incs-DatabaseBenchmarks\9bf111f9f9744cd0b7ca0a8fdc5e9afe\measured\keyvalue-dirbased-8ad39a6781ac4fb5a13ab7a37720a020\V\ZyYAAA=='     at Microsoft.Win32.SafeHandles.SafeFileHandle.CreateFile(String fullPath
- **KeyValue.DirBased.Table / 1,000,000 / Insert:** TimedOut. Hard timeout: this provider/count/operation test was stopped after 120 seconds. Completed samples are retained.
- **KeyValue.DirBased.Table / 1,000,000 / Read and verify:** TimedOut. Hard timeout: this provider/count/operation test was stopped after 120 seconds. Completed samples are retained.
- **KeyValue.DirBased.Table / 1,000,000 / Update:** TimedOut. Hard timeout: this provider/count/operation test was stopped after 120 seconds. Completed samples are retained.
- **KeyValue.DirBased.Table / 1,000,000 / Delete:** TimedOut. Hard timeout: this provider/count/operation test was stopped after 120 seconds. Completed samples are retained.
- **StreamTable / 1,000,000 / Insert:** TimedOut. Hard timeout: this provider/count/operation test was stopped after 120 seconds. Completed samples are retained.
- **StreamTable / 1,000,000 / Update:** TimedOut. Hard timeout: this provider/count/operation test was stopped after 120 seconds. Completed samples are retained.
- **StreamTable / 1,000,000 / Delete:** TimedOut. Hard timeout: this provider/count/operation test was stopped after 120 seconds. Completed samples are retained.
- **CDNTable / 1,000,000 / Insert:** TimedOut. Hard timeout: this provider/count/operation test was stopped after 120 seconds. Completed samples are retained.
- **CDNTable / 1,000,000 / Read and verify:** TimedOut. Hard timeout: this provider/count/operation test was stopped after 120 seconds. Completed samples are retained.
- **CDNTable / 1,000,000 / Update:** TimedOut. Hard timeout: this provider/count/operation test was stopped after 120 seconds. Completed samples are retained.
- **CDNTable / 1,000,000 / Delete:** TimedOut. Hard timeout: this provider/count/operation test was stopped after 120 seconds. Completed samples are retained.

## Scope Notes

- KeyValue.WebStorageBased.Table is not executed here because it requires browser WebAssembly DOM Storage.
- DatabaseInterface is the shared table abstraction, not a standalone storage provider.
- CDNTable uses an in-memory DataRegister in this benchmark; no network/CDN throughput is measured.
- Compare reports only when runner image, runtime, commit, record shape, operation, and record count are comparable.
