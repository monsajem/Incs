# Incs Database Performance Benchmarks

> **Last Updated:** 2027-01-01 13:59:24 UTC
> **Platform:** Microsoft Windows 10.0.26100
> **Runtime:** .NET 11.0.1
> **CPU:** AMD EPYC 9V45 96-Core Processor                
> **RAM:** 15.99 GB
> **Logical processors:** 4
> **Commit:** [d738d68c726a5c3f65f0a66f48d82a3b5fbda3c2](https://github.com/rootflood/Incs/commit/d738d68c726a5c3f65f0a66f48d82a3b5fbda3c2)
> **Workflow run:** [53146714077](https://github.com/rootflood/Incs/actions/runs/53146714077)
> **Run note:** —

---

## Overview

This benchmark compares five Monsajem_Incs providers and LiteDB 5.0.21 as an external embedded-database baseline. For each provider and dataset size, the runner attempts to prepare exactly Count records. If initial seeding reaches the five-minute limit, that provider/count run is recorded as PreparationTimedOut and skipped. A successfully prepared table then receives four measured stages in this order: FindItem, Update, Insert, Delete. Each stage measures 20 individual actions against records distributed across the original dataset.

### Key Takeaways

- **FindItem_1:** 100: fastest **ArrayTable** (0.000200 ms/action); slowest **LiteDB** (0.113000 ms/action); 1,000: fastest **CDNTable** (0.000500 ms/action); slowest **LiteDB** (0.167200 ms/action); 10,000: fastest **CDNTable** (0.000500 ms/action); slowest **LiteDB** (0.229100 ms/action); 100,000: fastest **CDNTable** (0.000400 ms/action); slowest **LiteDB** (0.255500 ms/action); 1,000,000: fastest **ArrayTable** (0.000900 ms/action); slowest **LiteDB** (0.290500 ms/action)
- **Update_2:** 100: fastest **CDNTable** (0.001400 ms/action); slowest **KeyValue.DirBased.Table** (0.383600 ms/action); 1,000: fastest **CDNTable** (0.001900 ms/action); slowest **KeyValue.DirBased.Table** (0.404400 ms/action); 10,000: fastest **CDNTable** (0.001800 ms/action); slowest **KeyValue.DirBased.Table** (0.381000 ms/action); 100,000: fastest **CDNTable** (0.001500 ms/action); slowest **KeyValue.DirBased.Table** (0.384900 ms/action); 1,000,000: fastest **ArrayTable** (0.004000 ms/action); slowest **LiteDB** (0.259200 ms/action)
- **Insert_3:** 100: fastest **CDNTable** (0.000700 ms/action); slowest **KeyValue.DirBased.Table** (0.233300 ms/action); 1,000: fastest **ArrayTable** (0.002000 ms/action); slowest **KeyValue.DirBased.Table** (3.881800 ms/action); 10,000: fastest **ArrayTable** (0.002100 ms/action); slowest **CDNTable** (1.230400 ms/action); 100,000: fastest **ArrayTable** (0.004800 ms/action); slowest **CDNTable** (0.265900 ms/action); 1,000,000: fastest **ArrayTable** (0.001500 ms/action); slowest **LiteDB** (7.589400 ms/action)
- **Delete_4:** 100: fastest **CDNTable** (0.001000 ms/action); slowest **KeyValue.DirBased.Table** (0.203500 ms/action); 1,000: fastest **ArrayTable** (0.002900 ms/action); slowest **KeyValue.DirBased.Table** (0.236800 ms/action); 10,000: fastest **ArrayTable** (0.003200 ms/action); slowest **CDNTable** (0.501200 ms/action); 100,000: fastest **ArrayTable** (0.007400 ms/action); slowest **CDNTable** (2.171200 ms/action); 1,000,000: fastest **ArrayTable** (0.005200 ms/action); slowest **LiteDB** (0.144000 ms/action)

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
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 100 | 20/20 | 0.000200 / 0.038800 | 5,000,000.0 / 25,773.2 | 0.020 / 3.880 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 100 | 20/20 | 0.000500 / 0.037800 | 2,000,000.0 / 26,455.0 | 0.050 / 3.780 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 100 | 20/20 | 0.021600 / 0.110900 | 46,296.3 / 9,017.1 | 2.160 / 11.090 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 100 | 20/20 | 0.000700 / 0.075000 | 1,428,571.4 / 13,333.3 | 0.070 / 7.500 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 100 | 20/20 | 0.000200 / 0.051500 | 5,000,000.0 / 19,417.5 | 0.020 / 5.150 |
| [LiteDB](https://github.com/litedb-org/LiteDB) | Passed | 100 | 20/20 | 0.016700 / 0.113000 | 59,880.2 / 8,849.6 | 1.670 / 11.300 |

### 1,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 1,000 | 20/20 | 0.001100 / 0.040300 | 909,090.9 / 24,813.9 | 1.100 / 40.300 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 1,000 | 20/20 | 0.002500 / 0.044500 | 400,000.0 / 22,471.9 | 2.500 / 44.500 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 1,000 | 20/20 | 0.024700 / 0.119900 | 40,485.8 / 8,340.3 | 24.700 / 119.900 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 1,000 | 20/20 | 0.003200 / 0.054300 | 312,500.0 / 18,416.2 | 3.200 / 54.300 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 1,000 | 20/20 | 0.000500 / 0.025000 | 2,000,000.0 / 40,000.0 | 0.500 / 25.000 |
| [LiteDB](https://github.com/litedb-org/LiteDB) | Passed | 1,000 | 20/20 | 0.026600 / 0.167200 | 37,594.0 / 5,980.9 | 26.600 / 167.200 |

### 10,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 10,000 | 20/20 | 0.001300 / 0.026900 | 769,230.8 / 37,174.7 | 13.000 / 269.000 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 10,000 | 20/20 | 0.002700 / 0.046300 | 370,370.4 / 21,598.3 | 27.000 / 463.000 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 10,000 | 20/20 | 0.027100 / 0.163000 | 36,900.4 / 6,135.0 | 271.000 / 1,630.000 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 10,000 | 20/20 | 0.002400 / 0.047800 | 416,666.7 / 20,920.5 | 24.000 / 478.000 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 10,000 | 20/20 | 0.000500 / 0.026500 | 2,000,000.0 / 37,735.8 | 5.000 / 265.000 |
| [LiteDB](https://github.com/litedb-org/LiteDB) | Passed | 10,000 | 20/20 | 0.048200 / 0.229100 | 20,746.9 / 4,364.9 | 482.000 / 2,291.000 |

### 100,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 100,000 | 20/20 | 0.003000 / 0.048700 | 333,333.3 / 20,533.9 | 300.000 / 4,870.000 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 100,000 | 20/20 | 0.004100 / 0.065900 | 243,902.4 / 15,174.5 | 410.000 / 6,590.000 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 100,000 | 20/20 | 0.027700 / 0.132100 | 36,101.1 / 7,570.0 | 2,770.000 / 13,210.000 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 100,000 | 20/20 | 0.003900 / 0.058100 | 256,410.3 / 17,211.7 | 390.000 / 5,810.000 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 100,000 | 20/20 | 0.000400 / 0.027600 | 2,500,000.0 / 36,231.9 | 40.000 / 2,760.000 |
| [LiteDB](https://github.com/litedb-org/LiteDB) | Passed | 100,000 | 20/20 | 0.017900 / 0.255500 | 55,865.9 / 3,913.9 | 1,790.000 / 25,550.000 |

### 1,000,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 1,000,000 | 20/20 | 0.000900 / 0.034000 | 1,111,111.1 / 29,411.8 | 900.000 / 34,000.000 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 1,000,000 | 20/20 | 0.008200 / 0.068700 | 121,951.2 / 14,556.0 | 8,200.000 / 68,700.000 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | PreparationTimedOut | 1,000,000 | 0/20 | — / — | — / — | — / — |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 1,000,000 | 20/20 | 0.008000 / 0.074400 | 125,000.0 / 13,440.9 | 8,000.000 / 74,400.000 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | PreparationTimedOut | 1,000,000 | 0/20 | — / — | — / — | — / — |
| [LiteDB](https://github.com/litedb-org/LiteDB) | Passed | 1,000,000 | 20/20 | 0.024200 / 0.290500 | 41,322.3 / 3,442.3 | 24,200.000 / 290,500.000 |

---

## Update_2 Performance

Twenty updates to distributed, distinct seeded records. The new payload remains in place for the later stages; it is not restored by refilling the table.

### 100 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 100 | 20/20 | 0.001600 / 0.080800 | 625,000.0 / 12,376.2 | 0.160 / 8.080 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 100 | 20/20 | 0.007500 / 0.104700 | 133,333.3 / 9,551.1 | 0.750 / 10.470 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 100 | 20/20 | 0.137300 / 0.383600 | 7,283.3 / 2,606.9 | 13.730 / 38.360 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 100 | 20/20 | 0.008000 / 0.110100 | 125,000.0 / 9,082.7 | 0.800 / 11.010 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 100 | 20/20 | 0.001400 / 0.070400 | 714,285.7 / 14,204.5 | 0.140 / 7.040 |
| [LiteDB](https://github.com/litedb-org/LiteDB) | Passed | 100 | 20/20 | 0.032900 / 0.200000 | 30,395.1 / 5,000.0 | 3.290 / 20.000 |

### 1,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 1,000 | 20/20 | 0.003300 / 0.102100 | 303,030.3 / 9,794.3 | 3.300 / 102.100 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 1,000 | 20/20 | 0.011000 / 0.155300 | 90,909.1 / 6,439.2 | 11.000 / 155.300 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 1,000 | 20/20 | 0.151600 / 0.404400 | 6,596.3 / 2,472.8 | 151.600 / 404.400 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 1,000 | 20/20 | 0.014500 / 0.152800 | 68,965.5 / 6,544.5 | 14.500 / 152.800 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 1,000 | 20/20 | 0.001900 / 0.068400 | 526,315.8 / 14,619.9 | 1.900 / 68.400 |
| [LiteDB](https://github.com/litedb-org/LiteDB) | Passed | 1,000 | 20/20 | 0.054400 / 0.236900 | 18,382.4 / 4,221.2 | 54.400 / 236.900 |

### 10,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 10,000 | 20/20 | 0.003800 / 0.073300 | 263,157.9 / 13,642.6 | 38.000 / 733.000 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 10,000 | 20/20 | 0.012000 / 0.140300 | 83,333.3 / 7,127.6 | 120.000 / 1,403.000 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 10,000 | 20/20 | 0.154500 / 0.381000 | 6,472.5 / 2,624.7 | 1,545.000 / 3,810.000 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 10,000 | 20/20 | 0.011800 / 0.147600 | 84,745.8 / 6,775.1 | 118.000 / 1,476.000 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 10,000 | 20/20 | 0.001800 / 0.081500 | 555,555.6 / 12,269.9 | 18.000 / 815.000 |
| [LiteDB](https://github.com/litedb-org/LiteDB) | Passed | 10,000 | 20/20 | 0.095600 / 0.301800 | 10,460.3 / 3,313.5 | 956.000 / 3,018.000 |

### 100,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 100,000 | 20/20 | 0.006400 / 0.120600 | 156,250.0 / 8,291.9 | 640.000 / 12,060.000 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 100,000 | 20/20 | 0.017200 / 0.165800 | 58,139.5 / 6,031.4 | 1,720.000 / 16,580.000 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 100,000 | 20/20 | 0.151900 / 0.384900 | 6,583.3 / 2,598.1 | 15,190.000 / 38,490.000 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 100,000 | 20/20 | 0.015500 / 0.166700 | 64,516.1 / 5,998.8 | 1,550.000 / 16,670.000 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 100,000 | 20/20 | 0.001500 / 0.096200 | 666,666.7 / 10,395.0 | 150.000 / 9,620.000 |
| [LiteDB](https://github.com/litedb-org/LiteDB) | Passed | 100,000 | 20/20 | 0.041000 / 0.238300 | 24,390.2 / 4,196.4 | 4,100.000 / 23,830.000 |

### 1,000,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 1,000,000 | 20/20 | 0.004000 / 0.103400 | 250,000.0 / 9,671.2 | 4,000.000 / 103,400.000 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 1,000,000 | 20/20 | 0.014200 / 0.189600 | 70,422.5 / 5,274.3 | 14,200.000 / 189,600.000 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | PreparationTimedOut | 1,000,000 | 0/20 | — / — | — / — | — / — |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 1,000,000 | 20/20 | 0.016700 / 0.196900 | 59,880.2 / 5,078.7 | 16,700.000 / 196,900.000 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | PreparationTimedOut | 1,000,000 | 0/20 | — / — | — / — | — / — |
| [LiteDB](https://github.com/litedb-org/LiteDB) | Passed | 1,000,000 | 20/20 | 0.041500 / 0.259200 | 24,096.4 / 3,858.0 | 41,500.000 / 259,200.000 |

---

## Insert_3 Performance

Twenty new records are inserted individually using odd keys interleaved between the seeded even keys, one in each of 20 equal-width regions.

### 100 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 100 | 20/20 | 0.000800 / 0.022700 | 1,250,000.0 / 44,052.9 | 0.080 / 2.270 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 100 | 20/20 | 0.003900 / 0.042400 | 256,410.3 / 23,584.9 | 0.390 / 4.240 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 100 | 20/20 | 0.119000 / 0.233300 | 8,403.4 / 4,286.3 | 11.900 / 23.330 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 100 | 20/20 | 0.004000 / 0.066500 | 250,000.0 / 15,037.6 | 0.400 / 6.650 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 100 | 20/20 | 0.000700 / 0.022500 | 1,428,571.4 / 44,444.4 | 0.070 / 2.250 |
| [LiteDB](https://github.com/litedb-org/LiteDB) | Passed | 100 | 20/20 | 0.026800 / 0.135300 | 37,313.4 / 7,391.0 | 2.680 / 13.530 |

### 1,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 1,000 | 20/20 | 0.002000 / 0.030900 | 500,000.0 / 32,362.5 | 2.000 / 30.900 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 1,000 | 20/20 | 0.005000 / 0.041700 | 200,000.0 / 23,980.8 | 5.000 / 41.700 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 1,000 | 20/20 | 0.124700 / 3.881800 | 8,019.2 / 257.6 | 124.700 / 3,881.800 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 1,000 | 20/20 | 0.006300 / 0.047400 | 158,730.2 / 21,097.0 | 6.300 / 47.400 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 1,000 | 20/20 | 0.002500 / 0.069700 | 400,000.0 / 14,347.2 | 2.500 / 69.700 |
| [LiteDB](https://github.com/litedb-org/LiteDB) | Passed | 1,000 | 20/20 | 0.030500 / 0.132100 | 32,786.9 / 7,570.0 | 30.500 / 132.100 |

### 10,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 10,000 | 20/20 | 0.002100 / 0.026500 | 476,190.5 / 37,735.8 | 21.000 / 265.000 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 10,000 | 20/20 | 0.005400 / 0.044800 | 185,185.2 / 22,321.4 | 54.000 / 448.000 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 10,000 | 20/20 | 0.126400 / 0.250800 | 7,911.4 / 3,987.2 | 1,264.000 / 2,508.000 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 10,000 | 20/20 | 0.005400 / 0.044900 | 185,185.2 / 22,271.7 | 54.000 / 449.000 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 10,000 | 20/20 | 0.005600 / 1.230400 | 178,571.4 / 812.7 | 56.000 / 12,304.000 |
| [LiteDB](https://github.com/litedb-org/LiteDB) | Passed | 10,000 | 20/20 | 0.054200 / 0.176900 | 18,450.2 / 5,652.9 | 542.000 / 1,769.000 |

### 100,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 100,000 | 20/20 | 0.004800 / 0.037200 | 208,333.3 / 26,881.7 | 480.000 / 3,720.000 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 100,000 | 20/20 | 0.008000 / 0.072000 | 125,000.0 / 13,888.9 | 800.000 / 7,200.000 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 100,000 | 20/20 | 0.127900 / 0.257200 | 7,818.6 / 3,888.0 | 12,790.000 / 25,720.000 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 100,000 | 20/20 | 0.008500 / 0.065300 | 117,647.1 / 15,313.9 | 850.000 / 6,530.000 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 100,000 | 20/20 | 0.077900 / 0.265900 | 12,837.0 / 3,760.8 | 7,790.000 / 26,590.000 |
| [LiteDB](https://github.com/litedb-org/LiteDB) | Passed | 100,000 | 20/20 | 0.028600 / 0.089300 | 34,965.0 / 11,198.2 | 2,860.000 / 8,930.000 |

### 1,000,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 1,000,000 | 20/20 | 0.001500 / 0.025200 | 666,666.7 / 39,682.5 | 1,500.000 / 25,200.000 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 1,000,000 | 20/20 | 0.008100 / 0.040500 | 123,456.8 / 24,691.4 | 8,100.000 / 40,500.000 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | PreparationTimedOut | 1,000,000 | 0/20 | — / — | — / — | — / — |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 1,000,000 | 20/20 | 0.007900 / 0.043800 | 126,582.3 / 22,831.1 | 7,900.000 / 43,800.000 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | PreparationTimedOut | 1,000,000 | 0/20 | — / — | — / — | — / — |
| [LiteDB](https://github.com/litedb-org/LiteDB) | Passed | 1,000,000 | 20/20 | 0.033100 / 7.589400 | 30,211.5 / 131.8 | 33,100.000 / 7,589,400.000 |

---

## Delete_4 Performance

Twenty different distributed seeded even-key records are deleted individually by key in descending region order.

### 100 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 100 | 20/20 | 0.001200 / 0.027300 | 833,333.3 / 36,630.0 | 0.120 / 2.730 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 100 | 20/20 | 0.004700 / 0.039800 | 212,766.0 / 25,125.6 | 0.470 / 3.980 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 100 | 20/20 | 0.075500 / 0.203500 | 13,245.0 / 4,914.0 | 7.550 / 20.350 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 100 | 20/20 | 0.004900 / 0.043300 | 204,081.6 / 23,094.7 | 0.490 / 4.330 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 100 | 20/20 | 0.001000 / 0.022200 | 1,000,000.0 / 45,045.0 | 0.100 / 2.220 |
| [LiteDB](https://github.com/litedb-org/LiteDB) | Passed | 100 | 20/20 | 0.021500 / 0.135300 | 46,511.6 / 7,391.0 | 2.150 / 13.530 |

### 1,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 1,000 | 20/20 | 0.002900 / 0.037800 | 344,827.6 / 26,455.0 | 2.900 / 37.800 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 1,000 | 20/20 | 0.006000 / 0.042600 | 166,666.7 / 23,474.2 | 6.000 / 42.600 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 1,000 | 20/20 | 0.085000 / 0.236800 | 11,764.7 / 4,223.0 | 85.000 / 236.800 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 1,000 | 20/20 | 0.007200 / 0.049000 | 138,888.9 / 20,408.2 | 7.200 / 49.000 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 1,000 | 20/20 | 0.003300 / 0.033900 | 303,030.3 / 29,498.5 | 3.300 / 33.900 |
| [LiteDB](https://github.com/litedb-org/LiteDB) | Passed | 1,000 | 20/20 | 0.031900 / 0.113700 | 31,348.0 / 8,795.1 | 31.900 / 113.700 |

### 10,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 10,000 | 20/20 | 0.003200 / 0.024300 | 312,500.0 / 41,152.3 | 32.000 / 243.000 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 10,000 | 20/20 | 0.007500 / 0.046200 | 133,333.3 / 21,645.0 | 75.000 / 462.000 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 10,000 | 20/20 | 0.093200 / 0.231700 | 10,729.6 / 4,315.9 | 932.000 / 2,317.000 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 10,000 | 20/20 | 0.006900 / 0.045300 | 144,927.5 / 22,075.1 | 69.000 / 453.000 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 10,000 | 20/20 | 0.006600 / 0.501200 | 151,515.2 / 1,995.2 | 66.000 / 5,012.000 |
| [LiteDB](https://github.com/litedb-org/LiteDB) | Passed | 10,000 | 20/20 | 0.074000 / 0.174000 | 13,513.5 / 5,747.1 | 740.000 / 1,740.000 |

### 100,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 100,000 | 20/20 | 0.007400 / 0.039900 | 135,135.1 / 25,062.7 | 740.000 / 3,990.000 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 100,000 | 20/20 | 0.013700 / 0.054600 | 72,992.7 / 18,315.0 | 1,370.000 / 5,460.000 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 100,000 | 20/20 | 0.096200 / 0.246400 | 10,395.0 / 4,058.4 | 9,620.000 / 24,640.000 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 100,000 | 20/20 | 0.013200 / 0.051900 | 75,757.6 / 19,267.8 | 1,320.000 / 5,190.000 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 100,000 | 20/20 | 0.077100 / 2.171200 | 12,970.2 / 460.6 | 7,710.000 / 217,120.000 |
| [LiteDB](https://github.com/litedb-org/LiteDB) | Passed | 100,000 | 20/20 | 0.051700 / 0.157800 | 19,342.4 / 6,337.1 | 5,170.000 / 15,780.000 |

### 1,000,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 1,000,000 | 20/20 | 0.005200 / 0.028200 | 192,307.7 / 35,461.0 | 5,200.000 / 28,200.000 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 1,000,000 | 20/20 | 0.014600 / 0.051900 | 68,493.2 / 19,267.8 | 14,600.000 / 51,900.000 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | PreparationTimedOut | 1,000,000 | 0/20 | — / — | — / — | — / — |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 1,000,000 | 20/20 | 0.015100 / 0.054300 | 66,225.2 / 18,416.2 | 15,100.000 / 54,300.000 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | PreparationTimedOut | 1,000,000 | 0/20 | — / — | — / — | — / — |
| [LiteDB](https://github.com/litedb-org/LiteDB) | Passed | 1,000,000 | 20/20 | 0.060400 / 0.144000 | 16,556.3 / 6,944.4 | 60,400.000 / 144,000.000 |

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
| CPU | AMD EPYC 9V45 96-Core Processor                 |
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

- **KeyValue.DirBased.Table / 1,000,000:** preparation reached the five-minute limit after 335,401 records (300,488.6 ms).
- **CDNTable / 1,000,000:** preparation reached the five-minute limit after 425,700 records (300,006.1 ms).

All operation stages for runs that completed initial preparation passed; 2 provider/count runs were skipped by the preparation time limit.

## Scope Notes

- KeyValue.WebStorageBased.Table is not executed here because it requires browser WebAssembly DOM Storage.
- DatabaseInterface is the shared table API, not a standalone storage provider.
- CDNTable uses an in-memory DataRegister in this benchmark; no network/CDN throughput is measured.
- LiteDB is tested as an embedded single-file database using stable LiteDB 5.0.21 and Direct connection mode.
- Compare reports only when runner image, runtime, commit, record shape, operation, and Count are comparable.
