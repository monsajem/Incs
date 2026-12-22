# Tester and timing tests

The Tester test area contains a console experiment for Timing.run and object-reference traversal. It is intended for manual timing/diagnostic work, not as a formal microbenchmark suite.

## Run

    dotnet run --project Tests/Tester/_Test/_Test.csproj

The project targets net5.0 and references the main library.

## Current workload

Main builds a linked chain of one hundred million Item objects, measures the construction time, then traverses the chain and measures traversal time.

This is a very large allocation workload. It can require substantial memory and may trigger long garbage-collection pauses or process termination on smaller machines. Reduce the iteration count before running it on a development laptop.

## Interpretation

Timing.run is a simple Stopwatch-based helper. Use warm-up, repeated runs, Release mode, and a dedicated benchmark tool before drawing performance conclusions.
