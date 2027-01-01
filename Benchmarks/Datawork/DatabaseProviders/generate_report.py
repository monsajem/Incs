#!/usr/bin/env python3
"""Generate the sequential database benchmark Markdown and CSV reports."""

import csv
import json
import math
import os
import statistics
import sys
from datetime import datetime, timezone
from pathlib import Path

REPO = "https://github.com/rootflood/Incs"
RUNNER = REPO + "/blob/main/Benchmarks/Datawork/DatabaseProviders/Program.cs"
HARNESS = REPO + "/tree/main/Benchmarks/Datawork/DatabaseProviders"
COUNTS = [100, 1000, 10000, 100000, 1000000]
ACTIONS_PER_OPERATION = 20
OPS = [
    ("find_item", "FindItem_1"),
    ("update", "Update_2"),
    ("insert", "Insert_3"),
    ("delete", "Delete_4"),
]
PROVIDERS = [
    ("array-table", "ArrayTable", "In-memory tree-based table",
     REPO + "/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs"),
    ("directory-table", "DirectoryTable", "Directory-backed StreamCollection",
     REPO + "/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs"),
    ("keyvalue-dirbased", "KeyValue.DirBased.Table", "One file per key",
     REPO + "/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs"),
    ("stream-table", "StreamTable", "Caller-supplied FileStream",
     REPO + "/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs"),
    ("cdn-table", "CDNTable", "In-memory DataRegister in this benchmark",
     REPO + "/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs"),
    ("lite-db", "LiteDB", "Embedded single-file BSON database (LiteDB 5.0.21)",
     "https://github.com/litedb-org/LiteDB"),
]
CSV_FIELDS = [
    "provider_id", "provider", "operation", "status", "run_status", "count", "measured_actions",
    "best_action_time_ms", "worst_action_time_ms", "mean_action_time_ms",
    "median_action_time_ms", "best_actions_per_second", "worst_actions_per_second",
    "job_done_best_ms", "job_done_worst_ms", "preparation_ms",
    "prepared_record_count", "final_record_count", "mean_allocated_bytes",
    "mean_gen0", "mean_gen1", "mean_gen2", "error",
]


def load_run(folder, provider, count):
    path = folder / "result-{}-{}.json".format(provider, count)
    if not path.exists():
        return None
    try:
        return json.loads(path.read_text(encoding="utf-8-sig"))
    except Exception as exc:
        return {"status": "Invalid JSON", "error": str(exc), "operations": []}


def status_of(run):
    return (run or {}).get("status", "Missing")


def numbers(items, key):
    values = []
    for item in (items or []):
        try:
            value = float(item.get(key))
            if math.isfinite(value):
                values.append(value)
        except (AttributeError, TypeError, ValueError):
            pass
    return values


def operation_metrics(run, operation_name, count):
    if not run:
        return {"status": "Missing", "samples": [], "n": 0}
    operation = next(
        (item for item in (run.get("operations") or [])
         if item.get("name") == operation_name),
        None,
    )
    if operation is None:
        run_status = status_of(run)
        return {
            "status": "PreparationTimedOut" if run_status == "PreparationTimedOut" else "Missing",
            "samples": [],
            "n": 0,
            "error": run.get("error") or "Operation did not produce a result.",
        }

    samples = operation.get("samples") or []
    times = numbers(samples, "elapsedMilliseconds")
    if not times:
        return {
            "status": operation.get("status", run.get("status", "Failed")),
            "samples": samples,
            "n": 0,
            "error": operation.get("error") or run.get("error") or "No completed action samples.",
        }

    best = min(times)
    worst = max(times)
    return {
        "status": operation.get("status", "Unknown"),
        "samples": samples,
        "n": len(times),
        "best": best,
        "worst": worst,
        "mean": statistics.mean(times),
        "median": statistics.median(times),
        "best_rate": 1000.0 / best if best > 0 else None,
        "worst_rate": 1000.0 / worst if worst > 0 else None,
        "job_best_ms": count * best,
        "job_worst_ms": count * worst,
        "allocated": statistics.mean(numbers(samples, "allocatedBytes")) if samples else None,
        "gen0": statistics.mean(numbers(samples, "gen0Collections")) if samples else None,
        "gen1": statistics.mean(numbers(samples, "gen1Collections")) if samples else None,
        "gen2": statistics.mean(numbers(samples, "gen2Collections")) if samples else None,
        "error": operation.get("error") or "",
    }


