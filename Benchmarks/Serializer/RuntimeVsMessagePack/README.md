# Legacy + RuntimeSerializer vs MessagePack fixed-iteration benchmark

This project compares all three implementations with the same input datasets and
fixed iteration count: the legacy `Monsajem_Incs.Serialization` serializer, the
runtime-compiled `RuntimeSerializer`, and MessagePack for C#.

## Run manually

The GitHub Actions workflow is:

`.github/workflows/serializer-benchmark.yml`

It has **only** the `workflow_dispatch` trigger. It does not run on pushes,
pull requests, tags, or a schedule. After the workflow file is merged into the
repository's default branch, start it from:

1. Open the repository's **Actions** tab.
2. Select **Legacy + RuntimeSerializer vs MessagePack benchmark**.
3. In **Use workflow from**, select the branch containing the serializer changes being tested (for the current generic fast-path work, use `perf/runtime-generated-dispatch`).
4. Choose **Run workflow**.

The report records both the selected branch and exact commit. A run on `main`
does not validate changes that exist only on a feature branch. Always check those
two fields before interpreting the results.

The workflow builds the benchmark executable and then runs the loops. The build
step alone does not execute the benchmark.

Run the same benchmark locally with:

```bash
dotnet run --project Benchmarks/Serializer/RuntimeVsMessagePack/RuntimeVsMessagePack.csproj \
  --configuration Release -- --output-dir benchmark-results
```

## Measurement phases

Every one of the three serializers, dataset, and operation executes exactly **1,000,000 calls**
in each phase:

1. **Warm-up:** the first 1,000,000 serializations and the first 1,000,000
   deserializations. This phase includes first-use initialization of all three
   serializers. The first RuntimeSerializer call also includes type-plan
   generation and Roslyn compilation. MessagePack's annotated formatters are
   generated during the project build; its first-use runtime initialization is
   included in this phase.
2. **Hot:** a separate 1,000,000-call serialization loop followed by a separate
   1,000,000-call deserialization loop, after the warm-up phase has completed.

The report displays both phases. Use the **Hot** rows for the steady-state
comparison. For each row, elapsed time is divided by 1,000,000 and reported as
nanoseconds per operation; operations per second are also reported.

The timer surrounds the loop only. Dataset construction, explicit full garbage
collections, correctness checks, and report generation are outside the measured
interval. Normal GC work caused by allocations inside the loop remains part of
the measured time. Only the last output buffer and decoded value are retained;
round-trip validation happens after the timer stops, avoiding per-iteration
checksum overhead.

## Datasets

- `Int32`: scalar value.
- UTF-8 string: repeated Persian and Latin text.
- `NumericSample`: a struct with integer, long, double, and decimal fields.
- `int[32]`: primitive array.
- `List<int>`: primitive list.
- `ComplexSample`: nested class graph with string, decimal, DateTime, Guid,
  child object, list, and byte array.

All three serializers receive equivalent input values. Each serializer deserializes
its own bytes; the formats are not mixed. Round-trip contents are checked after
both phases. MessagePack uses integer `[Key]` members for compact array-shaped
objects, and the MessagePack package version is pinned in the project file.

## Results

The workflow adds the Markdown table to the run's **Summary** and uploads both
files as an artifact:

- `benchmark-results.md`: environment, warm-up rows, hot rows, and hot-phase
  speed comparison.
- `benchmark-results.csv`: machine-readable measurement rows.

Each measurement reports elapsed milliseconds, nanoseconds per operation,
operations per second, payload size, allocated bytes per operation, and GC
collection counts. The comparison table identifies the faster serializer for
each dataset and operation and shows the ratio between the two times.

## Interpretation

The benchmark is a fixed one-million-iteration experiment, not a statistical
BenchmarkDotNet study. It performs one measured hot pass per serializer and
dataset. CPU frequency scaling, background activity, thermal state, and the
runner hardware can affect results. Repeat manual runs on the same machine
before drawing conclusions from small differences. The warm-up duration is
not a steady-state throughput result and should not be compared as if it were
one.

The legacy and Runtime serializers use the same Monsajem library project reference.
The MessagePack dependency is pinned to version 4.1.2 so future package updates
do not silently change the comparison. Update the version deliberately when
rerunning a comparison against a newer release.
