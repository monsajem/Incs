# Serializer comparison sample

This area contains an experimental comparison project for serialization libraries. It references Monsajem.Incs serialization alongside MessagePack, BinaryPack, StructPacker, and other packages.

## Run

    dotnet run --project Benchmarks/Serializer/BenchmarkExamples/BenchmarkExample.csproj -c Release

The project targets net5.0 and uses BenchmarkDotNet. It also references external packages that must restore successfully.

## Current benchmark configuration

The Benchmark class prepares several value shapes during GlobalSetup: integer, large integer array, string, class, arrays of classes, and structs with managed/unmanaged fields.

However, in the current source most benchmark methods are commented out. The active Benchmark methods are primarily the integer serialization/deserialization paths. Do not interpret the project as a complete comparison of all listed types or every referenced serializer.

## Producing a defensible comparison

- Enable equivalent serialization and deserialization methods for each library.
- Ensure each implementation receives equivalent input objects and produces equivalent results.
- Keep setup, warm-up, and data construction out of the measured method.
- Use BenchmarkDotNet's generated reports and memory diagnosers where appropriate.
- Record package versions and runtime details.
- Validate round-trip correctness before comparing speed.
