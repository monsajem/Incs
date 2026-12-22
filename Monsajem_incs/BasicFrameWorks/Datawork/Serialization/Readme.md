# Monsajem Serializer

## Purpose

The Serialization module converts .NET values to byte arrays and reconstructs values from those bytes. It is designed for use in persistence, caching, and application protocols where the application needs a compact binary representation of its data.

The main convenience API is provided by extension methods in the Monsajem_Incs.Serialization namespace.

## Basic usage

The following example uses public fields, which are handled by the serializer's object serialization logic:

    using Monsajem_Incs.Serialization;
    using System;

    public class Person
    {
        public string Name;
        public int Age;
    }

    public static class Example
    {
        public static void Run()
        {
            var person = new Person
            {
                Name = "Ada",
                Age = 36
            };

            byte[] data = person.Serialize();
            Person restored = data.Deserialize<Person>();

            Console.WriteLine(restored.Name);
            Console.WriteLine(restored.Age);
        }
    }

Serialize returns a byte array. Deserialize<T> reads the byte array as the requested type.

## Serializing a collection

The same extension methods can be applied to supported arrays and collection types:

    using Monsajem_Incs.Serialization;

    int[] original = { 3, 5, 8, 13 };
    byte[] data = original.Serialize();
    int[] restored = data.Deserialize<int[]>();

    foreach (int value in restored)
        Console.WriteLine(value);

Always test the exact types used by your application, especially when they contain custom classes, delegates, interfaces, or unusual object graphs.

## APIs and options

- value.Serialize(): serialize a value to a byte array.
- bytes.Deserialize<T>(): reconstruct a value of the specified type.
- bytes.Deserialize<T>(ref position): read one value from a larger byte buffer and advance the supplied offset.
- value.SizeOf<T>() / SizeOf<T>(): obtain the serializer's known constant size for a type when it has one.
- TrustToType and TrustToMethod callbacks: supply application trust checks where type or method metadata is resolved during serialization/deserialization.

For example, the offset overload is intended for parsing a sequence of values stored consecutively in one buffer:

    int offset = 0;
    int first = data.Deserialize<int>(ref offset);
    int second = data.Deserialize<int>(ref offset);

Use the offset overload only when the buffer was written in the same corresponding sequence and you know the expected type order.

## Custom serialization

Types that need control over their serialized representation can implement the library's generic ISerializable<TData> contract. The serializer uses that contract to obtain an application-defined data representation and restore the object from it.

Prefer a small, explicit data-transfer type for custom serialization. This keeps the stored format independent from incidental implementation details of a large domain object.

## Performance notes

- The implementation creates and caches serializer metadata for types so repeated operations can reuse generated serialization logic.
- Types with a known constant size can follow a direct value-type path.
- Variable-size objects and graphs require metadata and reference handling, so their serialization work is different from fixed-size structs.
- Measure allocations and throughput with the actual domain types and payload sizes used by the application.

## Security and compatibility

Deserialization is not a safe way to accept arbitrary bytes from an untrusted source without validation. Treat the payload as untrusted input, apply TrustToType / TrustToMethod allow-list checks where appropriate, validate the resulting object, and keep the allowed types and methods narrow.

Do not assume the internal binary representation is a permanent cross-version wire format unless your application explicitly controls and tests that compatibility. If data must survive upgrades or move between different runtime/platform versions, add versioning and compatibility tests around the serialized payload.

## Common use cases

- Persisting application objects or collections.
- Caching frequently accessed data.
- Sending structured values between compatible .NET services.
- Creating compact internal snapshots for data processing.

