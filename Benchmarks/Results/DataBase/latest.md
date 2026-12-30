# Incs Database Performance Benchmarks

> **Status:** Not run with the revised methodology yet.
> **Methodology version:** One dataset preparation per provider/Count; 20 individually timed, distributed actions for each operation.
> **Per-test timeout:** None.
> **Workflow job timeout:** 360 minutes.

---

## Overview

The report will compare five Monsajem_Incs database providers at dataset sizes 100, 1,000, 10,000, and 1,000,000 records.

For each provider and Count, the benchmark will fill one table once, then run these operations sequentially on that same table:

1. FindItem_1
2. Update_2
3. Insert_3
4. Delete_4

Each operation contains 20 individually timed actions. The original records use even keys, allowing the Insert stage to add odd-key records between existing rows in 20 different regions. Delete removes 20 different seeded records, so the final row count remains equal to the initial Count. No operation causes the table to be refilled.

## Output columns

| Column | Meaning |
|---|---|
| Count | Number of records initially prepared in the database |
| Measured actions | 20 individual database API calls per operation |
| Action Time (Best / Worst) | Minimum and maximum time among the 20 individual calls |
| actions/s (Best / Worst) | Throughput derived from the corresponding Action Time |
| Job Done (Best / Worst) | Estimated Count × Action Time, displayed in milliseconds |

Job Done is an extrapolation from 20 distributed samples, not a measured full-table operation.

## Tested record type

The workload uses this class:

    private sealed class BenchmarkRecord
    {
        public int Id;
        public string Payload;
    }

Initial, updated, and inserted Payload strings have equal length. Initial keys are even; inserted keys are odd and interleaved between them.

## Current run

No results from the previous 120-second / full-batch methodology are carried into this report. Dispatch the revised workflow manually to generate comparable results.
