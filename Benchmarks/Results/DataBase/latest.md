# Incs Database Performance Benchmarks

> **Last Updated:** 2026-12-30 11:35:31 UTC
> **Platform:** Microsoft Windows 10.0.26100
> **Runtime:** .NET 8.0.34
> **CPU:** AMD EPYC 7763 64-Core Processor                
> **RAM:** 15.99 GB
> **Logical processors:** 4
> **Commit:** [ba7f1dc57e956ead126eb89887f85c5dbaa1a224](https://github.com/rootflood/Incs/commit/ba7f1dc57e956ead126eb89887f85c5dbaa1a224)
> **Workflow run:** [52738961531](https://github.com/rootflood/Incs/actions/runs/52738961531)
> **Run note:** —

---

## Overview

This benchmark compares five Monsajem_Incs database providers. For each provider and dataset size, the runner attempts to prepare exactly Count records. If initial seeding reaches the five-minute limit, that provider/count run is recorded as PreparationTimedOut and skipped. A successfully prepared table then receives four measured stages in this order: FindItem, Update, Insert, Delete. Each stage measures 20 individual actions against records distributed across the original dataset.

### Key Takeaways

- **FindItem_1:** 100: fastest **CDNTable** (0.000400 ms/action); slowest **KeyValue.DirBased.Table** (0.185700 ms/action); 1,000: fastest **CDNTable** (0.000700 ms/action); slowest **KeyValue.DirBased.Table** (0.199300 ms/action); 10,000: fastest **CDNTable** (0.000400 ms/action); slowest **KeyValue.DirBased.Table** (0.232700 ms/action); 100,000: fastest **CDNTable** (0.001500 ms/action); slowest **KeyValue.DirBased.Table** (0.222300 ms/action); 1,000,000: fastest **ArrayTable** (0.003600 ms/action); slowest **DirectoryTable** (0.119500 ms/action)
- **Update_2:** 100: fastest **CDNTable** (0.003600 ms/action); slowest **KeyValue.DirBased.Table** (0.629700 ms/action); 1,000: fastest **CDNTable** (0.004400 ms/action); slowest **KeyValue.DirBased.Table** (0.580900 ms/action); 10,000: fastest **CDNTable** (0.003400 ms/action); slowest **KeyValue.DirBased.Table** (0.775700 ms/action); 100,000: fastest **CDNTable** (0.004600 ms/action); slowest **KeyValue.DirBased.Table** (0.616700 ms/action); 1,000,000: fastest **ArrayTable** (0.007000 ms/action); slowest **StreamTable** (4.513600 ms/action)
- **Insert_3:** 100: fastest **CDNTable** (0.001600 ms/action); slowest **KeyValue.DirBased.Table** (0.511300 ms/action); 1,000: fastest **CDNTable** (0.004400 ms/action); slowest **KeyValue.DirBased.Table** (3.811400 ms/action); 10,000: fastest **ArrayTable** (0.006300 ms/action); slowest **CDNTable** (2.110200 ms/action); 100,000: fastest **ArrayTable** (0.002000 ms/action); slowest **CDNTable** (0.707800 ms/action); 1,000,000: fastest **ArrayTable** (0.003300 ms/action); slowest **StreamTable** (0.125600 ms/action)
- **Delete_4:** 100: fastest **CDNTable** (0.002100 ms/action); slowest **KeyValue.DirBased.Table** (0.332400 ms/action); 1,000: fastest **CDNTable** (0.005200 ms/action); slowest **KeyValue.DirBased.Table** (0.362200 ms/action); 10,000: fastest **ArrayTable** (0.008800 ms/action); slowest **CDNTable** (0.815100 ms/action); 100,000: fastest **ArrayTable** (0.004500 ms/action); slowest **CDNTable** (0.751900 ms/action); 1,000,000: fastest **ArrayTable** (0.007000 ms/action); slowest **DirectoryTable** (0.080400 ms/action)

- **Operation stages:** 92 passed, 0 failed, 8 timed out during preparation, 0 incomplete, 0 missing out of 100.
- **Dataset preparations:** 25 provider/count runs; each measured database is filled only once.
- **Provider/count run outcomes:** 23 passed, 0 failed, 2 preparation timeouts, 0 incomplete, 0 missing.
- **Execution:** manual dispatch only; one Windows runner; one process at a time; no parallel provider/count tests. Initial seeding is limited to five minutes per provider/count pair.

---

## Benchmark Record Schema

The tested type is the benchmark's own BenchmarkRecord class (not a Person entity):

```csharp
private sealed class BenchmarkRecord
{
    public int Id;
    public string Payload;
}
```

- Id: sparse, even integer key: 0, 2, 4, ... 2 × (Count - 1).
- Payload: same fixed-length initial string for seeded rows; Update and Insert use different contents of exactly the same length.
- Insert adds 20 odd IDs, each positioned between seeded even IDs in one of 20 distributed regions.
- Delete removes 20 different seeded even-key rows, leaving the final row count equal to the original Count.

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

## FindItem_1 Performance

Twenty key lookups using GetItemOrDefaultItem(key). Each key is selected from a different equal-width region of the seeded table.

### 100 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 100 | 20/20 | 0.000700 / 0.093400 | 1,428,571.4 / 10,706.6 | 0.070 / 9.340 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 100 | 20/20 | 0.001500 / 0.089800 | 666,666.7 / 11,135.9 | 0.150 / 8.980 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 100 | 20/20 | 0.060500 / 0.185700 | 16,528.9 / 5,385.0 | 6.050 / 18.570 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 100 | 20/20 | 0.001800 / 0.099700 | 555,555.6 / 10,030.1 | 0.180 / 9.970 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 100 | 20/20 | 0.000400 / 0.064200 | 2,500,000.0 / 15,576.3 | 0.040 / 6.420 |

### 1,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 1,000 | 20/20 | 0.001800 / 0.099900 | 555,555.6 / 10,010.0 | 1.800 / 99.900 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 1,000 | 20/20 | 0.004500 / 0.103000 | 222,222.2 / 9,708.7 | 4.500 / 103.000 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 1,000 | 20/20 | 0.056300 / 0.199300 | 17,762.0 / 5,017.6 | 56.300 / 199.300 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 1,000 | 20/20 | 0.005000 / 0.098200 | 200,000.0 / 10,183.3 | 5.000 / 98.200 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 1,000 | 20/20 | 0.000700 / 0.064900 | 1,428,571.4 / 15,408.3 | 0.700 / 64.900 |

### 10,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 10,000 | 20/20 | 0.002500 / 0.111100 | 400,000.0 / 9,000.9 | 25.000 / 1,111.000 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 10,000 | 20/20 | 0.004800 / 0.095500 | 208,333.3 / 10,471.2 | 48.000 / 955.000 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 10,000 | 20/20 | 0.061400 / 0.232700 | 16,286.6 / 4,297.4 | 614.000 / 2,327.000 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 10,000 | 20/20 | 0.005300 / 0.094900 | 188,679.2 / 10,537.4 | 53.000 / 949.000 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 10,000 | 20/20 | 0.000400 / 0.068100 | 2,500,000.0 / 14,684.3 | 4.000 / 681.000 |

### 100,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 100,000 | 20/20 | 0.001800 / 0.112000 | 555,555.6 / 8,928.6 | 180.000 / 11,200.000 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 100,000 | 20/20 | 0.007500 / 0.113900 | 133,333.3 / 8,779.6 | 750.000 / 11,390.000 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 100,000 | 20/20 | 0.061700 / 0.222300 | 16,207.5 / 4,498.4 | 6,170.000 / 22,230.000 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 100,000 | 20/20 | 0.009200 / 0.137000 | 108,695.7 / 7,299.3 | 920.000 / 13,700.000 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 100,000 | 20/20 | 0.001500 / 0.075600 | 666,666.7 / 13,227.5 | 150.000 / 7,560.000 |

### 1,000,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 1,000,000 | 20/20 | 0.003600 / 0.076200 | 277,777.8 / 13,123.4 | 3,600.000 / 76,200.000 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 1,000,000 | 20/20 | 0.009600 / 0.119500 | 104,166.7 / 8,368.2 | 9,600.000 / 119,500.000 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | PreparationTimedOut | 1,000,000 | 0/20 | — / — | — / — | — / — |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 1,000,000 | 20/20 | 0.010000 / 0.113900 | 100,000.0 / 8,779.6 | 10,000.000 / 113,900.000 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | PreparationTimedOut | 1,000,000 | 0/20 | — / — | — / — | — / — |

---

## Update_2 Performance

Twenty updates to distributed, distinct seeded records. The new payload remains in place for the later stages; it is not restored by refilling the table.

### 100 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 100 | 20/20 | 0.005400 / 0.186400 | 185,185.2 / 5,364.8 | 0.540 / 18.640 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 100 | 20/20 | 0.022100 / 0.159600 | 45,248.9 / 6,265.7 | 2.210 / 15.960 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 100 | 20/20 | 0.379300 / 0.629700 | 2,636.4 / 1,588.1 | 37.930 / 62.970 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 100 | 20/20 | 0.026700 / 0.204200 | 37,453.2 / 4,897.2 | 2.670 / 20.420 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 100 | 20/20 | 0.003600 / 0.138200 | 277,777.8 / 7,235.9 | 0.360 / 13.820 |

### 1,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 1,000 | 20/20 | 0.007800 / 0.208000 | 128,205.1 / 4,807.7 | 7.800 / 208.000 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 1,000 | 20/20 | 0.024800 / 0.167000 | 40,322.6 / 5,988.0 | 24.800 / 167.000 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 1,000 | 20/20 | 0.347800 / 0.580900 | 2,875.2 / 1,721.5 | 347.800 / 580.900 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 1,000 | 20/20 | 0.025300 / 0.172200 | 39,525.7 / 5,807.2 | 25.300 / 172.200 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 1,000 | 20/20 | 0.004400 / 0.116300 | 227,272.7 / 8,598.5 | 4.400 / 116.300 |

### 10,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 10,000 | 20/20 | 0.008800 / 0.192000 | 113,636.4 / 5,208.3 | 88.000 / 1,920.000 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 10,000 | 20/20 | 0.024900 / 0.174800 | 40,160.6 / 5,720.8 | 249.000 / 1,748.000 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 10,000 | 20/20 | 0.374900 / 0.775700 | 2,667.4 / 1,289.2 | 3,749.000 / 7,757.000 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 10,000 | 20/20 | 0.023300 / 0.164300 | 42,918.5 / 6,086.4 | 233.000 / 1,643.000 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 10,000 | 20/20 | 0.003400 / 0.176500 | 294,117.6 / 5,665.7 | 34.000 / 1,765.000 |

### 100,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 100,000 | 20/20 | 0.005300 / 0.130800 | 188,679.2 / 7,645.3 | 530.000 / 13,080.000 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 100,000 | 20/20 | 0.033300 / 0.182900 | 30,030.0 / 5,467.5 | 3,330.000 / 18,290.000 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 100,000 | 20/20 | 0.366500 / 0.616700 | 2,728.5 / 1,621.5 | 36,650.000 / 61,670.000 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 100,000 | 20/20 | 0.032200 / 0.183000 | 31,055.9 / 5,464.5 | 3,220.000 / 18,300.000 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 100,000 | 20/20 | 0.004600 / 0.128600 | 217,391.3 / 7,776.0 | 460.000 / 12,860.000 |

### 1,000,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 1,000,000 | 20/20 | 0.007000 / 0.132100 | 142,857.1 / 7,570.0 | 7,000.000 / 132,100.000 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 1,000,000 | 20/20 | 0.027200 / 4.502900 | 36,764.7 / 222.1 | 27,200.000 / 4,502,900.000 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | PreparationTimedOut | 1,000,000 | 0/20 | — / — | — / — | — / — |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 1,000,000 | 20/20 | 0.026300 / 4.513600 | 38,022.8 / 221.6 | 26,300.000 / 4,513,600.000 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | PreparationTimedOut | 1,000,000 | 0/20 | — / — | — / — | — / — |

---

## Insert_3 Performance

Twenty new records are inserted individually using odd keys interleaved between the seeded even keys, one in each of 20 equal-width regions.

### 100 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 100 | 20/20 | 0.002200 / 0.089500 | 454,545.5 / 11,173.2 | 0.220 / 8.950 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 100 | 20/20 | 0.008700 / 0.129200 | 114,942.5 / 7,739.9 | 0.870 / 12.920 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 100 | 20/20 | 0.285400 / 0.511300 | 3,503.9 / 1,955.8 | 28.540 / 51.130 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 100 | 20/20 | 0.010600 / 0.127300 | 94,339.6 / 7,855.5 | 1.060 / 12.730 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 100 | 20/20 | 0.001600 / 0.127800 | 625,000.0 / 7,824.7 | 0.160 / 12.780 |

### 1,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 1,000 | 20/20 | 0.004600 / 0.130700 | 217,391.3 / 7,651.1 | 4.600 / 130.700 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 1,000 | 20/20 | 0.010100 / 0.131200 | 99,009.9 / 7,622.0 | 10.100 / 131.200 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 1,000 | 20/20 | 0.270300 / 3.811400 | 3,699.6 / 262.4 | 270.300 / 3,811.400 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 1,000 | 20/20 | 0.010400 / 0.162700 | 96,153.8 / 6,146.3 | 10.400 / 162.700 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 1,000 | 20/20 | 0.004400 / 0.106400 | 227,272.7 / 9,398.5 | 4.400 / 106.400 |

### 10,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 10,000 | 20/20 | 0.006300 / 0.142800 | 158,730.2 / 7,002.8 | 63.000 / 1,428.000 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 10,000 | 20/20 | 0.011700 / 0.135600 | 85,470.1 / 7,374.6 | 117.000 / 1,356.000 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 10,000 | 20/20 | 0.289200 / 0.466300 | 3,457.8 / 2,144.5 | 2,892.000 / 4,663.000 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 10,000 | 20/20 | 0.011400 / 0.123200 | 87,719.3 / 8,116.9 | 114.000 / 1,232.000 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 10,000 | 20/20 | 0.010600 / 2.110200 | 94,339.6 / 473.9 | 106.000 / 21,102.000 |

### 100,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 100,000 | 20/20 | 0.002000 / 0.087300 | 500,000.0 / 11,454.8 | 200.000 / 8,730.000 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 100,000 | 20/20 | 0.015700 / 0.123200 | 63,694.3 / 8,116.9 | 1,570.000 / 12,320.000 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 100,000 | 20/20 | 0.294900 / 0.463800 | 3,391.0 / 2,156.1 | 29,490.000 / 46,380.000 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 100,000 | 20/20 | 0.014800 / 0.123600 | 67,567.6 / 8,090.6 | 1,480.000 / 12,360.000 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 100,000 | 20/20 | 0.153500 / 0.707800 | 6,514.7 / 1,412.8 | 15,350.000 / 70,780.000 |

### 1,000,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 1,000,000 | 20/20 | 0.003300 / 0.099400 | 303,030.3 / 10,060.4 | 3,300.000 / 99,400.000 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 1,000,000 | 20/20 | 0.010800 / 0.114100 | 92,592.6 / 8,764.2 | 10,800.000 / 114,100.000 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | PreparationTimedOut | 1,000,000 | 0/20 | — / — | — / — | — / — |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 1,000,000 | 20/20 | 0.011700 / 0.125600 | 85,470.1 / 7,961.8 | 11,700.000 / 125,600.000 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | PreparationTimedOut | 1,000,000 | 0/20 | — / — | — / — | — / — |

---

## Delete_4 Performance

Twenty different distributed seeded even-key records are deleted individually by key in descending region order.

### 100 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 100 | 20/20 | 0.002800 / 0.035600 | 357,142.9 / 28,089.9 | 0.280 / 3.560 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 100 | 20/20 | 0.011500 / 0.094700 | 86,956.5 / 10,559.7 | 1.150 / 9.470 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 100 | 20/20 | 0.228900 / 0.332400 | 4,368.7 / 3,008.4 | 22.890 / 33.240 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 100 | 20/20 | 0.015300 / 0.074000 | 65,359.5 / 13,513.5 | 1.530 / 7.400 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 100 | 20/20 | 0.002100 / 0.035500 | 476,190.5 / 28,169.0 | 0.210 / 3.550 |

### 1,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 1,000 | 20/20 | 0.006900 / 0.062100 | 144,927.5 / 16,103.1 | 6.900 / 62.100 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 1,000 | 20/20 | 0.013700 / 0.062500 | 72,992.7 / 16,000.0 | 13.700 / 62.500 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 1,000 | 20/20 | 0.218600 / 0.362200 | 4,574.6 / 2,760.9 | 218.600 / 362.200 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 1,000 | 20/20 | 0.014500 / 0.081300 | 68,965.5 / 12,300.1 | 14.500 / 81.300 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 1,000 | 20/20 | 0.005200 / 0.041200 | 192,307.7 / 24,271.8 | 5.200 / 41.200 |

### 10,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 10,000 | 20/20 | 0.008800 / 0.065600 | 113,636.4 / 15,243.9 | 88.000 / 656.000 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 10,000 | 20/20 | 0.016300 / 0.064800 | 61,349.7 / 15,432.1 | 163.000 / 648.000 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 10,000 | 20/20 | 0.235000 / 0.433700 | 4,255.3 / 2,305.7 | 2,350.000 / 4,337.000 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 10,000 | 20/20 | 0.015600 / 0.065600 | 64,102.6 / 15,243.9 | 156.000 / 656.000 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 10,000 | 20/20 | 0.010900 / 0.815100 | 91,743.1 / 1,226.8 | 109.000 / 8,151.000 |

### 100,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 100,000 | 20/20 | 0.004500 / 0.038800 | 222,222.2 / 25,773.2 | 450.000 / 3,880.000 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 100,000 | 20/20 | 0.023900 / 0.069500 | 41,841.0 / 14,388.5 | 2,390.000 / 6,950.000 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 100,000 | 20/20 | 0.240500 / 0.334800 | 4,158.0 / 2,986.9 | 24,050.000 / 33,480.000 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 100,000 | 20/20 | 0.024100 / 0.079400 | 41,493.8 / 12,594.5 | 2,410.000 / 7,940.000 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 100,000 | 20/20 | 0.153600 / 0.751900 | 6,510.4 / 1,330.0 | 15,360.000 / 75,190.000 |

### 1,000,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 1,000,000 | 20/20 | 0.007000 / 0.041300 | 142,857.1 / 24,213.1 | 7,000.000 / 41,300.000 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 1,000,000 | 20/20 | 0.020700 / 0.080400 | 48,309.2 / 12,437.8 | 20,700.000 / 80,400.000 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | PreparationTimedOut | 1,000,000 | 0/20 | — / — | — / — | — / — |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 1,000,000 | 20/20 | 0.021600 / 0.070500 | 46,296.3 / 14,184.4 | 21,600.000 / 70,500.000 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | PreparationTimedOut | 1,000,000 | 0/20 | — / — | — / — | — / — |

---

## Measurement Method

1. **Phase 1 — preparation:** create one fresh table for the provider/Count pair and insert exactly Count records. No timing is collected for this setup. This is the only full-table seeding operation for that measured run.
2. **Phase 2 — measured actions:** run exactly 20 actions for each operation, in the fixed order **FindItem_1 → Update_2 → Insert_3 → Delete_4**. All four stages use the same table and the process is not restarted between them.
3. **Distribution:** the initial Count records use even IDs. The key range is split into 20 equal-width regions; FindItem, Update, Insert, and Delete use offsets at 1/5, 2/5, 3/5, and 4/5 of each region. This gives 20 distinct, spread-out samples per operation, with no overlapping targets for Count >= 100.
4. **Per-action timing:** each of the 20 database API calls gets its own high-resolution Stopwatch interval. Timer/counter setup and correctness verification are outside the measured interval. The operation's allocation and GC deltas are also sampled per action.
5. **Best and worst:** Best Action Time is the minimum and Worst Action Time is the maximum of the 20 individual measurements. No sample is silently discarded. Average and median are also included in the CSV.
6. **actions/s:** calculated as 1000 / Action Time (ms). Best throughput uses Best Action Time; Worst throughput uses Worst Action Time.
7. **Job Done:** calculated as Count × Action Time, then shown in milliseconds. It estimates the time to perform that operation once for every record in the table by extrapolating from the 20 distributed samples. It is not a measured full-table duration.
8. **State balance:** Insert adds 20 interleaved odd-key records and Delete removes 20 different seeded even-key records. Therefore the final row count must equal the initial Count. The program verifies the final row count and checks the updated and inserted rows.

### Why the table is not refilled between operations

Each provider/Count pair runs in one process with one measured table. FindItem does not change it; Update changes only the payload; Insert adds 20 odd-key records between existing even-key records; Delete removes 20 different seeded even-key records. The final row count is therefore unchanged, and no operation requires rebuilding the dataset.

### Important interpretation limits

- Count in the output table means the number of records prepared in the database. Measured actions is always 20 for each operation.
- The table reports per-record action latency, not the time for a 20-item batch. Job Done extrapolates that latency to Count items.
- The 20 records are distributed spatially by key/position, but this is a fixed deterministic sample rather than a random sample. It reveals position-dependent cost while keeping comparisons reproducible.
- A best/worst pair describes only these 20 measured actions. It is not a statistical confidence interval and no claim is made that it covers all possible records.
- GetItemOrDefaultItem(key) is the repository's key-lookup API used for the FindItem stage.
- The workload measures warm, already-open tables after a separate small warm-up. It does not measure process startup or cold-start storage latency.
- Managed allocation is measured on the calling thread. Native allocations and provider-owned background-thread allocations may not appear in that value.

Initial dataset seeding is stopped when it reaches five minutes for a provider/count pair. FindItem, Update, Insert, and Delete have no per-test timeout. The GitHub Actions job still has a configured job-level ceiling of 360 minutes for the complete suite.

This report follows the section/table presentation style of the [BLite benchmark report](https://github.com/EntglDb/BLite/blob/main/BENCHMARKS.md). Measurements are performed by this repository's custom harness, not BenchmarkDotNet.

---

## Benchmark Environment

| Metric | Value |
|:--|:--|
| OS | Microsoft Windows 10.0.26100 |
| CPU | AMD EPYC 7763 64-Core Processor                 |
| Logical processors | 4 |
| RAM | 15.99 GB |
| Runtime | .NET 8.0.34 |
| Configuration | Release / Optimize=true |
| Execution | One runner, one process at a time |
| Dataset preparation | Once per provider and Count |
| Initial dataset preparation limit | 5 minutes per provider/count pair |
| Measured operation-stage timeout | None |
| Workflow job timeout | 360 minutes |
| Automatic triggers | Disabled; workflow_dispatch only |

## Running Benchmarks

Open the [database performance workflow](https://github.com/rootflood/Incs/actions/workflows/database-performance.yml), select **Run workflow**, choose a branch, and start it. The optional run description is copied into this report.

```bash
gh workflow run database-performance.yml --ref main
```

Raw per-provider/Count JSON, this Markdown report, and the CSV summary are uploaded as one workflow artifact. The latest Markdown and CSV reports are committed to the selected branch.

## Results Summary

- Expected provider/Count runs: **25**
- Provider/Count runs passed / failed / preparation timeouts / incomplete / missing: **23 / 0 / 2 / 0 / 0**
- Expected operation stages: **100**
- Passed: **92**
- Failed: **0**
- Preparation timed out: **8**
- Incomplete: **0**
- Missing: **0**

### Runs skipped by the preparation time limit

- **KeyValue.DirBased.Table / 1,000,000:** preparation reached the five-minute limit after 282,038 records (300,000.1 ms).
- **CDNTable / 1,000,000:** preparation reached the five-minute limit after 328,285 records (300,000.1 ms).

All operation stages for runs that completed initial preparation passed; 2 provider/count runs were skipped by the preparation time limit.

## Scope Notes

- KeyValue.WebStorageBased.Table is not executed here because it requires browser WebAssembly DOM Storage.
- DatabaseInterface is the shared table API, not a standalone storage provider.
- CDNTable uses an in-memory DataRegister in this benchmark; no network/CDN throughput is measured.
- Compare reports only when runner image, runtime, commit, record shape, operation, and Count are comparable.
