# Incs Database Performance Benchmarks

> **Status:** awaiting the first manual run using the sequential benchmark policy.
> **Execution:** one Windows runner, one benchmark process at a time; no automatic triggers.
> **Independent test limit:** 120 seconds per provider + record count + CRUD operation.
> **Sampling:** up to 100 samples; minimum of the last up to 20 completed samples.

---

## Overview

This report compares five database table providers in Monsajem_Incs using the same record shape and CRUD operations. The report layout follows the section organization and comparison-table presentation of [BLite BENCHMARKS.md](https://github.com/EntglDb/BLite/blob/main/BENCHMARKS.md). No performance numbers are displayed until the new workflow has been manually dispatched.

### Key Takeaways

No results from the new sequential measurement policy are available yet.

## Benchmark Record Schema

```text
BenchmarkRecord
├── Id       : int (sequential primary key)
└── Payload  : string (fixed initial/update payload)
```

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

### Insert — 100 records

| Provider | Status | Samples | Mean (ms) | Error 95% CI | StdDev (ms) | Median (ms) | Best of last ≤20 (ms) | Ratio vs ArrayTable | Allocated / sample | Gen0 / Gen1 / Gen2 |
|:--|:--:|--:|--:|--:|--:|--:|--:|:--|--:|--:|
| ArrayTable | Not run | 0/100 | — | — | — | — | — | — | — | — |
| DirectoryTable | Not run | 0/100 | — | — | — | — | — | — | — | — |
| KeyValue.DirBased.Table | Not run | 0/100 | — | — | — | — | — | — | — | — |
| StreamTable | Not run | 0/100 | — | — | — | — | — | — | — | — |
| CDNTable | Not run | 0/100 | — | — | — | — | — | — | — | — |

### Insert — 1,000 records

| Provider | Status | Samples | Mean (ms) | Error 95% CI | StdDev (ms) | Median (ms) | Best of last ≤20 (ms) | Ratio vs ArrayTable | Allocated / sample | Gen0 / Gen1 / Gen2 |
|:--|:--:|--:|--:|--:|--:|--:|--:|:--|--:|--:|
| ArrayTable | Not run | 0/100 | — | — | — | — | — | — | — | — |
| DirectoryTable | Not run | 0/100 | — | — | — | — | — | — | — | — |
| KeyValue.DirBased.Table | Not run | 0/100 | — | — | — | — | — | — | — | — |
| StreamTable | Not run | 0/100 | — | — | — | — | — | — | — | — |
| CDNTable | Not run | 0/100 | — | — | — | — | — | — | — | — |

### Insert — 10,000 records

| Provider | Status | Samples | Mean (ms) | Error 95% CI | StdDev (ms) | Median (ms) | Best of last ≤20 (ms) | Ratio vs ArrayTable | Allocated / sample | Gen0 / Gen1 / Gen2 |
|:--|:--:|--:|--:|--:|--:|--:|--:|:--|--:|--:|
| ArrayTable | Not run | 0/100 | — | — | — | — | — | — | — | — |
| DirectoryTable | Not run | 0/100 | — | — | — | — | — | — | — | — |
| KeyValue.DirBased.Table | Not run | 0/100 | — | — | — | — | — | — | — | — |
| StreamTable | Not run | 0/100 | — | — | — | — | — | — | — | — |
| CDNTable | Not run | 0/100 | — | — | — | — | — | — | — | — |

### Insert — 1,000,000 records

| Provider | Status | Samples | Mean (ms) | Error 95% CI | StdDev (ms) | Median (ms) | Best of last ≤20 (ms) | Ratio vs ArrayTable | Allocated / sample | Gen0 / Gen1 / Gen2 |
|:--|:--:|--:|--:|--:|--:|--:|--:|:--|--:|--:|
| ArrayTable | Not run | 0/100 | — | — | — | — | — | — | — | — |
| DirectoryTable | Not run | 0/100 | — | — | — | — | — | — | — | — |
| KeyValue.DirBased.Table | Not run | 0/100 | — | — | — | — | — | — | — | — |
| StreamTable | Not run | 0/100 | — | — | — | — | — | — | — | — |
| CDNTable | Not run | 0/100 | — | — | — | — | — | — | — | — |

---

## Read and verify Performance

### Read and verify — 100 records

| Provider | Status | Samples | Mean (ms) | Error 95% CI | StdDev (ms) | Median (ms) | Best of last ≤20 (ms) | Ratio vs ArrayTable | Allocated / sample | Gen0 / Gen1 / Gen2 |
|:--|:--:|--:|--:|--:|--:|--:|--:|:--|--:|--:|
| ArrayTable | Not run | 0/100 | — | — | — | — | — | — | — | — |
| DirectoryTable | Not run | 0/100 | — | — | — | — | — | — | — | — |
| KeyValue.DirBased.Table | Not run | 0/100 | — | — | — | — | — | — | — | — |
| StreamTable | Not run | 0/100 | — | — | — | — | — | — | — | — |
| CDNTable | Not run | 0/100 | — | — | — | — | — | — | — | — |

### Read and verify — 1,000 records

| Provider | Status | Samples | Mean (ms) | Error 95% CI | StdDev (ms) | Median (ms) | Best of last ≤20 (ms) | Ratio vs ArrayTable | Allocated / sample | Gen0 / Gen1 / Gen2 |
|:--|:--:|--:|--:|--:|--:|--:|--:|:--|--:|--:|
| ArrayTable | Not run | 0/100 | — | — | — | — | — | — | — | — |
| DirectoryTable | Not run | 0/100 | — | — | — | — | — | — | — | — |
| KeyValue.DirBased.Table | Not run | 0/100 | — | — | — | — | — | — | — | — |
| StreamTable | Not run | 0/100 | — | — | — | — | — | — | — | — |
| CDNTable | Not run | 0/100 | — | — | — | — | — | — | — | — |

### Read and verify — 10,000 records

| Provider | Status | Samples | Mean (ms) | Error 95% CI | StdDev (ms) | Median (ms) | Best of last ≤20 (ms) | Ratio vs ArrayTable | Allocated / sample | Gen0 / Gen1 / Gen2 |
|:--|:--:|--:|--:|--:|--:|--:|--:|:--|--:|--:|
| ArrayTable | Not run | 0/100 | — | — | — | — | — | — | — | — |
| DirectoryTable | Not run | 0/100 | — | — | — | — | — | — | — | — |
| KeyValue.DirBased.Table | Not run | 0/100 | — | — | — | — | — | — | — | — |
| StreamTable | Not run | 0/100 | — | — | — | — | — | — | — | — |
| CDNTable | Not run | 0/100 | — | — | — | — | — | — | — | — |

### Read and verify — 1,000,000 records

| Provider | Status | Samples | Mean (ms) | Error 95% CI | StdDev (ms) | Median (ms) | Best of last ≤20 (ms) | Ratio vs ArrayTable | Allocated / sample | Gen0 / Gen1 / Gen2 |
|:--|:--:|--:|--:|--:|--:|--:|--:|:--|--:|--:|
| ArrayTable | Not run | 0/100 | — | — | — | — | — | — | — | — |
| DirectoryTable | Not run | 0/100 | — | — | — | — | — | — | — | — |
| KeyValue.DirBased.Table | Not run | 0/100 | — | — | — | — | — | — | — | — |
| StreamTable | Not run | 0/100 | — | — | — | — | — | — | — | — |
| CDNTable | Not run | 0/100 | — | — | — | — | — | — | — | — |

---

## Update Performance

### Update — 100 records

| Provider | Status | Samples | Mean (ms) | Error 95% CI | StdDev (ms) | Median (ms) | Best of last ≤20 (ms) | Ratio vs ArrayTable | Allocated / sample | Gen0 / Gen1 / Gen2 |
|:--|:--:|--:|--:|--:|--:|--:|--:|:--|--:|--:|
| ArrayTable | Not run | 0/100 | — | — | — | — | — | — | — | — |
| DirectoryTable | Not run | 0/100 | — | — | — | — | — | — | — | — |
| KeyValue.DirBased.Table | Not run | 0/100 | — | — | — | — | — | — | — | — |
| StreamTable | Not run | 0/100 | — | — | — | — | — | — | — | — |
| CDNTable | Not run | 0/100 | — | — | — | — | — | — | — | — |

### Update — 1,000 records

| Provider | Status | Samples | Mean (ms) | Error 95% CI | StdDev (ms) | Median (ms) | Best of last ≤20 (ms) | Ratio vs ArrayTable | Allocated / sample | Gen0 / Gen1 / Gen2 |
|:--|:--:|--:|--:|--:|--:|--:|--:|:--|--:|--:|
| ArrayTable | Not run | 0/100 | — | — | — | — | — | — | — | — |
| DirectoryTable | Not run | 0/100 | — | — | — | — | — | — | — | — |
| KeyValue.DirBased.Table | Not run | 0/100 | — | — | — | — | — | — | — | — |
| StreamTable | Not run | 0/100 | — | — | — | — | — | — | — | — |
| CDNTable | Not run | 0/100 | — | — | — | — | — | — | — | — |

### Update — 10,000 records

| Provider | Status | Samples | Mean (ms) | Error 95% CI | StdDev (ms) | Median (ms) | Best of last ≤20 (ms) | Ratio vs ArrayTable | Allocated / sample | Gen0 / Gen1 / Gen2 |
|:--|:--:|--:|--:|--:|--:|--:|--:|:--|--:|--:|
| ArrayTable | Not run | 0/100 | — | — | — | — | — | — | — | — |
| DirectoryTable | Not run | 0/100 | — | — | — | — | — | — | — | — |
| KeyValue.DirBased.Table | Not run | 0/100 | — | — | — | — | — | — | — | — |
| StreamTable | Not run | 0/100 | — | — | — | — | — | — | — | — |
| CDNTable | Not run | 0/100 | — | — | — | — | — | — | — | — |

### Update — 1,000,000 records

| Provider | Status | Samples | Mean (ms) | Error 95% CI | StdDev (ms) | Median (ms) | Best of last ≤20 (ms) | Ratio vs ArrayTable | Allocated / sample | Gen0 / Gen1 / Gen2 |
|:--|:--:|--:|--:|--:|--:|--:|--:|:--|--:|--:|
| ArrayTable | Not run | 0/100 | — | — | — | — | — | — | — | — |
| DirectoryTable | Not run | 0/100 | — | — | — | — | — | — | — | — |
| KeyValue.DirBased.Table | Not run | 0/100 | — | — | — | — | — | — | — | — |
| StreamTable | Not run | 0/100 | — | — | — | — | — | — | — | — |
| CDNTable | Not run | 0/100 | — | — | — | — | — | — | — | — |

---

## Delete Performance

### Delete — 100 records

| Provider | Status | Samples | Mean (ms) | Error 95% CI | StdDev (ms) | Median (ms) | Best of last ≤20 (ms) | Ratio vs ArrayTable | Allocated / sample | Gen0 / Gen1 / Gen2 |
|:--|:--:|--:|--:|--:|--:|--:|--:|:--|--:|--:|
| ArrayTable | Not run | 0/100 | — | — | — | — | — | — | — | — |
| DirectoryTable | Not run | 0/100 | — | — | — | — | — | — | — | — |
| KeyValue.DirBased.Table | Not run | 0/100 | — | — | — | — | — | — | — | — |
| StreamTable | Not run | 0/100 | — | — | — | — | — | — | — | — |
| CDNTable | Not run | 0/100 | — | — | — | — | — | — | — | — |

### Delete — 1,000 records

| Provider | Status | Samples | Mean (ms) | Error 95% CI | StdDev (ms) | Median (ms) | Best of last ≤20 (ms) | Ratio vs ArrayTable | Allocated / sample | Gen0 / Gen1 / Gen2 |
|:--|:--:|--:|--:|--:|--:|--:|--:|:--|--:|--:|
| ArrayTable | Not run | 0/100 | — | — | — | — | — | — | — | — |
| DirectoryTable | Not run | 0/100 | — | — | — | — | — | — | — | — |
| KeyValue.DirBased.Table | Not run | 0/100 | — | — | — | — | — | — | — | — |
| StreamTable | Not run | 0/100 | — | — | — | — | — | — | — | — |
| CDNTable | Not run | 0/100 | — | — | — | — | — | — | — | — |

### Delete — 10,000 records

| Provider | Status | Samples | Mean (ms) | Error 95% CI | StdDev (ms) | Median (ms) | Best of last ≤20 (ms) | Ratio vs ArrayTable | Allocated / sample | Gen0 / Gen1 / Gen2 |
|:--|:--:|--:|--:|--:|--:|--:|--:|:--|--:|--:|
| ArrayTable | Not run | 0/100 | — | — | — | — | — | — | — | — |
| DirectoryTable | Not run | 0/100 | — | — | — | — | — | — | — | — |
| KeyValue.DirBased.Table | Not run | 0/100 | — | — | — | — | — | — | — | — |
| StreamTable | Not run | 0/100 | — | — | — | — | — | — | — | — |
| CDNTable | Not run | 0/100 | — | — | — | — | — | — | — | — |

### Delete — 1,000,000 records

| Provider | Status | Samples | Mean (ms) | Error 95% CI | StdDev (ms) | Median (ms) | Best of last ≤20 (ms) | Ratio vs ArrayTable | Allocated / sample | Gen0 / Gen1 / Gen2 |
|:--|:--:|--:|--:|--:|--:|--:|--:|:--|--:|--:|
| ArrayTable | Not run | 0/100 | — | — | — | — | — | — | — | — |
| DirectoryTable | Not run | 0/100 | — | — | — | — | — | — | — | — |
| KeyValue.DirBased.Table | Not run | 0/100 | — | — | — | — | — | — | — | — |
| StreamTable | Not run | 0/100 | — | — | — | — | — | — | — | — |
| CDNTable | Not run | 0/100 | — | — | — | — | — | — | — | — |

---

## CRUD Code Executed

The executable samples are maintained in the benchmark harness. The generated report will include the current executed source snippets after a manual run.

## Measurement Method

- One test equals one provider, one record count, and one operation.
- The process-level timeout is 120 seconds for each test. Build time is excluded; warm-up, data preparation/reset, JSON persistence, and cleanup are included in the process wall-clock limit.
- Up to 100 samples are attempted. Best time is the minimum of the last up to 20 completed samples.
- Mean, approximate 95% confidence half-width, StdDev, Median, managed allocation, and GC collection deltas are also reported.
- Ratio is calculated against ArrayTable for the same operation and record count.
- All tests execute sequentially on one runner. Multiple dispatches are serialized by a global concurrency group.

## Benchmark Environment

| Metric | Value |
|:--|:--|
| OS | Captured during the next manual run |
| CPU / RAM | Captured during the next manual run |
| Runtime | .NET 8 Release |
| Execution | One runner, one process at a time |
| Trigger | workflow_dispatch only |

## Running Benchmarks

Open [Database performance benchmarks](https://github.com/rootflood/Incs/actions/workflows/database-performance.yml), press **Run workflow**, choose the branch, and start the run.

```bash
gh workflow run database-performance.yml --ref main
```

The generated Markdown, CSV summary, and raw per-test JSON files will be uploaded together as a workflow artifact.
