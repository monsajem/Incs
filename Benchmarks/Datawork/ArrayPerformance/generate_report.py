#!/usr/bin/env python3
"""Generate the Array performance Markdown and CSV reports."""

from __future__ import annotations

import argparse
import csv
import json
import os
from pathlib import Path
from typing import Any


IMPLEMENTATION_ORDER = [
    "dynamic-size",
    "fixed-size",
    "multiplier-size",
    "hyper-array",
    "array-huge",
    "tree-based",
    "b-tree-based",
    "dynamic-adapter",
]

OPERATION_ORDER = [
    "AppendBuild",
    "RandomIndexRead",
    "SequentialEnumeration",
    "InPlaceUpdate",
    "RandomInsert",
    "RandomDeleteInsertedItems",
    "RandomDelete",
    "ToArrayCopy",
    "BrowseProjection",
    "PredicateCount",
    "RangeCopyAndTraversal",
    "QueryablePipeline",
    "PointerViewTraversal",
    "BinarySearch",
    "BinaryInsert",
    "BinaryDelete",
    "BinaryUpdate",
]


def load_results(input_dir: Path) -> list[dict[str, Any]]:
    results: list[dict[str, Any]] = []
    for path in sorted(input_dir.glob("result-*.json")):
        try:
            with path.open("r", encoding="utf-8-sig") as handle:
                item = json.load(handle)
            item["_file"] = path.name
            results.append(item)
        except (OSError, json.JSONDecodeError) as error:
            results.append({
                "implementationId": "unknown",
                "implementation": "Unreadable result",
                "recordCount": 0,
                "status": "Failed",
                "operations": [],
                "error": f"{path.name}: {error}",
                "_file": path.name,
            })
    return results


def operation_sort_key(metric: dict[str, Any]) -> int:
    try:
        return OPERATION_ORDER.index(metric.get("name", ""))
    except ValueError:
        return len(OPERATION_ORDER)


def implementation_sort_key(result: dict[str, Any]) -> int:
    implementation_id = result.get("implementationId")
    return IMPLEMENTATION_ORDER.index(implementation_id) if implementation_id in IMPLEMENTATION_ORDER else len(IMPLEMENTATION_ORDER)


def write_csv(results: list[dict[str, Any]], destination: Path) -> None:
    destination.parent.mkdir(parents=True, exist_ok=True)
    fields = [
        "implementation_id",
        "implementation",
        "record_count",
        "status",
        "workload",
        "elapsed_milliseconds",
        "nanoseconds_per_operation",
        "operation_count_per_sample",
        "samples",
        "checksum",
        "error",
    ]

    with destination.open("w", newline="", encoding="utf-8") as handle:
        writer = csv.DictWriter(handle, fieldnames=fields)
        writer.writeheader()
        for result in sorted(
            results,
            key=lambda value: (
                int(value.get("recordCount", 0)),
                implementation_sort_key(value),
            ),
        ):
            metrics = result.get("operations") or []
            if not metrics:
                writer.writerow({
                    "implementation_id": result.get("implementationId", ""),
                    "implementation": result.get("implementation", ""),
                    "record_count": result.get("recordCount", ""),
                    "status": result.get("status", ""),
                    "error": result.get("error", ""),
                })
            for metric in sorted(metrics, key=operation_sort_key):
                writer.writerow({
                    "implementation_id": result.get("implementationId", ""),
                    "implementation": result.get("implementation", ""),
                    "record_count": result.get("recordCount", ""),
                    "status": result.get("status", ""),
                    "workload": metric.get("name", ""),
                    "elapsed_milliseconds": metric.get("elapsedMilliseconds", ""),
                    "nanoseconds_per_operation": metric.get("nanosecondsPerOperation", ""),
                    "operation_count_per_sample": metric.get("operationCountPerSample", ""),
                    "samples": metric.get("samples", ""),
                    "checksum": metric.get("checksum", ""),
                    "error": result.get("error", ""),
                })


