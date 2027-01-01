# Runtime-compiled Serializer

This serializer is a separate implementation. It does not replace or modify the
legacy `Monsajem_Incs.Serialization.Serialization` engine. Its wire format is
independent from the legacy format.

## Execution model

1. The first request for a closed root type discovers the reachable field/type
   graph and validates the supported shapes.
2. A C# source unit is generated for that complete graph and compiled by Roslyn
   into an in-memory assembly.
3. The generated source starts with a comment naming its root data type and exposes
   `Core_SR` and `Core_DR`. They process the declared type's body without adding
   root null/reference markers or root runtime-type dispatch. Reference-valued
   fields still use their own codecs; reference-root allocation, registration and
   lifecycle callbacks stay outside the core methods.
4. Each generated core treats the requested type as a standalone shape. It reads
   and writes fields declared by that type only; it does not walk base classes.
5. The root serialize and deserialize entry points are strongly typed. Value-type
   roots therefore do not pass through `object` and are not boxed.
6. Value types that contain no managed references use one raw CLR-memory copy.
   Their complete in-memory representation, including padding bytes, is written
   without field traversal or numeric conversion. Structs containing managed
   references retain field-wise serialization.
7. Private fields use cached typed IL accessors. Mutable private struct fields use
   by-reference accessors so the containing struct remains unboxed. Reflection is
   retained for readonly fields, where the runtime requires the special path.
8. The compiled codec is cached per exact `Type`. Later operations reuse the
   compiled delegates; polymorphic runtime types are compiled and cached on demand.

Concrete declared types remain strongly typed from their generated write/read
methods through nested fields and reference retrieval. They do not call
`GetType()`, perform a runtime codec lookup, or return through `object` on the
normal typed path. Runtime type lookup and type-erased adapters are reserved for
fields declared as `object`, interfaces or abstract types, where the concrete
type is genuinely unknown until runtime. Arrays and lists retain indexed loops;
their statically known element types are preserved through those loops.

## API

```csharp
using Monsajem_Incs.Serialization.Runtime;

var writer = new RuntimeWriter(initialCapacity: 4096);
RuntimeSerializer.Serialize(writer, firstValue);
ReadOnlySpan<byte> payload = writer.WrittenSpan;
// Consume payload before resetting or writing to the writer again.
writer.ResetBuffer();
RuntimeSerializer.Serialize(writer, secondValue);

// Fast path for a fixed-layout value type without managed references:
Span<byte> destination = stackalloc byte[RuntimeSerializer.SizeOf<MyStruct>()];
int written = RuntimeSerializer.Serialize(value, destination);
var spanBytes = destination.Slice(0, written).ToArray();

// Convenience API when one standalone byte[] is needed:
var standaloneBytes = RuntimeSerializer.Serialize(value);
var copy = RuntimeSerializer.Deserialize<MyType>(standaloneBytes);

// Lease-based output avoids the final ToArray copy. Keep the lease alive
// until the consumer has finished using the memory.
using (var serialized = RuntimeSerializer.SerializeOwned(value))
{
    await stream.WriteAsync(serialized.Memory);
}

// Read one value from a larger buffer:
var offset = 0;
var first = RuntimeSerializer.Deserialize<int>(buffer, ref offset);

// Fixed size for scalars and reference-free value types; -1 for variable-size
// or managed-reference-containing representations:
var size = RuntimeSerializer.SizeOf<int>();
```

The generated `Serialize` method accepts a `RuntimeWriter` and returns
`void`; it does not create a writer or call `ToArray()`. The same writer flows
through nested values and runtime-polymorphic codecs. Every call through the
public writer overload starts a fresh reference-ID scope while preserving the
writer's existing byte buffer, so independent root values can be appended safely.
`WrittenSpan` and `WrittenMemory` expose the current payload without copying.
Their views remain valid only until the writer is reset, written to, or its buffer
grows. `ResetBuffer()` resets only the byte position; it is the faster choice before
the next `RuntimeSerializer.Serialize(writer, value)`, which starts its own fresh
reference scope. `Reset()` resets both the byte position and reference scope for
low-level writer use. Both retain buffer and reference-table capacity. A capacity
can be supplied to the constructor to avoid growth on the hot path.

