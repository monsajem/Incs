# Serialization test executable

This console project exercises the Monsajem serializer using an object graph with a cycle, a delegate, arrays, an object member, and an enumerable member.

## Run

    dotnet run --project Benchmarks/Datawork/Serialization/_test/_test.csproj -c Release

The project targets net8.0 and references the main library.

## What the program checks

1. Serializes a boxed integer.
2. Serializes a q object graph, including a self-reference.
3. Deserializes the result back to q.
4. Measures one million serialization operations.
5. Measures one million deserialization operations.
6. Prints the elapsed times.

The program is useful for a quick manual regression/performance check. For a formal benchmark, add repeatable fixtures, warm-up, multiple benchmark iterations, allocation diagnostics, and explicit equality/reference-identity assertions.
