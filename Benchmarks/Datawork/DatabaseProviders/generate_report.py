#!/usr/bin/env python3
"""Build a BLite-style report and CSV summary for the sequential database benchmark."""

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
COUNTS = [100, 1000, 10000, 1000000]
OPS = [("insert", "Insert"), ("read", "Read and verify"), ("update", "Update"), ("delete", "Delete")]
PROVIDERS = [
    ("array-table", "ArrayTable", "In-memory tree-based table", REPO + "/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/ArrayDb/ArrayDatabase.cs"),
    ("directory-table", "DirectoryTable", "Directory-backed StreamCollection", REPO + "/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/FileDatabase/DirectoryTable.cs"),
    ("keyvalue-dirbased", "KeyValue.DirBased.Table", "One file per key", REPO + "/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/KeyValueDB/DirBased.cs"),
    ("stream-table", "StreamTable", "Caller-supplied FileStream", REPO + "/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/StreamDB/StreamTable.cs"),
    ("cdn-table", "CDNTable", "In-memory DataRegister in this benchmark", REPO + "/blob/main/Monsajem_incs/BasicFrameWorks/Datawork/DataBase/CDN/CDN.cs"),
]
CSV_FIELDS = ["provider_id", "provider", "operation", "records", "status", "samples", "tail_samples",
              "mean_ms", "error95_ms", "stddev_ms", "median_ms", "best_tail_ms", "ratio_vs_array",
              "allocated_kb", "gen0", "gen1", "gen2", "preparation_ms", "error"]


def load(folder, provider, count, operation):
    path = folder / "result-{}-{}-{}.json".format(provider, count, operation)
    if not path.exists():
        return None
    try:
        return json.loads(path.read_text(encoding="utf-8-sig"))
    except Exception as exc:
        return {"status": "Invalid JSON", "error": str(exc)}


def numbers(result, key):
    values = []
    for value in (result.get(key) or []):
        try:
            number = float(value)
            if math.isfinite(number):
                values.append(number)
        except (TypeError, ValueError):
            pass
    return values


def metrics(result):
    samples = numbers(result, "samplesMilliseconds")
    tail_size = max(1, int(result.get("windowSize") or 20))
    tail = samples[-tail_size:]
    if not samples:
        return dict(n=0, tail_n=0, mean=None, error95=None, stddev=None, median=None,
                    best=None, allocated=None, gen0=None, gen1=None, gen2=None, prep=None)

    stddev = statistics.stdev(samples) if len(samples) > 1 else None
    error95 = 1.96 * stddev / math.sqrt(len(samples)) if stddev is not None else None
    allocations = numbers(result, "samplesAllocatedBytes")
    prep = float(result.get("preparationMillisecondsTotal") or 0)
    gc = [numbers(result, "samplesGen" + str(i)) for i in range(3)]
    return dict(
        n=len(samples), tail_n=len(tail), mean=statistics.mean(samples),
        error95=error95, stddev=stddev, median=statistics.median(samples), best=min(tail),
        allocated=statistics.mean(allocations) / 1024 if allocations else None,
        gen0=statistics.mean(gc[0]) if gc[0] else None,
        gen1=statistics.mean(gc[1]) if gc[1] else None,
        gen2=statistics.mean(gc[2]) if gc[2] else None,
        prep=prep / len(samples),
    )


def fmt(value, digits=2):
    return "—" if value is None else "{:,.{}f}".format(value, digits)


def ratio(value, baseline):
    if value is None or baseline is None or value <= 0 or baseline <= 0:
        return "—"
    if math.isclose(value, baseline, rel_tol=1e-9):
        return "baseline"
    return "{:.2f}x slower".format(value / baseline) if value > baseline else "{:.2f}x faster".format(baseline / value)


