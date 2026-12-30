# Incs Database Performance Benchmarks

> **Last Updated:** 2026-12-30 09:40:53 UTC
> **Platform:** Microsoft Windows 10.0.26100
> **Runtime:** .NET 8.0.34
> **CPU:** AMD EPYC 7763 64-Core Processor                
> **RAM:** 15.99 GB
> **Logical processors:** 4
> **Commit:** [c6fc14aad88789e8f33f251ba54fd348a358ef61](https://github.com/rootflood/Incs/commit/c6fc14aad88789e8f33f251ba54fd348a358ef61)
> **Workflow run:** [52707572048](https://github.com/rootflood/Incs/actions/runs/52707572048)
> **Run note:** —

---

## Overview

This benchmark compares five Monsajem_Incs database providers. For each provider and dataset size, the database is prepared once with exactly Count records. The same in-memory or file-backed table then receives four measured stages in this order: FindItem, Update, Insert, Delete. Each stage measures 20 individual actions against records distributed across the original dataset.

### Key Takeaways

- **FindItem_1:** 100: no complete result; 1,000: no complete result; 10,000: no complete result; 1,000,000: no complete result
- **Update_2:** 100: no complete result; 1,000: no complete result; 10,000: no complete result; 1,000,000: no complete result
- **Insert_3:** 100: no complete result; 1,000: no complete result; 10,000: no complete result; 1,000,000: no complete result
- **Delete_4:** 100: no complete result; 1,000: no complete result; 10,000: no complete result; 1,000,000: no complete result

- **Operation stages:** 0 passed, 0 failed, 0 incomplete, 80 missing out of 80.
- **Dataset preparations:** 20 provider/count runs; each measured database is filled only once.
- **Provider/count run outcomes:** 16 passed, 3 failed, 1 incomplete, 0 missing.
- **Execution:** manual dispatch only; one Windows runner; one process at a time; no parallel provider/count tests.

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
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Missing | 100 | 0/20 | — / — | — / — | — / — |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Missing | 100 | 0/20 | — / — | — / — | — / — |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Missing | 100 | 0/20 | — / — | — / — | — / — |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Missing | 100 | 0/20 | — / — | — / — | — / — |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Missing | 100 | 0/20 | — / — | — / — | — / — |

### 1,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Missing | 1,000 | 0/20 | — / — | — / — | — / — |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Missing | 1,000 | 0/20 | — / — | — / — | — / — |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Missing | 1,000 | 0/20 | — / — | — / — | — / — |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Missing | 1,000 | 0/20 | — / — | — / — | — / — |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Missing | 1,000 | 0/20 | — / — | — / — | — / — |

### 10,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Missing | 10,000 | 0/20 | — / — | — / — | — / — |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Missing | 10,000 | 0/20 | — / — | — / — | — / — |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Missing | 10,000 | 0/20 | — / — | — / — | — / — |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Missing | 10,000 | 0/20 | — / — | — / — | — / — |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Missing | 10,000 | 0/20 | — / — | — / — | — / — |

### 1,000,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Missing | 1,000,000 | 0/20 | — / — | — / — | — / — |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Missing | 1,000,000 | 0/20 | — / — | — / — | — / — |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Missing | 1,000,000 | 0/20 | — / — | — / — | — / — |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Missing | 1,000,000 | 0/20 | — / — | — / — | — / — |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Missing | 1,000,000 | 0/20 | — / — | — / — | — / — |

---

## Update_2 Performance

Twenty updates to distributed, distinct seeded records. The new payload remains in place for the later stages; it is not restored by refilling the table.

### 100 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Missing | 100 | 0/20 | — / — | — / — | — / — |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Missing | 100 | 0/20 | — / — | — / — | — / — |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Missing | 100 | 0/20 | — / — | — / — | — / — |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Missing | 100 | 0/20 | — / — | — / — | — / — |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Missing | 100 | 0/20 | — / — | — / — | — / — |

### 1,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Missing | 1,000 | 0/20 | — / — | — / — | — / — |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Missing | 1,000 | 0/20 | — / — | — / — | — / — |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Missing | 1,000 | 0/20 | — / — | — / — | — / — |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Missing | 1,000 | 0/20 | — / — | — / — | — / — |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Missing | 1,000 | 0/20 | — / — | — / — | — / — |

### 10,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Missing | 10,000 | 0/20 | — / — | — / — | — / — |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Missing | 10,000 | 0/20 | — / — | — / — | — / — |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Missing | 10,000 | 0/20 | — / — | — / — | — / — |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Missing | 10,000 | 0/20 | — / — | — / — | — / — |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Missing | 10,000 | 0/20 | — / — | — / — | — / — |

### 1,000,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Missing | 1,000,000 | 0/20 | — / — | — / — | — / — |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Missing | 1,000,000 | 0/20 | — / — | — / — | — / — |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Missing | 1,000,000 | 0/20 | — / — | — / — | — / — |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Missing | 1,000,000 | 0/20 | — / — | — / — | — / — |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Missing | 1,000,000 | 0/20 | — / — | — / — | — / — |

---

## Insert_3 Performance

Twenty new records are inserted individually using odd keys interleaved between the seeded even keys, one in each of 20 equal-width regions.

### 100 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Missing | 100 | 0/20 | — / — | — / — | — / — |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Missing | 100 | 0/20 | — / — | — / — | — / — |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Missing | 100 | 0/20 | — / — | — / — | — / — |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Missing | 100 | 0/20 | — / — | — / — | — / — |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Missing | 100 | 0/20 | — / — | — / — | — / — |

### 1,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Missing | 1,000 | 0/20 | — / — | — / — | — / — |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Missing | 1,000 | 0/20 | — / — | — / — | — / — |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Missing | 1,000 | 0/20 | — / — | — / — | — / — |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Missing | 1,000 | 0/20 | — / — | — / — | — / — |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Missing | 1,000 | 0/20 | — / — | — / — | — / — |

### 10,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Missing | 10,000 | 0/20 | — / — | — / — | — / — |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Missing | 10,000 | 0/20 | — / — | — / — | — / — |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Missing | 10,000 | 0/20 | — / — | — / — | — / — |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Missing | 10,000 | 0/20 | — / — | — / — | — / — |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Missing | 10,000 | 0/20 | — / — | — / — | — / — |

### 1,000,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Missing | 1,000,000 | 0/20 | — / — | — / — | — / — |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Missing | 1,000,000 | 0/20 | — / — | — / — | — / — |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Missing | 1,000,000 | 0/20 | — / — | — / — | — / — |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Missing | 1,000,000 | 0/20 | — / — | — / — | — / — |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Missing | 1,000,000 | 0/20 | — / — | — / — | — / — |

---

## Delete_4 Performance

Twenty different distributed seeded even-key records are deleted individually by key in descending region order.

### 100 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Missing | 100 | 0/20 | — / — | — / — | — / — |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Missing | 100 | 0/20 | — / — | — / — | — / — |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Missing | 100 | 0/20 | — / — | — / — | — / — |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Missing | 100 | 0/20 | — / — | — / — | — / — |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Missing | 100 | 0/20 | — / — | — / — | — / — |

### 1,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Missing | 1,000 | 0/20 | — / — | — / — | — / — |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Missing | 1,000 | 0/20 | — / — | — / — | — / — |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Missing | 1,000 | 0/20 | — / — | — / — | — / — |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Missing | 1,000 | 0/20 | — / — | — / — | — / — |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Missing | 1,000 | 0/20 | — / — | — / — | — / — |

### 10,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Missing | 10,000 | 0/20 | — / — | — / — | — / — |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Missing | 10,000 | 0/20 | — / — | — / — | — / — |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Missing | 10,000 | 0/20 | — / — | — / — | — / — |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Missing | 10,000 | 0/20 | — / — | — / — | — / — |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Missing | 10,000 | 0/20 | — / — | — / — | — / — |

### 1,000,000 records

| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |
|:--|:--:|--:|--:|--:|--:|--:|
| [ArrayTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs) | Missing | 1,000,000 | 0/20 | — / — | — / — | — / — |
| [DirectoryTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs) | Missing | 1,000,000 | 0/20 | — / — | — / — | — / — |
| [KeyValue.DirBased.Table](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs) | Missing | 1,000,000 | 0/20 | — / — | — / — | — / — |
| [StreamTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs) | Missing | 1,000,000 | 0/20 | — / — | — / — | — / — |
| [CDNTable](https://github.com/rootflood/Incs/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs) | Missing | 1,000,000 | 0/20 | — / — | — / — | — / — |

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

There is no two-minute per-test timeout. The GitHub Actions job still has a configured job-level ceiling of 360 minutes; that platform/workflow limit applies to the complete suite.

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
| Per-test timeout | None |
| Workflow job timeout | 360 minutes |
| Automatic triggers | Disabled; workflow_dispatch only |

## Running Benchmarks

Open the [database performance workflow](https://github.com/rootflood/Incs/actions/workflows/database-performance.yml), select **Run workflow**, choose a branch, and start it. The optional run description is copied into this report.

```bash
gh workflow run database-performance.yml --ref main
```

Raw per-provider/Count JSON, this Markdown report, and the CSV summary are uploaded as one workflow artifact. The latest Markdown and CSV reports are committed to the selected branch.

## Results Summary

- Expected provider/Count runs: **20**
- Provider/Count runs passed / failed / incomplete / missing: **16 / 3 / 1 / 0**
- Expected operation stages: **80**
- Passed: **0**
- Failed: **0**
- Incomplete: **0**
- Missing: **80**

### Provider/count run failures

- **KeyValue.DirBased.Table / 100:** Failed. System.InvalidOperationException: FindItem verification failed for key 2.     at Program.RunFindItem(Table`2 table, Int32[] positions, OperationResult operation) in D:\a\Incs\Incs\Benchmarks\Datawork\DatabaseProviders\Program.cs:line 246     at Program.<>c__DisplayClass7_0.<RunBenchmark>b__0(OperationResult operation) in D:\a\Incs\Incs\Benchmarks\Datawork\DatabaseProviders\Program.cs:line 145     at Program.RunOperation(BenchmarkResult result, String output, String name, Action`1 execute) in D:\
- **KeyValue.DirBased.Table / 1,000:** Failed. System.InvalidOperationException: FindItem verification failed for key 20.     at Program.RunFindItem(Table`2 table, Int32[] positions, OperationResult operation) in D:\a\Incs\Incs\Benchmarks\Datawork\DatabaseProviders\Program.cs:line 246     at Program.<>c__DisplayClass7_0.<RunBenchmark>b__0(OperationResult operation) in D:\a\Incs\Incs\Benchmarks\Datawork\DatabaseProviders\Program.cs:line 145     at Program.RunOperation(BenchmarkResult result, String output, String name, Action`1 execute) in D:
- **KeyValue.DirBased.Table / 10,000:** Failed. System.InvalidOperationException: FindItem verification failed for key 5200.     at Program.RunFindItem(Table`2 table, Int32[] positions, OperationResult operation) in D:\a\Incs\Incs\Benchmarks\Datawork\DatabaseProviders\Program.cs:line 246     at Program.<>c__DisplayClass7_0.<RunBenchmark>b__0(OperationResult operation) in D:\a\Incs\Incs\Benchmarks\Datawork\DatabaseProviders\Program.cs:line 145     at Program.RunOperation(BenchmarkResult result, String output, String name, Action`1 execute) in 
- **KeyValue.DirBased.Table / 1,000,000:** Running. Running

### Incomplete or failed operation stages

- **ArrayTable / 100 / FindItem_1:** Missing (0/20 actions). Operation did not produce a result.
- **ArrayTable / 100 / Update_2:** Missing (0/20 actions). Operation did not produce a result.
- **ArrayTable / 100 / Insert_3:** Missing (0/20 actions). Operation did not produce a result.
- **ArrayTable / 100 / Delete_4:** Missing (0/20 actions). Operation did not produce a result.
- **ArrayTable / 1,000 / FindItem_1:** Missing (0/20 actions). Operation did not produce a result.
- **ArrayTable / 1,000 / Update_2:** Missing (0/20 actions). Operation did not produce a result.
- **ArrayTable / 1,000 / Insert_3:** Missing (0/20 actions). Operation did not produce a result.
- **ArrayTable / 1,000 / Delete_4:** Missing (0/20 actions). Operation did not produce a result.
- **ArrayTable / 10,000 / FindItem_1:** Missing (0/20 actions). Operation did not produce a result.
- **ArrayTable / 10,000 / Update_2:** Missing (0/20 actions). Operation did not produce a result.
- **ArrayTable / 10,000 / Insert_3:** Missing (0/20 actions). Operation did not produce a result.
- **ArrayTable / 10,000 / Delete_4:** Missing (0/20 actions). Operation did not produce a result.
- **ArrayTable / 1,000,000 / FindItem_1:** Missing (0/20 actions). Operation did not produce a result.
- **ArrayTable / 1,000,000 / Update_2:** Missing (0/20 actions). Operation did not produce a result.
- **ArrayTable / 1,000,000 / Insert_3:** Missing (0/20 actions). Operation did not produce a result.
- **ArrayTable / 1,000,000 / Delete_4:** Missing (0/20 actions). Operation did not produce a result.
- **DirectoryTable / 100 / FindItem_1:** Missing (0/20 actions). Operation did not produce a result.
- **DirectoryTable / 100 / Update_2:** Missing (0/20 actions). Operation did not produce a result.
- **DirectoryTable / 100 / Insert_3:** Missing (0/20 actions). Operation did not produce a result.
- **DirectoryTable / 100 / Delete_4:** Missing (0/20 actions). Operation did not produce a result.
- **DirectoryTable / 1,000 / FindItem_1:** Missing (0/20 actions). Operation did not produce a result.
- **DirectoryTable / 1,000 / Update_2:** Missing (0/20 actions). Operation did not produce a result.
- **DirectoryTable / 1,000 / Insert_3:** Missing (0/20 actions). Operation did not produce a result.
- **DirectoryTable / 1,000 / Delete_4:** Missing (0/20 actions). Operation did not produce a result.
- **DirectoryTable / 10,000 / FindItem_1:** Missing (0/20 actions). Operation did not produce a result.
- **DirectoryTable / 10,000 / Update_2:** Missing (0/20 actions). Operation did not produce a result.
- **DirectoryTable / 10,000 / Insert_3:** Missing (0/20 actions). Operation did not produce a result.
- **DirectoryTable / 10,000 / Delete_4:** Missing (0/20 actions). Operation did not produce a result.
- **DirectoryTable / 1,000,000 / FindItem_1:** Missing (0/20 actions). Operation did not produce a result.
- **DirectoryTable / 1,000,000 / Update_2:** Missing (0/20 actions). Operation did not produce a result.
- **DirectoryTable / 1,000,000 / Insert_3:** Missing (0/20 actions). Operation did not produce a result.
- **DirectoryTable / 1,000,000 / Delete_4:** Missing (0/20 actions). Operation did not produce a result.
- **KeyValue.DirBased.Table / 100 / FindItem_1:** Missing (0/20 actions). System.InvalidOperationException: FindItem verification failed for key 2.     at Program.RunFindItem(Table`2 table, Int32[] positions, OperationResult operation) in D:\a\Incs\Incs\Benchmarks\Datawork\DatabaseProviders\Program.cs:line 246     at Program.<>c__DisplayClass7_0.<RunBenchmark>b__0(OperationResult operation) in D:\a\Incs\Incs\Benchmarks\Datawork\DatabaseProviders\Program.cs:line 145     at Program.RunOperation(BenchmarkResult result, String output, String name, Action`1 execute) in D:\
- **KeyValue.DirBased.Table / 100 / Update_2:** Missing (0/20 actions). System.InvalidOperationException: FindItem verification failed for key 2.     at Program.RunFindItem(Table`2 table, Int32[] positions, OperationResult operation) in D:\a\Incs\Incs\Benchmarks\Datawork\DatabaseProviders\Program.cs:line 246     at Program.<>c__DisplayClass7_0.<RunBenchmark>b__0(OperationResult operation) in D:\a\Incs\Incs\Benchmarks\Datawork\DatabaseProviders\Program.cs:line 145     at Program.RunOperation(BenchmarkResult result, String output, String name, Action`1 execute) in D:\
- **KeyValue.DirBased.Table / 100 / Insert_3:** Missing (0/20 actions). System.InvalidOperationException: FindItem verification failed for key 2.     at Program.RunFindItem(Table`2 table, Int32[] positions, OperationResult operation) in D:\a\Incs\Incs\Benchmarks\Datawork\DatabaseProviders\Program.cs:line 246     at Program.<>c__DisplayClass7_0.<RunBenchmark>b__0(OperationResult operation) in D:\a\Incs\Incs\Benchmarks\Datawork\DatabaseProviders\Program.cs:line 145     at Program.RunOperation(BenchmarkResult result, String output, String name, Action`1 execute) in D:\
- **KeyValue.DirBased.Table / 100 / Delete_4:** Missing (0/20 actions). System.InvalidOperationException: FindItem verification failed for key 2.     at Program.RunFindItem(Table`2 table, Int32[] positions, OperationResult operation) in D:\a\Incs\Incs\Benchmarks\Datawork\DatabaseProviders\Program.cs:line 246     at Program.<>c__DisplayClass7_0.<RunBenchmark>b__0(OperationResult operation) in D:\a\Incs\Incs\Benchmarks\Datawork\DatabaseProviders\Program.cs:line 145     at Program.RunOperation(BenchmarkResult result, String output, String name, Action`1 execute) in D:\
- **KeyValue.DirBased.Table / 1,000 / FindItem_1:** Missing (0/20 actions). System.InvalidOperationException: FindItem verification failed for key 20.     at Program.RunFindItem(Table`2 table, Int32[] positions, OperationResult operation) in D:\a\Incs\Incs\Benchmarks\Datawork\DatabaseProviders\Program.cs:line 246     at Program.<>c__DisplayClass7_0.<RunBenchmark>b__0(OperationResult operation) in D:\a\Incs\Incs\Benchmarks\Datawork\DatabaseProviders\Program.cs:line 145     at Program.RunOperation(BenchmarkResult result, String output, String name, Action`1 execute) in D:
- **KeyValue.DirBased.Table / 1,000 / Update_2:** Missing (0/20 actions). System.InvalidOperationException: FindItem verification failed for key 20.     at Program.RunFindItem(Table`2 table, Int32[] positions, OperationResult operation) in D:\a\Incs\Incs\Benchmarks\Datawork\DatabaseProviders\Program.cs:line 246     at Program.<>c__DisplayClass7_0.<RunBenchmark>b__0(OperationResult operation) in D:\a\Incs\Incs\Benchmarks\Datawork\DatabaseProviders\Program.cs:line 145     at Program.RunOperation(BenchmarkResult result, String output, String name, Action`1 execute) in D:
- **KeyValue.DirBased.Table / 1,000 / Insert_3:** Missing (0/20 actions). System.InvalidOperationException: FindItem verification failed for key 20.     at Program.RunFindItem(Table`2 table, Int32[] positions, OperationResult operation) in D:\a\Incs\Incs\Benchmarks\Datawork\DatabaseProviders\Program.cs:line 246     at Program.<>c__DisplayClass7_0.<RunBenchmark>b__0(OperationResult operation) in D:\a\Incs\Incs\Benchmarks\Datawork\DatabaseProviders\Program.cs:line 145     at Program.RunOperation(BenchmarkResult result, String output, String name, Action`1 execute) in D:
- **KeyValue.DirBased.Table / 1,000 / Delete_4:** Missing (0/20 actions). System.InvalidOperationException: FindItem verification failed for key 20.     at Program.RunFindItem(Table`2 table, Int32[] positions, OperationResult operation) in D:\a\Incs\Incs\Benchmarks\Datawork\DatabaseProviders\Program.cs:line 246     at Program.<>c__DisplayClass7_0.<RunBenchmark>b__0(OperationResult operation) in D:\a\Incs\Incs\Benchmarks\Datawork\DatabaseProviders\Program.cs:line 145     at Program.RunOperation(BenchmarkResult result, String output, String name, Action`1 execute) in D:
- **KeyValue.DirBased.Table / 10,000 / FindItem_1:** Missing (0/20 actions). System.InvalidOperationException: FindItem verification failed for key 5200.     at Program.RunFindItem(Table`2 table, Int32[] positions, OperationResult operation) in D:\a\Incs\Incs\Benchmarks\Datawork\DatabaseProviders\Program.cs:line 246     at Program.<>c__DisplayClass7_0.<RunBenchmark>b__0(OperationResult operation) in D:\a\Incs\Incs\Benchmarks\Datawork\DatabaseProviders\Program.cs:line 145     at Program.RunOperation(BenchmarkResult result, String output, String name, Action`1 execute) in 
- **KeyValue.DirBased.Table / 10,000 / Update_2:** Missing (0/20 actions). System.InvalidOperationException: FindItem verification failed for key 5200.     at Program.RunFindItem(Table`2 table, Int32[] positions, OperationResult operation) in D:\a\Incs\Incs\Benchmarks\Datawork\DatabaseProviders\Program.cs:line 246     at Program.<>c__DisplayClass7_0.<RunBenchmark>b__0(OperationResult operation) in D:\a\Incs\Incs\Benchmarks\Datawork\DatabaseProviders\Program.cs:line 145     at Program.RunOperation(BenchmarkResult result, String output, String name, Action`1 execute) in 
- **KeyValue.DirBased.Table / 10,000 / Insert_3:** Missing (0/20 actions). System.InvalidOperationException: FindItem verification failed for key 5200.     at Program.RunFindItem(Table`2 table, Int32[] positions, OperationResult operation) in D:\a\Incs\Incs\Benchmarks\Datawork\DatabaseProviders\Program.cs:line 246     at Program.<>c__DisplayClass7_0.<RunBenchmark>b__0(OperationResult operation) in D:\a\Incs\Incs\Benchmarks\Datawork\DatabaseProviders\Program.cs:line 145     at Program.RunOperation(BenchmarkResult result, String output, String name, Action`1 execute) in 
- **KeyValue.DirBased.Table / 10,000 / Delete_4:** Missing (0/20 actions). System.InvalidOperationException: FindItem verification failed for key 5200.     at Program.RunFindItem(Table`2 table, Int32[] positions, OperationResult operation) in D:\a\Incs\Incs\Benchmarks\Datawork\DatabaseProviders\Program.cs:line 246     at Program.<>c__DisplayClass7_0.<RunBenchmark>b__0(OperationResult operation) in D:\a\Incs\Incs\Benchmarks\Datawork\DatabaseProviders\Program.cs:line 145     at Program.RunOperation(BenchmarkResult result, String output, String name, Action`1 execute) in 
- **KeyValue.DirBased.Table / 1,000,000 / FindItem_1:** Missing (0/20 actions). Operation did not produce a result.
- **KeyValue.DirBased.Table / 1,000,000 / Update_2:** Missing (0/20 actions). Operation did not produce a result.
- **KeyValue.DirBased.Table / 1,000,000 / Insert_3:** Missing (0/20 actions). Operation did not produce a result.
- **KeyValue.DirBased.Table / 1,000,000 / Delete_4:** Missing (0/20 actions). Operation did not produce a result.
- **StreamTable / 100 / FindItem_1:** Missing (0/20 actions). Operation did not produce a result.
- **StreamTable / 100 / Update_2:** Missing (0/20 actions). Operation did not produce a result.
- **StreamTable / 100 / Insert_3:** Missing (0/20 actions). Operation did not produce a result.
- **StreamTable / 100 / Delete_4:** Missing (0/20 actions). Operation did not produce a result.
- **StreamTable / 1,000 / FindItem_1:** Missing (0/20 actions). Operation did not produce a result.
- **StreamTable / 1,000 / Update_2:** Missing (0/20 actions). Operation did not produce a result.
- **StreamTable / 1,000 / Insert_3:** Missing (0/20 actions). Operation did not produce a result.
- **StreamTable / 1,000 / Delete_4:** Missing (0/20 actions). Operation did not produce a result.
- **StreamTable / 10,000 / FindItem_1:** Missing (0/20 actions). Operation did not produce a result.
- **StreamTable / 10,000 / Update_2:** Missing (0/20 actions). Operation did not produce a result.
- **StreamTable / 10,000 / Insert_3:** Missing (0/20 actions). Operation did not produce a result.
- **StreamTable / 10,000 / Delete_4:** Missing (0/20 actions). Operation did not produce a result.
- **StreamTable / 1,000,000 / FindItem_1:** Missing (0/20 actions). Operation did not produce a result.
- **StreamTable / 1,000,000 / Update_2:** Missing (0/20 actions). Operation did not produce a result.
- **StreamTable / 1,000,000 / Insert_3:** Missing (0/20 actions). Operation did not produce a result.
- **StreamTable / 1,000,000 / Delete_4:** Missing (0/20 actions). Operation did not produce a result.
- **CDNTable / 100 / FindItem_1:** Missing (0/20 actions). Operation did not produce a result.
- **CDNTable / 100 / Update_2:** Missing (0/20 actions). Operation did not produce a result.
- **CDNTable / 100 / Insert_3:** Missing (0/20 actions). Operation did not produce a result.
- **CDNTable / 100 / Delete_4:** Missing (0/20 actions). Operation did not produce a result.
- **CDNTable / 1,000 / FindItem_1:** Missing (0/20 actions). Operation did not produce a result.
- **CDNTable / 1,000 / Update_2:** Missing (0/20 actions). Operation did not produce a result.
- **CDNTable / 1,000 / Insert_3:** Missing (0/20 actions). Operation did not produce a result.
- **CDNTable / 1,000 / Delete_4:** Missing (0/20 actions). Operation did not produce a result.
- **CDNTable / 10,000 / FindItem_1:** Missing (0/20 actions). Operation did not produce a result.
- **CDNTable / 10,000 / Update_2:** Missing (0/20 actions). Operation did not produce a result.
- **CDNTable / 10,000 / Insert_3:** Missing (0/20 actions). Operation did not produce a result.
- **CDNTable / 10,000 / Delete_4:** Missing (0/20 actions). Operation did not produce a result.
- **CDNTable / 1,000,000 / FindItem_1:** Missing (0/20 actions). Operation did not produce a result.
- **CDNTable / 1,000,000 / Update_2:** Missing (0/20 actions). Operation did not produce a result.
- **CDNTable / 1,000,000 / Insert_3:** Missing (0/20 actions). Operation did not produce a result.
- **CDNTable / 1,000,000 / Delete_4:** Missing (0/20 actions). Operation did not produce a result.

## Scope Notes

- KeyValue.WebStorageBased.Table is not executed here because it requires browser WebAssembly DOM Storage.
- DatabaseInterface is the shared table API, not a standalone storage provider.
- CDNTable uses an in-memory DataRegister in this benchmark; no network/CDN throughput is measured.
- Compare reports only when runner image, runtime, commit, record shape, operation, and Count are comparable.
