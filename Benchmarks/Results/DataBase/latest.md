# Incs Database Performance Benchmarks

> **Last Updated:** 2027-01-01 12:54:25 UTC
> **Platform:** Microsoft Windows 10.0.26100
> **Runtime:** .NET 11.0.1
> **CPU:** INTEL(R) XEON(R) PLATINUM 8573C
> **RAM:** 15.99 GB
> **Logical processors:** 4
> **Commit:** [e975652877b123f5752488225f21fef4fc17ce65](https://github.com/rootflood/Incs/commit/e975652877b123f5752488225f21fef4fc17ce65)
> **Workflow run:** [53139596000](https://github.com/rootflood/Incs/actions/runs/53139596000)
> **Run note:** —

---

## Overview

This benchmark compares five Monsajem_Incs database providers. For each provider and dataset size, the runner attempts to prepare exactly Count records. If initial seeding reaches the five-minute limit, that provider/count run is recorded as PreparationTimedOut and skipped. A successfully prepared table then receives four measured stages in this order: FindItem, Update, Insert, Delete. Each stage measures 20 individual actions against records distributed across the original dataset.

### Key Takeaways

- **FindItem_1:** 100: fastest **CDNTable** (0.000300 ms/action); slowest **KeyValue.DirBased.Table** (0.166700 ms/action); 1,000: fastest **CDNTable** (0.001500 ms/action); slowest **KeyValue.DirBased.Table** (0.198600 ms/action); 10,000: fastest **CDNTable** (0.000600 ms/action); slowest **KeyValue.DirBased.Table** (0.182200 ms/action); 100,000: fastest **CDNTable** (0.001000 ms/action); slowest **KeyValue.DirBased.Table** (0.246000 ms/action); 1,000,000: fastest **ArrayTable** (0.002500 ms/action); slowest **DirectoryTable** (0.108900 ms/action)
- **Update_2:** 100: fastest **ArrayTable** (0.001800 ms/action); slowest **KeyValue.DirBased.Table** (0.428000 ms/action); 1,000: fastest **CDNTable** (0.002800 ms/action); slowest **KeyValue.DirBased.Table** (0.557100 ms/action); 10,000: fastest **CDNTable** (0.002200 ms/action); slowest **KeyValue.DirBased.Table** (0.502100 ms/action); 100,000: fastest **CDNTable** (0.003000 ms/action); slowest **KeyValue.DirBased.Table** (0.605400 ms/action); 1,000,000: fastest **ArrayTable** (0.006000 ms/action); slowest **DirectoryTable** (0.231500 ms/action)
- **Insert_3:** 100: fastest **ArrayTable** (0.001000 ms/action); slowest **KeyValue.DirBased.Table** (0.372800 ms/action); 1,000: fastest **ArrayTable** (0.003100 ms/action); slowest **KeyValue.DirBased.Table** (4.069900 ms/action); 10,000: fastest **ArrayTable** (0.004200 ms/action); slowest **CDNTable** (0.875600 ms/action); 100,000: fastest **ArrayTable** (0.002800 ms/action); slowest **KeyValue.DirBased.Table** (0.431500 ms/action); 1,000,000: fastest **ArrayTable** (0.003100 ms/action); slowest **ArrayTable** (0.156000 ms/action)
- **Delete_4:** 100: fastest **ArrayTable** (0.001500 ms/action); slowest **KeyValue.DirBased.Table** (0.280400 ms/action); 1,000: fastest **ArrayTable** (0.004300 ms/action); slowest **KeyValue.DirBased.Table** (0.322000 ms/action); 10,000: fastest **ArrayTable** (0.006600 ms/action); slowest **CDNTable** (1.387400 ms/action); 100,000: fastest **ArrayTable** (0.006400 ms/action); slowest **CDNTable** (2.935200 ms/action); 1,000,000: fastest **ArrayTable** (0.005300 ms/action); slowest **DirectoryTable** (0.084700 ms/action)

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
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 100 | 20/20 | 0.000500 / 0.078500 | 2,000,000.0 / 12,738.9 | 0.050 / 7.850 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 100 | 20/20 | 0.001300 / 0.123300 | 769,230.8 / 8,110.3 | 0.130 / 12.330 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 100 | 20/20 | 0.030100 / 0.166700 | 33,222.6 / 5,998.8 | 3.010 / 16.670 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 100 | 20/20 | 0.001800 / 0.111400 | 555,555.6 / 8,976.7 | 0.180 / 11.140 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 100 | 20/20 | 0.000300 / 0.069300 | 3,333,333.3 / 14,430.0 | 0.030 / 6.930 |

### 1,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 1,000 | 20/20 | 0.001600 / 0.087700 | 625,000.0 / 11,402.5 | 1.600 / 87.700 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 1,000 | 20/20 | 0.005100 / 0.122900 | 196,078.4 / 8,136.7 | 5.100 / 122.900 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 1,000 | 20/20 | 0.033200 / 0.198600 | 30,120.5 / 5,035.2 | 33.200 / 198.600 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 1,000 | 20/20 | 0.004000 / 0.083200 | 250,000.0 / 12,019.2 | 4.000 / 83.200 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 1,000 | 20/20 | 0.001500 / 0.061400 | 666,666.7 / 16,286.6 | 1.500 / 61.400 |

### 10,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 10,000 | 20/20 | 0.002500 / 0.084800 | 400,000.0 / 11,792.5 | 25.000 / 848.000 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 10,000 | 20/20 | 0.004800 / 0.077400 | 208,333.3 / 12,919.9 | 48.000 / 774.000 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 10,000 | 20/20 | 0.032300 / 0.182200 | 30,959.8 / 5,488.5 | 323.000 / 1,822.000 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 10,000 | 20/20 | 0.005500 / 0.103200 | 181,818.2 / 9,689.9 | 55.000 / 1,032.000 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 10,000 | 20/20 | 0.000600 / 0.058300 | 1,666,666.7 / 17,152.7 | 6.000 / 583.000 |

### 100,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 100,000 | 20/20 | 0.003100 / 0.073900 | 322,580.6 / 13,531.8 | 310.000 / 7,390.000 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 100,000 | 20/20 | 0.007000 / 0.109400 | 142,857.1 / 9,140.8 | 700.000 / 10,940.000 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 100,000 | 20/20 | 0.048300 / 0.246000 | 20,703.9 / 4,065.0 | 4,830.000 / 24,600.000 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 100,000 | 20/20 | 0.006600 / 0.106900 | 151,515.2 / 9,354.5 | 660.000 / 10,690.000 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 100,000 | 20/20 | 0.001000 / 0.080400 | 1,000,000.0 / 12,437.8 | 100.000 / 8,040.000 |

### 1,000,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 1,000,000 | 20/20 | 0.002500 / 0.106500 | 400,000.0 / 9,389.7 | 2,500.000 / 106,500.000 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 1,000,000 | 20/20 | 0.008800 / 0.108900 | 113,636.4 / 9,182.7 | 8,800.000 / 108,900.000 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | PreparationTimedOut | 1,000,000 | 0/20 | — / — | — / — | — / — |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 1,000,000 | 20/20 | 0.008100 / 0.106200 | 123,456.8 / 9,416.2 | 8,100.000 / 106,200.000 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | PreparationTimedOut | 1,000,000 | 0/20 | — / — | — / — | — / — |

---

## Update_2 Performance

Twenty updates to distributed, distinct seeded records. The new payload remains in place for the later stages; it is not restored by refilling the table.

### 100 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 100 | 20/20 | 0.001800 / 0.094800 | 555,555.6 / 10,548.5 | 0.180 / 9.480 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 100 | 20/20 | 0.011400 / 0.154400 | 87,719.3 / 6,476.7 | 1.140 / 15.440 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 100 | 20/20 | 0.162600 / 0.428000 | 6,150.1 / 2,336.4 | 16.260 / 42.800 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 100 | 20/20 | 0.016700 / 0.197000 | 59,880.2 / 5,076.1 | 1.670 / 19.700 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 100 | 20/20 | 0.002300 / 0.206800 | 434,782.6 / 4,835.6 | 0.230 / 20.680 |

### 1,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 1,000 | 20/20 | 0.005000 / 0.160900 | 200,000.0 / 6,215.0 | 5.000 / 160.900 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 1,000 | 20/20 | 0.019400 / 0.302200 | 51,546.4 / 3,309.1 | 19.400 / 302.200 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 1,000 | 20/20 | 0.183500 / 0.557100 | 5,449.6 / 1,795.0 | 183.500 / 557.100 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 1,000 | 20/20 | 0.017000 / 0.208100 | 58,823.5 / 4,805.4 | 17.000 / 208.100 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 1,000 | 20/20 | 0.002800 / 0.113200 | 357,142.9 / 8,833.9 | 2.800 / 113.200 |

### 10,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 10,000 | 20/20 | 0.005600 / 0.140800 | 178,571.4 / 7,102.3 | 56.000 / 1,408.000 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 10,000 | 20/20 | 0.028600 / 0.344900 | 34,965.0 / 2,899.4 | 286.000 / 3,449.000 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 10,000 | 20/20 | 0.172100 / 0.502100 | 5,810.6 / 1,991.6 | 1,721.000 / 5,021.000 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 10,000 | 20/20 | 0.021000 / 0.218500 | 47,619.0 / 4,576.7 | 210.000 / 2,185.000 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 10,000 | 20/20 | 0.002200 / 0.107900 | 454,545.5 / 9,267.8 | 22.000 / 1,079.000 |

### 100,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 100,000 | 20/20 | 0.006900 / 0.178800 | 144,927.5 / 5,592.8 | 690.000 / 17,880.000 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 100,000 | 20/20 | 0.024300 / 0.216500 | 41,152.3 / 4,618.9 | 2,430.000 / 21,650.000 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 100,000 | 20/20 | 0.191300 / 0.605400 | 5,227.4 / 1,651.8 | 19,130.000 / 60,540.000 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 100,000 | 20/20 | 0.027600 / 0.238100 | 36,231.9 / 4,199.9 | 2,760.000 / 23,810.000 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 100,000 | 20/20 | 0.003000 / 0.123700 | 333,333.3 / 8,084.1 | 300.000 / 12,370.000 |

### 1,000,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 1,000,000 | 20/20 | 0.006000 / 0.171000 | 166,666.7 / 5,848.0 | 6,000.000 / 171,000.000 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 1,000,000 | 20/20 | 0.024500 / 0.231500 | 40,816.3 / 4,319.7 | 24,500.000 / 231,500.000 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | PreparationTimedOut | 1,000,000 | 0/20 | — / — | — / — | — / — |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 1,000,000 | 20/20 | 0.020100 / 0.217300 | 49,751.2 / 4,601.9 | 20,100.000 / 217,300.000 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | PreparationTimedOut | 1,000,000 | 0/20 | — / — | — / — | — / — |

---

## Insert_3 Performance

Twenty new records are inserted individually using odd keys interleaved between the seeded even keys, one in each of 20 equal-width regions.

### 100 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 100 | 20/20 | 0.001000 / 0.078000 | 1,000,000.0 / 12,820.5 | 0.100 / 7.800 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 100 | 20/20 | 0.006000 / 0.122800 | 166,666.7 / 8,143.3 | 0.600 / 12.280 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 100 | 20/20 | 0.144300 / 0.372800 | 6,930.0 / 2,682.4 | 14.430 / 37.280 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 100 | 20/20 | 0.008000 / 0.138500 | 125,000.0 / 7,220.2 | 0.800 / 13.850 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 100 | 20/20 | 0.001100 / 0.096400 | 909,090.9 / 10,373.4 | 0.110 / 9.640 |

### 1,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 1,000 | 20/20 | 0.003100 / 0.143500 | 322,580.6 / 6,968.6 | 3.100 / 143.500 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 1,000 | 20/20 | 0.009000 / 0.158400 | 111,111.1 / 6,313.1 | 9.000 / 158.400 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 1,000 | 20/20 | 0.172500 / 4.069900 | 5,797.1 / 245.7 | 172.500 / 4,069.900 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 1,000 | 20/20 | 0.007700 / 0.135000 | 129,870.1 / 7,407.4 | 7.700 / 135.000 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 1,000 | 20/20 | 0.004900 / 0.087100 | 204,081.6 / 11,481.1 | 4.900 / 87.100 |

### 10,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 10,000 | 20/20 | 0.004200 / 0.122300 | 238,095.2 / 8,176.6 | 42.000 / 1,223.000 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 10,000 | 20/20 | 0.012200 / 0.177600 | 81,967.2 / 5,630.6 | 122.000 / 1,776.000 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 10,000 | 20/20 | 0.140300 / 0.361200 | 7,127.6 / 2,768.5 | 1,403.000 / 3,612.000 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 10,000 | 20/20 | 0.009300 / 0.126200 | 107,526.9 / 7,923.9 | 93.000 / 1,262.000 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 10,000 | 20/20 | 0.009600 / 0.875600 | 104,166.7 / 1,142.1 | 96.000 / 8,756.000 |

### 100,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 100,000 | 20/20 | 0.002800 / 0.113500 | 357,142.9 / 8,810.6 | 280.000 / 11,350.000 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 100,000 | 20/20 | 0.007300 / 0.176800 | 136,986.3 / 5,656.1 | 730.000 / 17,680.000 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 100,000 | 20/20 | 0.204800 / 0.431500 | 4,882.8 / 2,317.5 | 20,480.000 / 43,150.000 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 100,000 | 20/20 | 0.011700 / 0.153400 | 85,470.1 / 6,518.9 | 1,170.000 / 15,340.000 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 100,000 | 20/20 | 0.180800 / 0.383400 | 5,531.0 / 2,608.2 | 18,080.000 / 38,340.000 |

### 1,000,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 1,000,000 | 20/20 | 0.003100 / 0.156000 | 322,580.6 / 6,410.3 | 3,100.000 / 156,000.000 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 1,000,000 | 20/20 | 0.010100 / 0.120600 | 99,009.9 / 8,291.9 | 10,100.000 / 120,600.000 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | PreparationTimedOut | 1,000,000 | 0/20 | — / — | — / — | — / — |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 1,000,000 | 20/20 | 0.009600 / 0.104800 | 104,166.7 / 9,542.0 | 9,600.000 / 104,800.000 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | PreparationTimedOut | 1,000,000 | 0/20 | — / — | — / — | — / — |

---

## Delete_4 Performance

Twenty different distributed seeded even-key records are deleted individually by key in descending region order.

### 100 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 100 | 20/20 | 0.001500 / 0.030400 | 666,666.7 / 32,894.7 | 0.150 / 3.040 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 100 | 20/20 | 0.007600 / 0.108800 | 131,578.9 / 9,191.2 | 0.760 / 10.880 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 100 | 20/20 | 0.101100 / 0.280400 | 9,891.2 / 3,566.3 | 10.110 / 28.040 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 100 | 20/20 | 0.009700 / 0.082800 | 103,092.8 / 12,077.3 | 0.970 / 8.280 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 100 | 20/20 | 0.001700 / 0.041900 | 588,235.3 / 23,866.3 | 0.170 / 4.190 |

### 1,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 1,000 | 20/20 | 0.004300 / 0.062800 | 232,558.1 / 15,923.6 | 4.300 / 62.800 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 1,000 | 20/20 | 0.011400 / 0.102200 | 87,719.3 / 9,784.7 | 11.400 / 102.200 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 1,000 | 20/20 | 0.123900 / 0.322000 | 8,071.0 / 3,105.6 | 123.900 / 322.000 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 1,000 | 20/20 | 0.010100 / 0.070100 | 99,009.9 / 14,265.3 | 10.100 / 70.100 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 1,000 | 20/20 | 0.005800 / 0.038400 | 172,413.8 / 26,041.7 | 5.800 / 38.400 |

### 10,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 10,000 | 20/20 | 0.006600 / 0.051400 | 151,515.2 / 19,455.3 | 66.000 / 514.000 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 10,000 | 20/20 | 0.016000 / 0.090400 | 62,500.0 / 11,061.9 | 160.000 / 904.000 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 10,000 | 20/20 | 0.114400 / 0.298000 | 8,741.3 / 3,355.7 | 1,144.000 / 2,980.000 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 10,000 | 20/20 | 0.013000 / 0.093200 | 76,923.1 / 10,729.6 | 130.000 / 932.000 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 10,000 | 20/20 | 0.010400 / 1.387400 | 96,153.8 / 720.8 | 104.000 / 13,874.000 |

### 100,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 100,000 | 20/20 | 0.006400 / 0.052700 | 156,250.0 / 18,975.3 | 640.000 / 5,270.000 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 100,000 | 20/20 | 0.012300 / 0.082100 | 81,300.8 / 12,180.3 | 1,230.000 / 8,210.000 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Passed | 100,000 | 20/20 | 0.148700 / 0.359700 | 6,724.9 / 2,780.1 | 14,870.000 / 35,970.000 |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 100,000 | 20/20 | 0.015700 / 0.091900 | 63,694.3 / 10,881.4 | 1,570.000 / 9,190.000 |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Passed | 100,000 | 20/20 | 0.174600 / 2.935200 | 5,727.4 / 340.7 | 17,460.000 / 293,520.000 |

### 1,000,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Passed | 1,000,000 | 20/20 | 0.005300 / 0.060100 | 188,679.2 / 16,638.9 | 5,300.000 / 60,100.000 |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Passed | 1,000,000 | 20/20 | 0.017500 / 0.084700 | 57,142.9 / 11,806.4 | 17,500.000 / 84,700.000 |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | PreparationTimedOut | 1,000,000 | 0/20 | — / — | — / — | — / — |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Passed | 1,000,000 | 20/20 | 0.017100 / 0.083000 | 58,479.5 / 12,048.2 | 17,100.000 / 83,000.000 |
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
| CPU | INTEL(R) XEON(R) PLATINUM 8573C |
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

- Expected provider/Count runs: **25**
- Provider/Count runs passed / failed / preparation timeouts / incomplete / missing: **23 / 0 / 2 / 0 / 0**
- Expected operation stages: **100**
- Passed: **92**
- Failed: **0**
- Preparation timed out: **8**
- Incomplete: **0**
- Missing: **0**

### Runs skipped by the preparation time limit

- **KeyValue.DirBased.Table / 1,000,000:** preparation reached the five-minute limit after 298,769 records (303,259.3 ms).
- **CDNTable / 1,000,000:** preparation reached the five-minute limit after 336,012 records (300,005.8 ms).

All operation stages for runs that completed initial preparation passed; 2 provider/count runs were skipped by the preparation time limit.

## Scope Notes

- KeyValue.WebStorageBased.Table is not executed here because it requires browser WebAssembly DOM Storage.
- DatabaseInterface is the shared table API, not a standalone storage provider.
- CDNTable uses an in-memory DataRegister in this benchmark; no network/CDN throughput is measured.
- Compare reports only when runner image, runtime, commit, record shape, operation, and Count are comparable.
