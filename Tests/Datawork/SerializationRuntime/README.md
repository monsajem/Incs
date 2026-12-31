# Serialization tests

These tests exercise the Monsajem serializer with basic values and more complex object graphs. The main sample contains object, delegate, enumerable, array, nested-reference, and cyclic-reference fields.

## Run

    dotnet run --project Tests/Datawork/Serialization/_test/_test.csproj -c Release

The test project targets net8.0.

## Current scenario

The program creates a q object graph whose q1 field refers back to the same instance and whose delegate captures a local string. It serializes and deserializes the graph, then measures one million serializations and one million deserializations using Timing.run.

The source also contains an UnsafeCollector byte-write example in one version of the test program.

## Extend the test

Add round-trip assertions before the timing loops:
- Verify primitive and array values.
- Verify that the deserialized self-reference points to the deserialized root object.
- Verify null fields and collection elements.
- Verify only trusted delegate types/methods are accepted.

Never deserialize executable delegate content from untrusted bytes.
