# Serializer BenchmarkExamples

This is the executable BenchmarkDotNet project for the serializer comparison sample.

## Run

    dotnet run --project Benchmarks/Serializer/BenchmarkExamples/BenchmarkExample.csproj -c Release

The project targets net5.0 and restores BenchmarkDotNet plus several serializer packages. Use a compatible runtime or retarget and update dependencies before running on a newer target framework.

## Default execution

Program.Main creates Benchmark, executes GlobalS() to prepare sample values, calls Integer() once, then starts BenchmarkRunner.Run<Benchmark>(). The active benchmark methods currently cover integer serialization paths; most tests for arrays, classes, strings, and structs are commented out in Benchmark.cs.

## Before adding a benchmark

Use the same sample values and equivalent round-trip operations for each serializer. Keep setup outside the measured method, avoid serializing a value with one library and deserializing with another, and add correctness checks before recording performance results.
