# Serialization engine internals

This folder contains the implementation behind Monsajem_Incs.Serialization. It handles type metadata, object construction, generated read/write functions, cache information, and traversal of object graphs.

Application code should normally use the high-level extension methods documented in the parent Serialization README:

    using Monsajem_Incs.Serialization;

    byte[] bytes = value.Serialize();
    MyType restored = bytes.Deserialize<MyType>();

## What the files are responsible for

- _Base.cs: shared serializer metadata and core type-handling primitives.
- Interfaces.cs: serializer contracts and custom serialization interfaces.
- Info.cs / Info_T.cs: cached metadata describing how a type is serialized.
- Make.cs / MakeBasics.cs: creation of serialization handlers for types and basic values.
- Read_Write.cs: byte-level read/write routines.
- Visitor.cs: traversal of objects and their fields/references.
- Caching.cs: reuse of type and serializer metadata.
- LoadedFunc.cs: loaded/generated function references.
- Insert.cs: insertion helpers used by serializer construction.
- Debug.cs: diagnostic checks for serializer behavior.
- Extentions.cs: serializer-related extension helpers.

## When to modify this folder

Change these files only when extending the serialization engine itself, adding support for a type pattern, fixing metadata generation, or optimizing the generated read/write path. For normal application serialization, do not call the internal machinery directly.

## Development guidance

- Add round-trip tests for each type shape changed: primitives, structs, classes, arrays, nested objects, and object graphs where relevant.
- Test both serialization and deserialization. A successful Serialize alone does not prove that the bytes can be read correctly.
- Include null/reference and cyclic graph cases when the feature touches reference handling.
- Measure allocations and throughput on representative payloads after correctness tests pass.
- Treat the byte stream as untrusted input at network and file boundaries. Use the public serializer's trust callbacks and validate the reconstructed values.
- Do not assume the internal binary representation is a stable cross-version interchange format without explicit versioning and compatibility tests.