The Span overload is a direct-output path for fixed-layout value types that
contain no managed references. It writes directly into caller-owned memory
and returns the number of bytes written. It rejects classes, nullable values and
structs containing managed references; use `RuntimeWriter` for those shapes.
The byte-array-returning `RuntimeSerializer.Serialize` remains the convenience
API when a standalone owned array is required. For reference-aware values,
`SerializeOwned` returns a disposable `RuntimeSerializedBuffer` whose `Memory`
and `Span` directly expose the final writer buffer, avoiding the intermediate
`ToArray()` allocation and copy. The lease must remain alive until the consumer
has finished using the memory; its views become invalid after disposal. Buffer
contents are not cleared on disposal by default to avoid an extra full-buffer
pass; pass `ClearBufferOnDispose: true` to clear the writer's full capacity.
Reference-free
value types still use one direct write into their final owned byte array.
The `SerializeRuntime` and `DeserializeRuntime` extension methods are also
available to avoid colliding with the legacy extensions.

## Included type shapes

- Primitive numeric types, Boolean, Char, Decimal, Guid, DateTime, TimeSpan and DateTimeOffset.
- Enums and Nullable value types.
- Publicly visible classes and structs; only fields declared on the requested type are included.
- Publicly visible one-dimensional zero-based (SZ) arrays.
- `List<T>`.
- `ISerializable<T>` custom payloads. `IPreSerialize`, `IAfterDeserialize` and
  `IWhenCanSerialize` run at root/reference-object boundaries; inline nested value
  types are handled by the core body without lifecycle callbacks.
- Null references, shared references, self-references and cyclic object graphs.
- Runtime polymorphism through `object`, interfaces and abstract classes. Base-class fields are not traversed by a generated core.
- Both public and private declared instance fields. Static fields, constants,
  properties and fields marked with either `System.NonSerializedAttribute` or
  `Monsajem_Incs.Serialization.NonSerializedAttribute` are not serialized.

Delegates, pointers, by-reference and byref-like types, multidimensional or
non-zero-based arrays, open generic types, nested generic types and types that are
not publicly visible are rejected during codec generation rather than silently
producing incomplete data.

Bulk-eligible primitive `List<T>` payloads with at least 32 elements are written and
read as contiguous memory blocks. The reader sets the list count once and fills
its backing storage directly, avoiding a per-element decode and `List.Add` loop.
Smaller lists and element types that require individual codecs retain the typed
element loop.

Only `List<T>` has a built-in collection codec in this version. Dictionary
comparer state and arbitrary collection internals are not serialized as collection
semantics; add explicit codecs when those are required.

## Wire format and security

The wire format is not generally compatible with bytes created by the legacy
serializer because object/reference framing and strings remain Runtime-specific.
Value types that contain no managed references are encoded exactly like Legacy:
one raw copy of the complete CLR memory layout, including padding. This is
platform-, runtime-layout- and endianness-dependent; it is not a portable schema.
Structs containing managed references remain field-encoded so that GC object
references are never copied as raw pointer values. Strings are length-prefixed
UTF-8. Reference tokens distinguish nulls, new known-type references,
back-references and runtime-polymorphic definitions. String references
participate in identity tracking as well.

Raw struct serialization also includes CLR padding bytes. Applications handling
untrusted inputs or sensitive data should consider that padding may contain
uninitialized bytes and that the serialized representation is tied to the exact
CLR layout used to create it.

Deserialization validates buffer boundaries, reference identifiers, collection
lengths and runtime assignability. Runtime type names are resolved only for
polymorphic values. Pass `TrustToType` as an allow-list callback when bytes can
come from outside the current process. The callback is invoked before a runtime
codec is created or an instance of a resolved polymorphic type is reconstructed.
`TrustToMethod` is not supported because delegate and method serialization are
not enabled in this serializer.

Ordinary classes are reconstructed without running their constructors, matching
the field-oriented behavior of the legacy engine. Do not deserialize untrusted
data without a narrow type allow-list and application-level validation.

Roslyn compilation and generated assemblies require runtime code generation.
This implementation is not intended for NativeAOT or environments that prohibit
dynamic code. Generated assemblies are loaded into the default
`AssemblyLoadContext` and remain alive for the lifetime of the process.

## Performance measurement

The generated scalar and nested-value paths are structured to avoid intermediate
boxing and per-field codec dispatch. No throughput improvement is claimed without
benchmarks. Measure cold compilation separately from warm serialization and
deserialization, and use representative object graphs, payload sizes and
reference patterns when comparing against the legacy serializer or other codecs.