def write_markdown(results: list[dict[str, Any]], destination: Path) -> None:
    destination.parent.mkdir(parents=True, exist_ok=True)
    passed = sum(1 for result in results if result.get("status") == "Passed")
    failed = len(results) - passed

    lines = [
        "# Array performance benchmarks",
        "",
        f"- Benchmark combinations: **{len(results)}**",
        f"- Passed: **{passed}**",
        f"- Failed: **{failed}**",
        f"- Branch: {os.environ.get('GITHUB_REF_NAME', 'local')}",
        f"- Commit: {os.environ.get('GITHUB_SHA', 'local')}",
        f"- Run ID: {os.environ.get('GITHUB_RUN_ID', 'local')}",
        f"- Event: {os.environ.get('GITHUB_EVENT_NAME', 'local')}",
        f"- CPU: {os.environ.get('ARRAY_BENCH_CPU', 'not captured')}",
        f"- RAM: {os.environ.get('ARRAY_BENCH_RAM_GB', 'not captured')} GB",
        f"- Logical processors: {os.environ.get('NUMBER_OF_PROCESSORS', 'not captured')}",
        f"- Run note: {os.environ.get('ARRAY_BENCH_RUN_DESCRIPTION', '') or '—'}",
        "",
        "Each workload reports the median of three measured samples. Operation counts are per sample.",
        "All implementations are built and exercised sequentially on the same runner. Compare results from the same run; runner hardware and load affect absolute timings.",
        "",
        "## Results",
        "",
    ]

    sizes = sorted({int(result.get("recordCount", 0)) for result in results if result.get("recordCount")})
    for size in sizes:
        lines.extend([
            f"### {size:,} items",
            "",
            "| Workload | Implementation | Median (ms) | ns / operation | Operations / sample | Samples |",
            "|---|---|---:|---:|---:|---:|",
        ])

        sized_results = [result for result in results if int(result.get("recordCount", 0)) == size]
        sized_results.sort(key=implementation_sort_key)

        for result in sized_results:
            metrics = sorted(result.get("operations") or [], key=operation_sort_key)
            for metric in metrics:
                lines.append(
                    "| {workload} | {implementation} | {elapsed:.3f} | {nspo:,.2f} | {operations:,} | {samples} |".format(
                        workload=metric.get("name", ""),
                        implementation=result.get("implementation", result.get("implementationId", "")),
                        elapsed=float(metric.get("elapsedMilliseconds", 0)),
                        nspo=float(metric.get("nanosecondsPerOperation", 0)),
                        operations=int(metric.get("operationCountPerSample", 0)),
                        samples=int(metric.get("samples", 0)),
                    )
                )
        lines.append("")

    failures = [result for result in results if result.get("status") != "Passed"]
    if failures:
        lines.extend(["## Failed combinations", ""])
        for result in failures:
            lines.append(
                "- **{implementation} / {count:,} items** — {error}".format(
                    implementation=result.get("implementation", result.get("implementationId", "unknown")),
                    count=int(result.get("recordCount", 0)),
                    error=result.get("error", "No error details."),
                )
            )
        lines.append("")

    lines.extend([
        "## Coverage and exclusions",
        "",
        "All measured collection implementations expose the shared Monsajem IArray<T> contract from Array/_Base:",
        "- DynamicSize.Array<T>",
        "- FixedSize.Array<T>",
        "- MultiplierSize.Array<T> (created through reflection because the implementation type is internal; library visibility is not changed)",
        "- Hyper.Array<T> and ArrayHuge<T>",
        "- TreeBased.Array<T> (AVL tree)",
        "- BTreeBased.Array<T> (B+ tree)",
        "- Base.DynamicArray<T> (measured with a delegate-backed System.Array store)",
        "",
        "Shared _Base workloads include index access, enumeration, in-place updates, positional insertion/deletion, ToArray, Browse, Count, FromTo, IPointerArray views, IQueryable pipelines, BinarySearch, BinaryInsert, BinaryDelete and BinaryUpdate.",
        "",
        "The Array/Stream/Array_.cs source is currently commented out and does not provide a compiled implementation. The Array/Extentions folder provides helper methods over CLR arrays rather than another IArray<T> storage implementation; those helpers are not counted as a separate array implementation.",
        "",
        "Abstract base classes such as Array/_Base and Array/Array/OneArrayBase are exercised through their concrete descendants, not as standalone data structures.",
        "",
        "Raw JSON results are uploaded as a workflow artifact. The latest Markdown and CSV reports are committed to Benchmarks/Results/ArrayPerformance.",
        "",
    ])

    destination.write_text("\n".join(lines), encoding="utf-8")


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("input_dir", type=Path)
    parser.add_argument("markdown_output", type=Path)
    parser.add_argument("csv_output", type=Path)
    args = parser.parse_args()

    results = load_results(args.input_dir)
    write_markdown(results, args.markdown_output)
    write_csv(results, args.csv_output)
    print(f"Loaded {len(results)} result files.")
    print(f"Markdown: {args.markdown_output}")
    print(f"CSV: {args.csv_output}")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
