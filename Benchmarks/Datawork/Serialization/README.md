# Serialization performance tests

This directory contains the console test/benchmark for the framework serializer. The sample object graph contains a nested self-reference, arrays, an object field, an IEnumerable, and a delegate, then measures repeated serialization and deserialization.

## Run

    dotnet run --project Benchmarks/Datawork/Serialization/_test/_test.csproj -c Release

The project targets net8.0 and references the main library.

## Default workload

Main constructs the sample object with MakeQ(), serializes it once, deserializes it, then measures one million Serialize and Deserialize iterations using Timing.run. The test prints elapsed times and waits for a key press.

The sample includes a self-reference (q1.q1 = q1), so it exercises reference/cycle handling as well as ordinary fields.

## Measurement cautions

- This is a simple Stopwatch-based timing experiment, not a full BenchmarkDotNet suite.
- Run in Release and repeat several times.
- Measure allocations and payload sizes separately if they matter to your scenario.
- Do not infer cross-version wire-format compatibility from a successful in-process round trip.
- Delegate serialization/execution is security-sensitive. Never deserialize and invoke delegates from untrusted input.
