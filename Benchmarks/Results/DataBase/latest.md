# Incs Database Performance Benchmarks

> **Last Updated:** 2027-01-01 15:35:00 UTC
> **Platform:** Microsoft Windows 10.0.26100
> **Runtime:** .NET 11.0.1
> **CPU:** AMD EPYC 7763 64-Core Processor                
> **RAM:** 15.99 GB
> **Logical processors:** 4
> **Commit:** [5846a086aa1ce5cee29049c087a74adcd4a12a1d](https://github.com/rootflood/Incs/commit/5846a086aa1ce5cee29049c087a74adcd4a12a1d)
> **Workflow run:** [53157436581](https://github.com/rootflood/Incs/actions/runs/53157436581)
> **Run note:** —

---

## Overview

This benchmark compares five Monsajem_Incs providers and LiteDB 5.0.21 as an external embedded-database baseline. For each provider and dataset size, the runner attempts to prepare exactly Count records. If initial seeding reaches the five-minute limit, that provider/count run is recorded as PreparationTimedOut and skipped. A successfully prepared table then receives four measured stages in this order: FindItem, Update, Insert, Delete. Each stage measures 20 individual actions against records distributed across the original dataset.

### Key Takeaways

- **FindItem_1:** 100: fastest **CDNTable** (0.000400 ms/action); slowest **LiteDB** (0.200600 ms/action); 1,000: fastest **CDNTable** (0.001400 ms/action); slowest **LiteDB** (0.251000 ms/action); 10,000: fastest **CDNTable** (0.000500 ms/action); slowest **LiteDB** (0.301200 ms/action); 100,000: fastest **CDNTable** (0.001900 ms/action); slowest **LiteDB** (0.274600 ms/action); 1,000,000: fastest **ArrayTable** (0.003000 ms/action); slowest **LiteDB** (0.287900 ms/action)
- **Update_2:** 100: fastest **ArrayTable** (0.003800 ms/action); slowest **KeyValue.DirBased.Table** (0.641900 ms/action); 1,000: fastest **CDNTable** (0.006100 ms/action); slowest **KeyValue.DirBased.Table** (0.630200 ms/action); 10,000: fastest **CDNTable** (0.003200 ms/action); slowest **KeyValue.DirBased.Table** (0.705200 ms/action); 100,000: fastest **CDNTable** (0.004800 ms/action); slowest **KeyValue.DirBased.Table** (0.697400 ms/action); 1,000,000: fastest **ArrayTable** (0.006300 ms/action); slowest **LiteDB** (0.429200 ms/action)
- **Insert_3:** 100: fastest **CDNTable** (0.002300 ms/action); slowest **KeyValue.DirBased.Table** (0.372800 ms/action); 1,000: fastest **ArrayTable** (0.003900 ms/action); slowest **KeyValue.DirBased.Table** (5.436200 ms/action); 10,000: fastest **ArrayTable** (0.005000 ms/action); slowest **CDNTable** (1.185200 ms/action); 100,000: fastest **ArrayTable** (0.005000 ms/action); slowest **CDNTable** (0.455800 ms/action); 1,000,000: fastest **ArrayTable** (0.003400 ms/action); slowest **LiteDB** (12.730300 ms/action)
- **Delete_4:** 100: fastest **CDNTable** (0.003100 ms/action); slowest **KeyValue.DirBased.Table** (0.320400 ms/action); 1,000: fastest **ArrayTable** (0.005600 ms/action); slowest **KeyValue.DirBased.Table** (0.356100 ms/action); 10,000: fastest **ArrayTable** (0.007500 ms/action); slowest **CDNTable** (0.721500 ms/action); 100,000: fastest **ArrayTable** (0.006900 ms/action); slowest **CDNTable** (1.002000 ms/action); 1,000,000: fastest **ArrayTable** (0.007200 ms/action); slowest **LiteDB** (0.196200 ms/action)

- **Operation stages:** 112 passed, 0 failed, 8 timed out during preparation, 0 incomplete, 0 missing out of 120.
- **Dataset preparations:** 30 provider/count runs; each measured database is filled only once.
- **Provider/count run outcomes:** 28 passed, 0 failed, 2 preparation timeouts, 0 incomplete, 0 missing.
- **Execution:** manual dispatch only; one Windows runner; one process at a time; no parallel provider/count tests. Initial seeding is limited to five minutes per provider/count pair.

---

## Benchmark Record Schema

The benchmark uses one logical record schema (not a Person entity). Monsajem providers use BenchmarkRecord; LiteDB stores the same fields in a BsonDocument:

```csharp
private sealed class BenchmarkRecord
{
    public int Id;
    public string Payload;
}
```

- Id: sparse, even integer key: 0, 2, 4, ... 2 × (Count - 1).
- Payload: same fixed-length initial string for seeded rows; Update and Insert use different contents of exactly the same length.
- LiteDB stores the integer Id directly in the primary _id field using BsonDocument; explicit _id values preserve key 0.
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
| **LiteDB** | Embedded single-file BSON database (LiteDB 5.0.21) | [Source](https://github.com/litedb-org/LiteDB) |

- **Benchmark project:** [DatabaseProviders](https://github.com/rootflood/Incs/tree/main/Benchmarks/Datawork/DatabaseProviders)
- **Executed code:** [Program.cs](https://github.com/rootflood/Incs/blob/main/Benchmarks/Datawork/DatabaseProviders/Program.cs)

---

## FindItem_1 Performance

Twenty key lookups using GetItemOrDefaultItem(key). Each key is selected from a different equal-width region of the seeded table.

### 100 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 100 | 20/20 | 0.000700 / 0.067200 | 1,428,571.4 / 14,881.0 | 0.070 / 6.720 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 100 | 20/20 | 0.002300 / 0.099100 | 434,782.6 / 10,090.8 | 0.230 / 9.910 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 100 | 20/20 | 0.056400 / 0.157600 | 17,730.5 / 6,345.2 | 5.640 / 15.760 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 100 | 20/20 | 0.002400 / 0.072100 | 416,666.7 / 13,869.6 | 0.240 / 7.210 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 100 | 20/20 | 0.000400 / 0.047500 | 2,500,000.0 / 21,052.6 | 0.040 / 4.750 |
| [LiteDB](https://github.com/litedb-org/LiteDB) | Passed | 100 | 20/20 | 0.067100 / 0.200600 | 14,903.1 / 4,985.0 | 6.710 / 20.060 |

### 1,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 1,000 | 20/20 | 0.001900 / 0.077100 | 526,315.8 / 12,970.2 | 1.900 / 77.100 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 1,000 | 20/20 | 0.006300 / 0.109600 | 158,730.2 / 9,124.1 | 6.300 / 109.600 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 1,000 | 20/20 | 0.060200 / 0.169900 | 16,611.3 / 5,885.8 | 60.200 / 169.900 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 1,000 | 20/20 | 0.004200 / 0.081100 | 238,095.2 / 12,330.5 | 4.200 / 81.100 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 1,000 | 20/20 | 0.001400 / 0.049000 | 714,285.7 / 20,408.2 | 1.400 / 49.000 |
| [LiteDB](https://github.com/litedb-org/LiteDB) | Passed | 1,000 | 20/20 | 0.100300 / 0.251000 | 9,970.1 / 3,984.1 | 100.300 / 251.000 |

### 10,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 10,000 | 20/20 | 0.002200 / 0.084600 | 454,545.5 / 11,820.3 | 22.000 / 846.000 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 10,000 | 20/20 | 0.005000 / 0.078000 | 200,000.0 / 12,820.5 | 50.000 / 780.000 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 10,000 | 20/20 | 0.057000 / 0.169300 | 17,543.9 / 5,906.7 | 570.000 / 1,693.000 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 10,000 | 20/20 | 0.004600 / 0.073500 | 217,391.3 / 13,605.4 | 46.000 / 735.000 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 10,000 | 20/20 | 0.000500 / 0.046800 | 2,000,000.0 / 21,367.5 | 5.000 / 468.000 |
| [LiteDB](https://github.com/litedb-org/LiteDB) | Passed | 10,000 | 20/20 | 0.094800 / 0.301200 | 10,548.5 / 3,320.1 | 948.000 / 3,012.000 |

### 100,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 100,000 | 20/20 | 0.004000 / 0.077600 | 250,000.0 / 12,886.6 | 400.000 / 7,760.000 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 100,000 | 20/20 | 0.006600 / 0.085300 | 151,515.2 / 11,723.3 | 660.000 / 8,530.000 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 100,000 | 20/20 | 0.059500 / 0.222700 | 16,806.7 / 4,490.3 | 5,950.000 / 22,270.000 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 100,000 | 20/20 | 0.005400 / 0.087500 | 185,185.2 / 11,428.6 | 540.000 / 8,750.000 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 100,000 | 20/20 | 0.001900 / 0.064800 | 526,315.8 / 15,432.1 | 190.000 / 6,480.000 |
| [LiteDB](https://github.com/litedb-org/LiteDB) | Passed | 100,000 | 20/20 | 0.064300 / 0.274600 | 15,552.1 / 3,641.7 | 6,430.000 / 27,460.000 |

### 1,000,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 1,000,000 | 20/20 | 0.003000 / 0.065700 | 333,333.3 / 15,220.7 | 3,000.000 / 65,700.000 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 1,000,000 | 20/20 | 0.008600 / 0.085600 | 116,279.1 / 11,682.2 | 8,600.000 / 85,600.000 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | PreparationTimedOut | 1,000,000 | 0/20 | — / — | — / — | — / — |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 1,000,000 | 20/20 | 0.009400 / 0.088700 | 106,383.0 / 11,274.0 | 9,400.000 / 88,700.000 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | PreparationTimedOut | 1,000,000 | 0/20 | — / — | — / — | — / — |
| [LiteDB](https://github.com/litedb-org/LiteDB) | Passed | 1,000,000 | 20/20 | 0.069500 / 0.287900 | 14,388.5 / 3,473.4 | 69,500.000 / 287,900.000 |

---

## Update_2 Performance

Twenty updates to distributed, distinct seeded records. The new payload remains in place for the later stages; it is not restored by refilling the table.

### 100 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 100 | 20/20 | 0.003800 / 0.138000 | 263,157.9 / 7,246.4 | 0.380 / 13.800 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 100 | 20/20 | 0.024000 / 0.263700 | 41,666.7 / 3,792.2 | 2.400 / 26.370 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 100 | 20/20 | 0.362100 / 0.641900 | 2,761.7 / 1,557.9 | 36.210 / 64.190 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 100 | 20/20 | 0.023900 / 0.254300 | 41,841.0 / 3,932.4 | 2.390 / 25.430 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 100 | 20/20 | 0.005200 / 0.345800 | 192,307.7 / 2,891.8 | 0.520 / 34.580 |
| [LiteDB](https://github.com/litedb-org/LiteDB) | Passed | 100 | 20/20 | 0.130600 / 0.374300 | 7,657.0 / 2,671.7 | 13.060 / 37.430 |

### 1,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 1,000 | 20/20 | 0.007000 / 0.213000 | 142,857.1 / 4,694.8 | 7.000 / 213.000 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 1,000 | 20/20 | 0.024500 / 0.241600 | 40,816.3 / 4,139.1 | 24.500 / 241.600 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 1,000 | 20/20 | 0.372700 / 0.630200 | 2,683.1 / 1,586.8 | 372.700 / 630.200 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 1,000 | 20/20 | 0.023700 / 0.229900 | 42,194.1 / 4,349.7 | 23.700 / 229.900 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 1,000 | 20/20 | 0.006100 / 0.210500 | 163,934.4 / 4,750.6 | 6.100 / 210.500 |
| [LiteDB](https://github.com/litedb-org/LiteDB) | Passed | 1,000 | 20/20 | 0.185900 / 0.530500 | 5,379.2 / 1,885.0 | 185.900 / 530.500 |

### 10,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 10,000 | 20/20 | 0.008000 / 0.229000 | 125,000.0 / 4,366.8 | 80.000 / 2,290.000 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 10,000 | 20/20 | 0.025800 / 0.270700 | 38,759.7 / 3,694.1 | 258.000 / 2,707.000 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 10,000 | 20/20 | 0.359400 / 0.705200 | 2,782.4 / 1,418.0 | 3,594.000 / 7,052.000 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 10,000 | 20/20 | 0.026800 / 0.240300 | 37,313.4 / 4,161.5 | 268.000 / 2,403.000 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 10,000 | 20/20 | 0.003200 / 0.138000 | 312,500.0 / 7,246.4 | 32.000 / 1,380.000 |
| [LiteDB](https://github.com/litedb-org/LiteDB) | Passed | 10,000 | 20/20 | 0.166100 / 0.448800 | 6,020.5 / 2,228.2 | 1,661.000 / 4,488.000 |

### 100,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 100,000 | 20/20 | 0.008800 / 0.206500 | 113,636.4 / 4,842.6 | 880.000 / 20,650.000 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 100,000 | 20/20 | 0.026500 / 0.261100 | 37,735.8 / 3,830.0 | 2,650.000 / 26,110.000 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 100,000 | 20/20 | 0.355300 / 0.697400 | 2,814.5 / 1,433.9 | 35,530.000 / 69,740.000 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 100,000 | 20/20 | 0.022300 / 0.295300 | 44,843.0 / 3,386.4 | 2,230.000 / 29,530.000 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 100,000 | 20/20 | 0.004800 / 0.151400 | 208,333.3 / 6,605.0 | 480.000 / 15,140.000 |
| [LiteDB](https://github.com/litedb-org/LiteDB) | Passed | 100,000 | 20/20 | 0.119200 / 0.393400 | 8,389.3 / 2,541.9 | 11,920.000 / 39,340.000 |

### 1,000,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 1,000,000 | 20/20 | 0.006300 / 0.154700 | 158,730.2 / 6,464.1 | 6,300.000 / 154,700.000 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 1,000,000 | 20/20 | 0.027800 / 0.244200 | 35,971.2 / 4,095.0 | 27,800.000 / 244,200.000 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | PreparationTimedOut | 1,000,000 | 0/20 | — / — | — / — | — / — |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 1,000,000 | 20/20 | 0.041200 / 0.277400 | 24,271.8 / 3,604.9 | 41,200.000 / 277,400.000 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | PreparationTimedOut | 1,000,000 | 0/20 | — / — | — / — | — / — |
| [LiteDB](https://github.com/litedb-org/LiteDB) | Passed | 1,000,000 | 20/20 | 0.106400 / 0.429200 | 9,398.5 / 2,329.9 | 106,400.000 / 429,200.000 |

---

## Insert_3 Performance

Twenty new records are inserted individually using odd keys interleaved between the seeded even keys, one in each of 20 equal-width regions.

### 100 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 100 | 20/20 | 0.002500 / 0.051100 | 400,000.0 / 19,569.5 | 0.250 / 5.110 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 100 | 20/20 | 0.011700 / 0.096000 | 85,470.1 / 10,416.7 | 1.170 / 9.600 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 100 | 20/20 | 0.293200 / 0.372800 | 3,410.6 / 2,682.4 | 29.320 / 37.280 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 100 | 20/20 | 0.009600 / 0.089900 | 104,166.7 / 11,123.5 | 0.960 / 8.990 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 100 | 20/20 | 0.002300 / 0.065200 | 434,782.6 / 15,337.4 | 0.230 / 6.520 |
| [LiteDB](https://github.com/litedb-org/LiteDB) | Passed | 100 | 20/20 | 0.086200 / 0.165900 | 11,600.9 / 6,027.7 | 8.620 / 16.590 |

### 1,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 1,000 | 20/20 | 0.003900 / 0.067200 | 256,410.3 / 14,881.0 | 3.900 / 67.200 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 1,000 | 20/20 | 0.009200 / 0.068100 | 108,695.7 / 14,684.3 | 9.200 / 68.100 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 1,000 | 20/20 | 0.287700 / 5.436200 | 3,475.8 / 184.0 | 287.700 / 5,436.200 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 1,000 | 20/20 | 0.008800 / 0.068700 | 113,636.4 / 14,556.0 | 8.800 / 68.700 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 1,000 | 20/20 | 0.006000 / 0.080800 | 166,666.7 / 12,376.2 | 6.000 / 80.800 |
| [LiteDB](https://github.com/litedb-org/LiteDB) | Passed | 1,000 | 20/20 | 0.092800 / 0.220000 | 10,775.9 / 4,545.5 | 92.800 / 220.000 |

### 10,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 10,000 | 20/20 | 0.005000 / 0.071400 | 200,000.0 / 14,005.6 | 50.000 / 714.000 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 10,000 | 20/20 | 0.010400 / 0.082900 | 96,153.8 / 12,062.7 | 104.000 / 829.000 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 10,000 | 20/20 | 0.277000 / 0.461500 | 3,610.1 / 2,166.8 | 2,770.000 / 4,615.000 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 10,000 | 20/20 | 0.010400 / 0.072900 | 96,153.8 / 13,717.4 | 104.000 / 729.000 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 10,000 | 20/20 | 0.010100 / 1.185200 | 99,009.9 / 843.7 | 101.000 / 11,852.000 |
| [LiteDB](https://github.com/litedb-org/LiteDB) | Passed | 10,000 | 20/20 | 0.085200 / 0.153200 | 11,737.1 / 6,527.4 | 852.000 / 1,532.000 |

### 100,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 100,000 | 20/20 | 0.005000 / 0.060100 | 200,000.0 / 16,638.9 | 500.000 / 6,010.000 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 100,000 | 20/20 | 0.009700 / 0.112700 | 103,092.8 / 8,873.1 | 970.000 / 11,270.000 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 100,000 | 20/20 | 0.287000 / 0.442500 | 3,484.3 / 2,259.9 | 28,700.000 / 44,250.000 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 100,000 | 20/20 | 0.008500 / 0.094600 | 117,647.1 / 10,570.8 | 850.000 / 9,460.000 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 100,000 | 20/20 | 0.169900 / 0.455800 | 5,885.8 / 2,193.9 | 16,990.000 / 45,580.000 |
| [LiteDB](https://github.com/litedb-org/LiteDB) | Passed | 100,000 | 20/20 | 0.049800 / 0.125200 | 20,080.3 / 7,987.2 | 4,980.000 / 12,520.000 |

### 1,000,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 1,000,000 | 20/20 | 0.003400 / 0.042000 | 294,117.6 / 23,809.5 | 3,400.000 / 42,000.000 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 1,000,000 | 20/20 | 0.010400 / 0.062500 | 96,153.8 / 16,000.0 | 10,400.000 / 62,500.000 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | PreparationTimedOut | 1,000,000 | 0/20 | — / — | — / — | — / — |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 1,000,000 | 20/20 | 0.015800 / 0.136000 | 63,291.1 / 7,352.9 | 15,800.000 / 136,000.000 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | PreparationTimedOut | 1,000,000 | 0/20 | — / — | — / — | — / — |
| [LiteDB](https://github.com/litedb-org/LiteDB) | Passed | 1,000,000 | 20/20 | 0.050900 / 12.730300 | 19,646.4 / 78.6 | 50,900.000 / 12,730,300.000 |

---

## Delete_4 Performance

Twenty different distributed seeded even-key records are deleted individually by key in descending region order.

### 100 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 100 | 20/20 | 0.003600 / 0.063200 | 277,777.8 / 15,822.8 | 0.360 / 6.320 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 100 | 20/20 | 0.014800 / 0.076400 | 67,567.6 / 13,089.0 | 1.480 / 7.640 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 100 | 20/20 | 0.219900 / 0.320400 | 4,547.5 / 3,121.1 | 21.990 / 32.040 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 100 | 20/20 | 0.012600 / 0.070400 | 79,365.1 / 14,204.5 | 1.260 / 7.040 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 100 | 20/20 | 0.003100 / 0.061700 | 322,580.6 / 16,207.5 | 0.310 / 6.170 |
| [LiteDB](https://github.com/litedb-org/LiteDB) | Passed | 100 | 20/20 | 0.072200 / 0.207500 | 13,850.4 / 4,819.3 | 7.220 / 20.750 |

### 1,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 1,000 | 20/20 | 0.005600 / 0.075100 | 178,571.4 / 13,315.6 | 5.600 / 75.100 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 1,000 | 20/20 | 0.012000 / 0.064900 | 83,333.3 / 15,408.3 | 12.000 / 64.900 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 1,000 | 20/20 | 0.224700 / 0.356100 | 4,450.4 / 2,808.2 | 224.700 / 356.100 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 1,000 | 20/20 | 0.011500 / 0.065800 | 86,956.5 / 15,197.6 | 11.500 / 65.800 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 1,000 | 20/20 | 0.007500 / 0.092900 | 133,333.3 / 10,764.3 | 7.500 / 92.900 |
| [LiteDB](https://github.com/litedb-org/LiteDB) | Passed | 1,000 | 20/20 | 0.093300 / 0.201600 | 10,718.1 / 4,960.3 | 93.300 / 201.600 |

### 10,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 10,000 | 20/20 | 0.007500 / 0.070100 | 133,333.3 / 14,265.3 | 75.000 / 701.000 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 10,000 | 20/20 | 0.014400 / 0.078000 | 69,444.4 / 12,820.5 | 144.000 / 780.000 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 10,000 | 20/20 | 0.226900 / 0.499500 | 4,407.2 / 2,002.0 | 2,269.000 / 4,995.000 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 10,000 | 20/20 | 0.014300 / 0.069200 | 69,930.1 / 14,450.9 | 143.000 / 692.000 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 10,000 | 20/20 | 0.013400 / 0.721500 | 74,626.9 / 1,386.0 | 134.000 / 7,215.000 |
| [LiteDB](https://github.com/litedb-org/LiteDB) | Passed | 10,000 | 20/20 | 0.109300 / 0.191700 | 9,149.1 / 5,216.5 | 1,093.000 / 1,917.000 |

### 100,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 100,000 | 20/20 | 0.006900 / 0.065800 | 144,927.5 / 15,197.6 | 690.000 / 6,580.000 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 100,000 | 20/20 | 0.031100 / 0.109900 | 32,154.3 / 9,099.2 | 3,110.000 / 10,990.000 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 100,000 | 20/20 | 0.232400 / 0.330700 | 4,302.9 / 3,023.9 | 23,240.000 / 33,070.000 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 100,000 | 20/20 | 0.017100 / 0.070100 | 58,479.5 / 14,265.3 | 1,710.000 / 7,010.000 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 100,000 | 20/20 | 0.174600 / 1.002000 | 5,727.4 / 998.0 | 17,460.000 / 100,200.000 |
| [LiteDB](https://github.com/litedb-org/LiteDB) | Passed | 100,000 | 20/20 | 0.088200 / 0.255000 | 11,337.9 / 3,921.6 | 8,820.000 / 25,500.000 |

### 1,000,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 1,000,000 | 20/20 | 0.007200 / 0.052900 | 138,888.9 / 18,903.6 | 7,200.000 / 52,900.000 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 1,000,000 | 20/20 | 0.020100 / 0.076900 | 49,751.2 / 13,003.9 | 20,100.000 / 76,900.000 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | PreparationTimedOut | 1,000,000 | 0/20 | — / — | — / — | — / — |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 1,000,000 | 20/20 | 0.028500 / 0.098300 | 35,087.7 / 10,172.9 | 28,500.000 / 98,300.000 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | PreparationTimedOut | 1,000,000 | 0/20 | — / — | — / — | — / — |
| [LiteDB](https://github.com/litedb-org/LiteDB) | Passed | 1,000,000 | 20/20 | 0.095300 / 0.196200 | 10,493.2 / 5,096.8 | 95,300.000 / 196,200.000 |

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
| Runtime | .NET 11.0.1 |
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

- Expected provider/Count runs: **30**
- Provider/Count runs passed / failed / preparation timeouts / incomplete / missing: **28 / 0 / 2 / 0 / 0**
- Expected operation stages: **120**
- Passed: **112**
- Failed: **0**
- Preparation timed out: **8**
- Incomplete: **0**
- Missing: **0**

### Runs skipped by the preparation time limit

- **KeyValue.DirBased.Table / 1,000,000:** preparation reached the five-minute limit after 294,646 records (300,060.1 ms).
- **CDNTable / 1,000,000:** preparation reached the five-minute limit after 400,719 records (300,000.1 ms).

All operation stages for runs that completed initial preparation passed; 2 provider/count runs were skipped by the preparation time limit.

## Scope Notes

- KeyValue.WebStorageBased.Table is not executed here because it requires browser WebAssembly DOM Storage.
- DatabaseInterface is the shared table API, not a standalone storage provider.
- CDNTable uses an in-memory DataRegister in this benchmark; no network/CDN throughput is measured.
- LiteDB is tested as an embedded single-file database using stable LiteDB 5.0.21 and Direct connection mode.
- Compare reports only when runner image, runtime, commit, record shape, operation, and Count are comparable.