def main():
    if len(sys.argv) != 4:
        print("Usage: generate_report.py <results-dir> <report.md> <report.csv>", file=sys.stderr)
        return 2

    folder, md_path, csv_path = Path(sys.argv[1]), Path(sys.argv[2]), Path(sys.argv[3])
    md_path.parent.mkdir(parents=True, exist_ok=True)
    records = {}
    for pid, pname, _, _ in PROVIDERS:
        for count in COUNTS:
            for op, _ in OPS:
                result = load(folder, pid, count, op)
                records[(pid, count, op)] = {
                    "result": result,
                    "metrics": metrics(result or {}),
                    "status": (result or {}).get("status", "Missing"),
                }

    with csv_path.open("w", newline="", encoding="utf-8-sig") as file:
        writer = csv.DictWriter(file, fieldnames=CSV_FIELDS)
        writer.writeheader()
        for pid, pname, _, _ in PROVIDERS:
            for count in COUNTS:
                for op, op_name in OPS:
                    item = records[(pid, count, op)]
                    m = item["metrics"]
                    baseline = records[("array-table", count, op)]["metrics"]["best"]
                    writer.writerow({
                        "provider_id": pid, "provider": pname, "operation": op, "records": count,
                        "status": item["status"], "samples": m["n"], "tail_samples": m["tail_n"],
                        "mean_ms": m["mean"], "error95_ms": m["error95"], "stddev_ms": m["stddev"],
                        "median_ms": m["median"], "best_tail_ms": m["best"],
                        "ratio_vs_array": ratio(m["best"], baseline), "allocated_kb": m["allocated"],
                        "gen0": m["gen0"], "gen1": m["gen1"], "gen2": m["gen2"],
                        "preparation_ms": m["prep"],
                        "error": str((item["result"] or {}).get("error") or "").replace("\r", " ").replace("\n", " "),
                    })

    generated = datetime.now(timezone.utc).strftime("%Y-%m-%d %H:%M:%S UTC")
    sha = os.getenv("GITHUB_SHA", "local")
    run_id = os.getenv("GITHUB_RUN_ID", "local")
    representative = next((i["result"] for i in records.values()
                           if i["result"] and i["result"].get("operatingSystem")), {})
    passed = sum(i["status"] == "Passed" for i in records.values())
    timed_out = sum(i["status"] == "TimedOut" for i in records.values())
    missing = sum(i["status"] == "Missing" for i in records.values())
    failed = len(records) - passed - timed_out - missing
    expected = len(PROVIDERS) * len(COUNTS) * len(OPS)
    note = os.getenv("DB_BENCH_RUN_DESCRIPTION", "").strip() or "—"
    fence = chr(96) * 3

    lines = [
        "# Incs Database Performance Benchmarks", "",
        "> **Last Updated:** " + generated,
        "> **Platform:** " + representative.get("operatingSystem", "Not run yet"),
        "> **Runtime:** " + representative.get("runtime", ".NET 8 Release"),
        "> **CPU:** " + representative.get("cpuName", "Not captured"),
        "> **RAM:** " + representative.get("ramGb", "Not captured") + " GB",
        "> **Logical processors:** " + str(representative.get("processorCount", "Not captured")),
        "> **Commit:** " + ("[" + sha + "](" + REPO + "/commit/" + sha + ")" if sha != "local" else "not run"),
        "> **Workflow run:** " + ("[" + run_id + "](" + REPO + "/actions/runs/" + run_id + ")" if run_id != "local" else "not dispatched yet"),
        "> **Run note:** " + note, "", "---", "", "## Overview", "",
        "This benchmark compares five concrete Monsajem_Incs database providers using the same record shape, keys, operation order, and input sizes. Insert, read/verify, update, and delete are measured separately. Each provider/count/operation combination is a separate process with its own 120-second wall-clock limit.",
        "", "### Key Takeaways", "",
    ]

    for op, op_name in OPS:
        parts = []
        for count in COUNTS:
            candidates = []
            for pid, pname, _, _ in PROVIDERS:
                item = records[(pid, count, op)]
                if item["status"] == "Passed" and item["metrics"]["best"] is not None:
                    candidates.append((item["metrics"]["best"], pname))
            if candidates:
                best, pname = min(candidates)
                parts.append("{}: **{}** ({:,.2f} ms)".format(count, pname, best))
            else:
                parts.append("{}: no completed result".format(count))
        lines.append("- **{}:** {}".format(op_name, "; ".join(parts)))

    lines.extend([
        "", "- **Test summary:** {} passed, {} timed out, {} failed, {} missing out of {}.".format(
            passed, timed_out, failed, missing, expected),
        "- **Execution:** manual dispatch only; one Windows runner; one benchmark process at a time; all providers and operations sequential.",
        "", "---", "", "## Benchmark Record Schema", "",
        "All providers receive an identical fixed-shape record:",
        "", fence + "text", "BenchmarkRecord", "├── Id       : int       (sequential primary key: 0 .. N-1)",
        "└── Payload  : string    (fixed initial value, replaced by fixed update value)", fence, "",
        "The fixed payload isolates provider lookup/storage/index/update costs from input-generation differences.",
        "", "## Provider Implementations", "",
        "| Provider | Storage model | Source |", "|:--|:--|:--|",
    ])
    for _pid, pname, desc, url in PROVIDERS:
        lines.append("| **{}** | {} | [Source]({}) |".format(pname, desc, url))
    lines.extend(["", "- **Benchmark project:** [DatabaseProviders]({})".format(HARNESS),
                  "- **Executed code:** [Program.cs]({})".format(RUNNER), ""])

    table_header = [
        "| Provider | Status | Samples | Mean (ms) | Error 95% CI | StdDev (ms) | Median (ms) | Best of last ≤20 (ms) | Ratio vs ArrayTable | Allocated / sample | Gen0 / Gen1 / Gen2 |",
        "|:--|:--:|--:|--:|--:|--:|--:|--:|:--|--:|--:|",
    ]

    for op, op_name in OPS:
        if op == "insert":
            description = "Each sample inserts N records into an empty table. Deletion to reset the table is outside the timed section."
        elif op == "read":
            description = "Each sample reads N keys and verifies both key and payload. The same seeded dataset is reused, so this is a warm-cache read test."
        elif op == "update":
            description = "Each sample updates N records. Values are restored outside the timed section before the next sample."
        else:
            description = "Each sample deletes N records in descending key order. The table is repopulated outside the timed section before the next sample."

        lines.extend(["---", "", "## {} Performance".format(op_name), "", description, ""])
        for count in COUNTS:
            lines.extend(["### {} — {:,} records".format(op_name, count), ""] + table_header)
            for provider in PROVIDERS:
                pid, pname, _, url = provider
                item = records[(pid, count, op)]
                m = item["metrics"]
                baseline = records[("array-table", count, op)]["metrics"]["best"]
                lines.append(
                    "| [{}]({}) | {} | {}/100 | {} | ±{} | {} | {} | **{}** | {} | {} KB | {} / {} / {} |".format(
                        pname, url, item["status"], m["n"], fmt(m["mean"]), fmt(m["error95"]),
                        fmt(m["stddev"]), fmt(m["median"]), fmt(m["best"]), ratio(m["best"], baseline),
                        fmt(m["allocated"]), fmt(m["gen0"]), fmt(m["gen1"]), fmt(m["gen2"])
                    )
                )
            lines.append("")

    lines.extend([
        "---", "", "## CRUD Code Executed", "",
        "### Insert", "", fence + "csharp",
        "private static void InsertRecords(Table<BenchmarkRecord, int> table, int count)",
        "{", "    for (var key = 0; key < count; key++)", "    {", "        var currentKey = key;",
        "        table.Insert(value =>", "        {", "            value.Id = currentKey;",
        "            value.Payload = InitialPayload;", "        });", "    }", "}", fence, "",
        "### Read and verify", "", fence + "csharp",
        "private static long ReadAndVerifyRecords(Table<BenchmarkRecord, int> table, int count)",
        "{", "    long checksum = 0;", "    for (var key = 0; key < count; key++)", "    {",
        "        var value = table.GetItem(key).Value;",
        "        if (value.Id != key || value.Payload != InitialPayload)",
        "            throw new InvalidOperationException($\"Read verification failed for key {key}.\");",
        "        checksum += value.Id;", "    }", "    return checksum;", "}", fence, "",
        "### Update", "", fence + "csharp",
        "private static void UpdateRecords(Table<BenchmarkRecord, int> table, int count)",
        "{", "    for (var key = 0; key < count; key++)",
        "        table.Update(key, value => value.Payload = UpdatedPayload);", "}", fence, "",
        "### Delete", "", fence + "csharp",
        "private static void DeleteRecords(Table<BenchmarkRecord, int> table, int count)",
        "{", "    for (var key = count - 1; key >= 0; key--)", "        table.Delete(key);", "}", fence, "",
        "These methods are maintained in the [executed benchmark source]({}).".format(RUNNER),
        "", "---", "", "## Measurement Method", "",
        "- One test means one provider + one record count + one CRUD operation.",
        "- Each independent process has a hard 120-second wall-clock limit, including warm-up, data preparation/reset, JSON persistence, and cleanup. Build time is excluded.",
        "- Each test attempts up to 100 samples. The official best-time metric is the minimum of the last up to 20 completed samples. If fewer than 20 samples complete, all available completed samples are used and the count is shown.",
        "- Mean, median, sample standard deviation, and approximate 95% confidence half-width use all completed samples. The interval is 1.96 × StdDev / square-root(n), a normal approximation rather than BenchmarkDotNet's outlier-adjusted interval.",
        "- Ratio compares best-of-tail time against ArrayTable for the same operation and record count.",
        "- Allocated/sample is managed allocation on the executing thread. Native allocations and allocations on provider-owned background threads are not included.",
        "- Gen0/Gen1/Gen2 are average GC collection-count deltas per measured sample.",
        "- Preparation and reset are excluded from operation timings but count toward the 120-second wall-clock limit; preparation time is also available in the CSV.",
        "- Read uses the same seeded data repeatedly and therefore measures warm-cache behavior, not cold-start I/O.",
        "",
        "The report follows the section/table presentation style of the [BLite benchmark report](https://github.com/EntglDb/BLite/blob/main/BENCHMARKS.md). It uses the data providers and workload available in Monsajem_Incs; the sampler is custom and is not BenchmarkDotNet.",
        "", "---", "", "## Benchmark Environment", "",
        "| Metric | Value |", "|:--|:--|",
        "| OS | {} |".format(representative.get("operatingSystem", "Not run yet")),
        "| CPU | {} |".format(representative.get("cpuName", "Not captured")),
        "| Logical processors | {} |".format(representative.get("processorCount", "Not captured")),
        "| RAM | {} GB |".format(representative.get("ramGb", "Not captured")),
        "| Runtime | {} |".format(representative.get("runtime", ".NET 8")),
        "| Configuration | Release / Optimize=true |",
        "| Execution | One runner, one process at a time |",
        "| Automatic triggers | Disabled; workflow_dispatch only |",
        "", "## Running Benchmarks", "",
        "Open the [database performance workflow](https://github.com/rootflood/Incs/actions/workflows/database-performance.yml), select **Run workflow**, choose a branch, and start it. The optional run description is copied into this report.",
        "", fence + "bash", "gh workflow run database-performance.yml --ref main", fence, "",
        "Raw per-test JSON, this Markdown report, and the CSV summary are uploaded as one workflow artifact. The latest Markdown and CSV reports are committed to the selected branch.",
        "", "## Results Summary", "",
        "- Expected independent tests: **{}**".format(expected),
        "- Passed: **{}**".format(passed),
        "- Timed out: **{}**".format(timed_out),
        "- Failed: **{}**".format(failed),
        "- Missing: **{}**".format(missing),
        "",
    ])

    non_success = []
    for pid, pname, _, _ in PROVIDERS:
        for count in COUNTS:
            for op, op_name in OPS:
                item = records[(pid, count, op)]
                if item["status"] != "Passed":
                    error = str((item["result"] or {}).get("error") or item["status"]).replace("\r", " ").replace("\n", " ")
                    non_success.append("- **{} / {:,} / {}:** {}. {}".format(pname, count, op_name, item["status"], error[:500]))
    if non_success:
        lines.extend(["### Failed, timed-out, or missing tests", ""] + non_success + [""])
    else:
        lines.extend(["All 80 independent tests completed successfully.", ""])

    lines.extend([
        "## Scope Notes", "",
        "- KeyValue.WebStorageBased.Table is not executed here because it requires browser WebAssembly DOM Storage.",
        "- DatabaseInterface is the shared table abstraction, not a standalone storage provider.",
        "- CDNTable uses an in-memory DataRegister in this benchmark; no network/CDN throughput is measured.",
        "- Compare reports only when runner image, runtime, commit, record shape, operation, and record count are comparable.",
        "",
    ])

    md_path.write_text("\n".join(lines), encoding="utf-8")
    print("Generated Markdown report: {}".format(md_path))
    print("Generated CSV summary: {}".format(csv_path))
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