def fmt(value, digits=3):
    return "—" if value is None else "{:,.{}f}".format(value, digits)


def fmt_rate(value):
    return "—" if value is None else "{:,.1f}".format(value)


def main():
    if len(sys.argv) != 4:
        print("Usage: generate_report.py <results-dir> <report.md> <report.csv>", file=sys.stderr)
        return 2

    folder, md_path, csv_path = Path(sys.argv[1]), Path(sys.argv[2]), Path(sys.argv[3])
    md_path.parent.mkdir(parents=True, exist_ok=True)
    records = {}

    for pid, pname, _, _ in PROVIDERS:
        for count in COUNTS:
            run = load_run(folder, pid, count)
            for op, op_name in OPS:
                records[(pid, count, op)] = {
                    "run": run,
                    # JSON stores the display name (e.g. "FindItem_1"), not the
                    # internal report key (e.g. "find_item").
                    "metrics": operation_metrics(run, op_name, count),
                }

    with csv_path.open("w", newline="", encoding="utf-8-sig") as file:
        writer = csv.DictWriter(file, fieldnames=CSV_FIELDS)
        writer.writeheader()
        for pid, pname, _, _ in PROVIDERS:
            for count in COUNTS:
                run = load_run(folder, pid, count)
                for op, op_name in OPS:
                    metric = records[(pid, count, op)]["metrics"]
                    writer.writerow({
                        "provider_id": pid,
                        "provider": pname,
                        "operation": op_name,
                        "status": metric["status"],
                        "run_status": status_of(run),
                        "count": count,
                        "measured_actions": metric["n"],
                        "best_action_time_ms": metric.get("best"),
                        "worst_action_time_ms": metric.get("worst"),
                        "mean_action_time_ms": metric.get("mean"),
                        "median_action_time_ms": metric.get("median"),
                        "best_actions_per_second": metric.get("best_rate"),
                        "worst_actions_per_second": metric.get("worst_rate"),
                        "job_done_best_ms": metric.get("job_best_ms"),
                        "job_done_worst_ms": metric.get("job_worst_ms"),
                        "preparation_ms": (run or {}).get("preparationMilliseconds"),
                        "prepared_record_count": (run or {}).get("preparedRecordCount"),
                        "final_record_count": (run or {}).get("finalRecordCount"),
                        "mean_allocated_bytes": metric.get("allocated"),
                        "mean_gen0": metric.get("gen0"),
                        "mean_gen1": metric.get("gen1"),
                        "mean_gen2": metric.get("gen2"),
                        "error": str(metric.get("error") or (run or {}).get("error") or "")
                            .replace("\r", " ").replace("\n", " "),
                    })

    generated = datetime.now(timezone.utc).strftime("%Y-%m-%d %H:%M:%S UTC")
    sha = os.getenv("GITHUB_SHA", "local")
    run_id = os.getenv("GITHUB_RUN_ID", "local")
    representative = next(
        (records[(pid, count, op)]["run"]
         for pid, _, _, _ in PROVIDERS for count in COUNTS for op, _ in OPS
         if records[(pid, count, op)]["run"]
         and records[(pid, count, op)]["run"].get("operatingSystem")),
        {},
    )
    all_metrics = [records[(pid, count, op)]["metrics"]
                   for pid, _, _, _ in PROVIDERS for count in COUNTS for op, _ in OPS]
    passed = sum(metric["status"] == "Passed" and metric["n"] == ACTIONS_PER_OPERATION
                 for metric in all_metrics)
    failed = sum(metric["status"] == "Failed" for metric in all_metrics)
    missing = sum(metric["status"] in ("Missing", "Invalid JSON") for metric in all_metrics)
    timed_out = sum(metric["status"] == "PreparationTimedOut" for metric in all_metrics)
    incomplete = len(all_metrics) - passed - failed - missing - timed_out
    expected_operations = len(PROVIDERS) * len(COUNTS) * len(OPS)
    expected_runs = len(PROVIDERS) * len(COUNTS)
    all_runs = [load_run(folder, pid, count) for pid, _, _, _ in PROVIDERS for count in COUNTS]
    run_passed = sum(status_of(run) == "Passed" for run in all_runs)
    run_failed = sum(status_of(run) == "Failed" for run in all_runs)
    run_missing = sum(status_of(run) in ("Missing", "Invalid JSON") for run in all_runs)
    run_timed_out = sum(status_of(run) == "PreparationTimedOut" for run in all_runs)
    run_incomplete = len(all_runs) - run_passed - run_failed - run_missing - run_timed_out
    note = os.getenv("DB_BENCH_RUN_DESCRIPTION", "").strip() or "—"
    fence = chr(96) * 3

    lines = [
        "# Incs Database Performance Benchmarks", "",
        "> **Last Updated:** " + generated,
        "> **Platform:** " + (representative or {}).get("operatingSystem", "Not run yet"),
        "> **Runtime:** " + (representative or {}).get("runtime", ".NET 8 Release"),
        "> **CPU:** " + (representative or {}).get("cpuName", "Not captured"),
        "> **RAM:** " + (representative or {}).get("ramGb", "Not captured") + " GB",
        "> **Logical processors:** " + str((representative or {}).get("processorCount", "Not captured")),
        "> **Commit:** " + ("[" + sha + "](" + REPO + "/commit/" + sha + ")" if sha != "local" else "not run"),
        "> **Workflow run:** " + ("[" + run_id + "](" + REPO + "/actions/runs/" + run_id + ")"
                                  if run_id != "local" else "not dispatched yet"),
        "> **Run note:** " + note, "", "---", "", "## Overview", "",
        "This benchmark compares five Monsajem_Incs providers and LiteDB 5.0.21 as an external embedded-database baseline. For each provider and dataset size, "
        "the runner attempts to prepare exactly Count records. If initial seeding reaches the five-minute "
        "limit, that provider/count run is recorded as PreparationTimedOut and skipped. A successfully "
        "prepared table then receives four measured stages in this order: FindItem, Update, Insert, Delete. "
        "Each stage measures 20 individual actions against records distributed across the original dataset.",
        "", "### Key Takeaways", "",
    ]

    for op, op_name in OPS:
        choices = []
        for count in COUNTS:
            best_candidates = []
            worst_candidates = []
            for pid, pname, _, _ in PROVIDERS:
                metric = records[(pid, count, op)]["metrics"]
                if metric["status"] == "Passed" and metric.get("best") is not None:
                    best_candidates.append((metric["best"], pname))
                    worst_candidates.append((metric["worst"], pname))
            if best_candidates:
                best = min(best_candidates)
                worst = max(worst_candidates)
                choices.append(
                    "{:,}: fastest **{}** ({:.6f} ms/action); slowest **{}** ({:.6f} ms/action)".format(
                        count, best[1], best[0], worst[1], worst[0])
                )
            else:
                choices.append("{:,}: no complete result".format(count))
        lines.append("- **{}:** {}".format(op_name, "; ".join(choices)))

    lines.extend([
        "",
        "- **Operation stages:** {} passed, {} failed, {} timed out during preparation, {} incomplete, {} missing out of {}.".format(
            passed, failed, timed_out, incomplete, missing, expected_operations),
        "- **Dataset preparations:** {} provider/count runs; each measured database is filled only once.".format(expected_runs),
        "- **Provider/count run outcomes:** {} passed, {} failed, {} preparation timeouts, {} incomplete, {} missing.".format(
            run_passed, run_failed, run_timed_out, run_incomplete, run_missing),
        "- **Execution:** manual dispatch only; one Windows runner; one process at a time; no parallel provider/count tests. Initial seeding is limited to five minutes per provider/count pair.",
        "", "---", "", "## Benchmark Record Schema", "",
        "The benchmark uses one logical record schema (not a Person entity). Monsajem providers use BenchmarkRecord; LiteDB stores the same fields in a BsonDocument:",
        "", fence + "csharp",
        "private sealed class BenchmarkRecord",
        "{",
        "    public int Id;",
        "    public string Payload;",
        "}",
        fence, "",
        "- Id: sparse, even integer key: 0, 2, 4, ... 2 × (Count - 1).",
        "- Payload: same fixed-length initial string for seeded rows; Update and Insert use different contents of exactly the same length.",
        "- LiteDB stores the integer Id directly in the primary _id field using BsonDocument; explicit _id values preserve key 0.",
        "- Insert adds 20 odd IDs, each positioned between seeded even IDs in one of 20 distributed regions.",
        "- Delete removes 20 different seeded even-key rows, leaving the final row count equal to the original Count.",
        "", "## Provider Implementations", "",
        "| Provider | Storage model | Source |",
        "|:--|:--|:--|",
    ])
    for _, pname, description, url in PROVIDERS:
        lines.append("| **{}** | {} | [Source]({}) |".format(pname, description, url))
    lines.extend([
        "", "- **Benchmark project:** [DatabaseProviders]({})".format(HARNESS),
        "- **Executed code:** [Program.cs]({})".format(RUNNER), "",
    ])

    for op, op_name in OPS:
        description = {
            "find_item": "Twenty key lookups using GetItemOrDefaultItem(key). Each key is selected from a different equal-width region of the seeded table.",
            "update": "Twenty updates to distributed, distinct seeded records. The new payload remains in place for the later stages; it is not restored by refilling the table.",
            "insert": "Twenty new records are inserted individually using odd keys interleaved between the seeded even keys, one in each of 20 equal-width regions.",
            "delete": "Twenty different distributed seeded even-key records are deleted individually by key in descending region order.",
        }[op]

        lines.extend(["---", "", "## {} Performance".format(op_name), "", description, ""])
        for count in COUNTS:
            lines.extend([
                "### {:,} records".format(count), "",
                "| Provider | Status | Count | Measured actions | Action Time (Best / Worst, ms) | actions/s (Best / Worst) | Job Done (Count × Action Time, Best / Worst, ms) |",
                "|:--|:--:|--:|--:|--:|--:|--:|",
            ])
            for pid, pname, _, url in PROVIDERS:
                metric = records[(pid, count, op)]["metrics"]
                lines.append(
                    "| [{}]({}) | {} | {:,} | {}/{} | {} / {} | {} / {} | {} / {} |".format(
                        pname, url, metric["status"], count, metric["n"], ACTIONS_PER_OPERATION,
                        fmt(metric.get("best"), 6), fmt(metric.get("worst"), 6),
                        fmt_rate(metric.get("best_rate")), fmt_rate(metric.get("worst_rate")),
                        fmt(metric.get("job_best_ms"), 3),
                        fmt(metric.get("job_worst_ms"), 3),
                    )
                )
            lines.append("")

    lines.extend([
        "---", "", "## Measurement Method", "",
        "1. **Phase 1 — preparation:** create one fresh table for the provider/Count pair and insert exactly Count records. No timing is collected for this setup. This is the only full-table seeding operation for that measured run.",
        "2. **Phase 2 — measured actions:** run exactly 20 actions for each operation, in the fixed order **FindItem_1 → Update_2 → Insert_3 → Delete_4**. All four stages use the same table and the process is not restarted between them.",
        "3. **Distribution:** the initial Count records use even IDs. The key range is split into 20 equal-width regions; FindItem, Update, Insert, and Delete use offsets at 1/5, 2/5, 3/5, and 4/5 of each region. This gives 20 distinct, spread-out samples per operation, with no overlapping targets for Count >= 100.",
        "4. **Per-action timing:** each of the 20 database API calls gets its own high-resolution Stopwatch interval. Timer/counter setup and correctness verification are outside the measured interval. The operation's allocation and GC deltas are also sampled per action.",
        "5. **Best and worst:** Best Action Time is the minimum and Worst Action Time is the maximum of the 20 individual measurements. No sample is silently discarded. Average and median are also included in the CSV.",
        "6. **actions/s:** calculated as 1000 / Action Time (ms). Best throughput uses Best Action Time; Worst throughput uses Worst Action Time.",
        "7. **Job Done:** calculated as Count × Action Time, then shown in milliseconds. It estimates the time to perform that operation once for every record in the table by extrapolating from the 20 distributed samples. It is not a measured full-table duration.",
        "8. **State balance:** Insert adds 20 interleaved odd-key records and Delete removes 20 different seeded even-key records. Therefore the final row count must equal the initial Count. The program verifies the final row count and checks the updated and inserted rows.",
        "",
        "### Why the table is not refilled between operations",
        "",
        "Each provider/Count pair runs in one process with one measured table. FindItem does not change it; Update changes only the payload; Insert adds 20 odd-key records between existing even-key records; Delete removes 20 different seeded even-key records. The final row count is therefore unchanged, and no operation requires rebuilding the dataset.",
        "",
        "### Important interpretation limits",
        "",
        "- Count in the output table means the number of records prepared in the database. Measured actions is always 20 for each operation.",
        "- The table reports per-record action latency, not the time for a 20-item batch. Job Done extrapolates that latency to Count items.",
        "- The 20 records are distributed spatially by key/position, but this is a fixed deterministic sample rather than a random sample. It reveals position-dependent cost while keeping comparisons reproducible.",
        "- A best/worst pair describes only these 20 measured actions. It is not a statistical confidence interval and no claim is made that it covers all possible records.",
        "- GetItemOrDefaultItem(key) is the repository's key-lookup API used for the FindItem stage.",
        "- The workload measures warm, already-open tables after a separate small warm-up. It does not measure process startup or cold-start storage latency.",
        "- Managed allocation is measured on the calling thread. Native allocations and provider-owned background-thread allocations may not appear in that value.",
        "",
        "Initial dataset seeding is stopped when it reaches five minutes for a provider/count pair. FindItem, Update, Insert, and Delete have no per-test timeout. The GitHub Actions job still has a configured job-level ceiling of 360 minutes for the complete suite.",
        "",
        "This report follows the section/table presentation style of the [BLite benchmark report](https://github.com/EntglDb/BLite/blob/main/BENCHMARKS.md). Measurements are performed by this repository's custom harness, not BenchmarkDotNet.",
        "", "---", "", "## Benchmark Environment", "",
        "| Metric | Value |", "|:--|:--|",
        "| OS | {} |".format((representative or {}).get("operatingSystem", "Not run yet")),
        "| CPU | {} |".format((representative or {}).get("cpuName", "Not captured")),
        "| Logical processors | {} |".format((representative or {}).get("processorCount", "Not captured")),
        "| RAM | {} GB |".format((representative or {}).get("ramGb", "Not captured")),
        "| Runtime | {} |".format((representative or {}).get("runtime", ".NET 8")),
        "| Configuration | Release / Optimize=true |",
        "| Execution | One runner, one process at a time |",
        "| Dataset preparation | Once per provider and Count |",
        "| Initial dataset preparation limit | 5 minutes per provider/count pair |",
        "| Measured operation-stage timeout | None |",
        "| Workflow job timeout | 360 minutes |",
        "| Automatic triggers | Disabled; workflow_dispatch only |",
        "", "## Running Benchmarks", "",
        "Open the [database performance workflow](https://github.com/rootflood/Incs/actions/workflows/database-performance.yml), select **Run workflow**, choose a branch, and start it. The optional run description is copied into this report.",
        "", fence + "bash", "gh workflow run database-performance.yml --ref main", fence, "",
        "Raw per-provider/Count JSON, this Markdown report, and the CSV summary are uploaded as one workflow artifact. The latest Markdown and CSV reports are committed to the selected branch.",
        "", "## Results Summary", "",
        "- Expected provider/Count runs: **{}**".format(expected_runs),
        "- Provider/Count runs passed / failed / preparation timeouts / incomplete / missing: **{} / {} / {} / {} / {}**".format(
            run_passed, run_failed, run_timed_out, run_incomplete, run_missing),
        "- Expected operation stages: **{}**".format(expected_operations),
        "- Passed: **{}**".format(passed),
        "- Failed: **{}**".format(failed),
        "- Preparation timed out: **{}**".format(timed_out),
        "- Incomplete: **{}**".format(incomplete),
        "- Missing: **{}**".format(missing),
        "",
    ])

    failed_runs = []
    for pid, pname, _, _ in PROVIDERS:
        for count in COUNTS:
            run = load_run(folder, pid, count)
            if status_of(run) not in ("Passed", "PreparationTimedOut"):
                error = str((run or {}).get("error") or status_of(run))
                failed_runs.append(
                    "- **{} / {:,}:** {}. {}".format(
                        pname, count, status_of(run), error.replace("\r", " ").replace("\n", " ")[:500])
                )
    if failed_runs:
        lines.extend(["### Provider/count run failures", ""] + failed_runs + [""])

    timed_out_runs = []
    for pid, pname, _, _ in PROVIDERS:
        for count in COUNTS:
            run = load_run(folder, pid, count)
            if status_of(run) == "PreparationTimedOut":
                elapsed = (run or {}).get("preparationMilliseconds")
                prepared = (run or {}).get("preparedRecordCount", 0)
                timed_out_runs.append(
                    "- **{} / {:,}:** preparation reached the five-minute limit after {} records ({} ms).".format(
                        pname, count, "{:,}".format(prepared),
                        fmt(elapsed, 1) if elapsed is not None else "not recorded")
                )
    if timed_out_runs:
        lines.extend(["### Runs skipped by the preparation time limit", ""] + timed_out_runs + [""])

    non_success = []
    for pid, pname, _, _ in PROVIDERS:
        for count in COUNTS:
            run = load_run(folder, pid, count)
            for op, op_name in OPS:
                metric = records[(pid, count, op)]["metrics"]
                if metric["status"] == "PreparationTimedOut":
                    continue
                if metric["status"] != "Passed" or metric["n"] != ACTIONS_PER_OPERATION:
                    error = str(metric.get("error") or (run or {}).get("error") or metric["status"])
                    error = error.replace("\r", " ").replace("\n", " ")
                    non_success.append(
                        "- **{} / {:,} / {}:** {} ({}/{} actions). {}".format(
                            pname, count, op_name, metric["status"], metric["n"], ACTIONS_PER_OPERATION,
                            error[:500],
                        )
                    )
    if non_success:
        lines.extend(["### Incomplete or failed operation stages", ""] + non_success + [""])
    elif passed == expected_operations:
        lines.extend(["All {} operation stages completed successfully.".format(expected_operations), ""])
    elif run_timed_out and passed + timed_out == expected_operations and failed == 0 and incomplete == 0 and missing == 0:
        lines.extend([
            "All operation stages for runs that completed initial preparation passed; {} provider/count runs were skipped by the preparation time limit.".format(run_timed_out),
            ""
        ])

    lines.extend([
        "## Scope Notes", "",
        "- KeyValue.WebStorageBased.Table is not executed here because it requires browser WebAssembly DOM Storage.",
        "- DatabaseInterface is the shared table API, not a standalone storage provider.",
        "- CDNTable uses an in-memory DataRegister in this benchmark; no network/CDN throughput is measured.",
        "- LiteDB is tested as an embedded single-file database using stable LiteDB 5.0.21 and Direct connection mode.",
        "- Compare reports only when runner image, runtime, commit, record shape, operation, and Count are comparable.",
        "",
    ])

    md_path.write_text("\n".join(lines), encoding="utf-8")
    print("Generated Markdown report: {}".format(md_path))
    print("Generated CSV summary: {}".format(csv_path))
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
