using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Monsajem_Incs.Serialization;
using Monsajem_Incs.Serialization.Runtime;

public class RuntimeNode
{
    public int Id;
    public string Name;
    public RuntimeNode Next;
    public object Payload;
    public List<int> Values;
    public byte[] Raw;
    public RuntimeFixedScalarProbe Fixed;
}

public class RuntimePayload
{
    public string Text;
    public decimal Amount;
}

public struct RuntimePrivateFields
{
    private int _privateValue;
    public readonly int ReadonlyValue;
    public int PublicValue;

    public RuntimePrivateFields(int privateValue, int readonlyValue, int publicValue)
    {
        _privateValue = privateValue;
        ReadonlyValue = readonlyValue;
        PublicValue = publicValue;
    }

    public int PrivateValue => _privateValue;
}

public enum RuntimeProbeEnum : short
{
    Negative = -1234
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct RuntimeFixedScalarProbe
{
    public bool BooleanValue;
    public sbyte SByteValue;
    public byte ByteValue;
    public short Int16Value;
    public ushort UInt16Value;
    public char CharValue;
    public int Int32Value;
    public uint UInt32Value;
    public long Int64Value;
    public ulong UInt64Value;
    public float SingleValue;
    public double DoubleValue;
    public decimal DecimalValue;
    public Guid GuidValue;
    public DateTime DateTimeValue;
    public TimeSpan TimeSpanValue;
    public RuntimeProbeEnum EnumValue;
}

public struct RuntimeManagedReferenceProbe
{
    public string Text;
    public int Number;
}

public struct RuntimeMutableFieldProbe
{
    public int Value;
}

public abstract class RuntimeBase
{
    public int BaseValue;
}

public sealed class RuntimeDerived : RuntimeBase
{
    public Guid Token;
}

internal static class Program
{
    private static void Main()
    {
        TestScalarOffset();
        TestComplexOffsetAndWriterReuse();
        TestBulkArrayFastPath();
        TestBulkListFastPath();
        TestRawStructWriterWireFormat();
        TestReferenceTokenWireFormat();
        TestRootShapes();
        TestStructFieldAccess();
        TestFixedScalarStruct();
        TestCallerOwnedBuffers();
        TestOwnedSerializedBuffer();
        TestManagedReferenceStructFallback();
        TestCyclicGraph();
        TestDynamicType();

        Console.WriteLine("Runtime serializer tests passed.");
    }

    private static void TestScalarOffset()
    {
        var combined = RuntimeSerializer.Serialize(123)
            .Concat(RuntimeSerializer.Serialize(456))
            .ToArray();

        var offset = 0;
        var first = RuntimeSerializer.Deserialize<int>(combined, ref offset);
        var second = RuntimeSerializer.Deserialize<int>(combined, ref offset);

        Assert(first == 123 && second == 456, "Offset-based scalar read failed.");
        Assert(offset == combined.Length, "Offset was not advanced correctly.");
    }

    private static void TestComplexOffsetAndWriterReuse()
    {
        var writer = new RuntimeWriter();
        RuntimeSerializer.Serialize(writer, new RuntimePayload
        {
            Text = "first payload",
            Amount = 1.25m
        });
        RuntimeSerializer.Serialize(writer, new RuntimePayload
        {
            Text = "second payload",
            Amount = 987.625m
        });

        var bytes = writer.ToArray();
        var offset = 0;
        var first = RuntimeSerializer.Deserialize<RuntimePayload>(bytes, ref offset);
        var second = RuntimeSerializer.Deserialize<RuntimePayload>(bytes, ref offset);

        Assert(first.Text == "first payload" && first.Amount == 1.25m,
            "First complex offset payload failed.");
        Assert(second.Text == "second payload" && second.Amount == 987.625m,
            "Second complex offset payload failed.");
        Assert(offset == bytes.Length, "Complex offset was not advanced correctly.");
    }

    private static void TestBulkArrayFastPath()
    {
        var values = Enumerable.Range(0, 256)
            .Select(index => unchecked(index * 7919 - 1234567))
            .ToArray();

        var bytes = RuntimeSerializer.Serialize(values);
        var copy = RuntimeSerializer.Deserialize<int[]>(bytes);
        Assert(copy.SequenceEqual(values), "Bulk unmanaged-array serialization failed.");
    }

    private static void TestBulkListFastPath()
    {
        foreach (var count in new[] { 31, 32, 33, 256 })
        {
            var values = Enumerable.Range(0, count)
                .Select(index => unchecked(index * 7919 - 1234567))
                .ToList();

            var actual = RuntimeSerializer.Serialize(values);
            var expected = new byte[9 + values.Count * sizeof(int)];

            // Root List<T> reference definition: marker (1), id (0), then count.
            expected[0] = 1;
            BinaryPrimitives.WriteInt32LittleEndian(expected.AsSpan(1, 4), 0);
            BinaryPrimitives.WriteInt32LittleEndian(expected.AsSpan(5, 4), values.Count);
            for (var index = 0; index < values.Count; index++)
                BinaryPrimitives.WriteInt32LittleEndian(
                    expected.AsSpan(9 + index * sizeof(int), sizeof(int)),
                    values[index]);

            Assert(actual.AsSpan().SequenceEqual(expected),
                "Bulk List<T> output changed the existing wire format.");

            var copy = RuntimeSerializer.Deserialize<List<int>>(actual);
            Assert(copy.SequenceEqual(values),
                $"Bulk unmanaged-list round-trip failed for {count} items.");
        }
    }

    private static void TestRawStructWriterWireFormat()
    {
        var value = new RuntimeFixedScalarProbe
        {
            BooleanValue = true,
            SByteValue = -17,
            ByteValue = 231,
            Int16Value = -1234,
            UInt16Value = 45678,
            CharValue = '\u03A9',
            Int32Value = -1234567,
            UInt32Value = 3456789012,
            Int64Value = -1234567890123,
            UInt64Value = 12345678901234567890,
            SingleValue = 12.5f,
            DoubleValue = -9876.125,
            DecimalValue = 9876.54321m,
            GuidValue = Guid.Parse("e5f63c42-3a82-4b91-a26f-7aee30c5ab71"),
            DateTimeValue = new DateTime(2026, 12, 31, 12, 30, 0, DateTimeKind.Utc),
            TimeSpanValue = TimeSpan.FromTicks(987654321),
            EnumValue = RuntimeProbeEnum.Negative
        };

        var previousPath = new RuntimeWriter();
        RuntimeStructMemory.Write(previousPath, value);

        var directPath = new RuntimeWriter(initialCapacity: 1);
        RuntimeStructMemory.WriteReferenceFree(directPath, value);

        Assert(directPath.WrittenSpan.SequenceEqual(previousPath.WrittenSpan),
            "Direct reference-free struct writing changed the raw-memory wire format.");
    }

    private static void TestReferenceTokenWireFormat()
    {
        var writer = new RuntimeWriter(initialCapacity: 1);
        var value = new object();

        Assert(writer.BeginReference(value), "A first reference must be marked as a definition.");
        Assert(!writer.BeginReference(value), "A repeated reference must be marked as a reference.");

        var expected = new byte[] { 1, 0, 0, 0, 0, 2, 0, 0, 0, 0 };
        Assert(writer.WrittenSpan.SequenceEqual(expected),
            "Combined reference-token writing changed the known-type wire format.");

        writer.Reset();
        var dynamicWriter = new RuntimeWriter(initialCapacity: 1);
        Assert(dynamicWriter.BeginDynamicReference(new object()),
            "A first dynamic reference must be marked as a definition.");
        Assert(dynamicWriter.WrittenSpan.SequenceEqual(new byte[] { 3, 0, 0, 0, 0 }),
            "Combined reference-token writing changed the dynamic-reference wire format.");
    }

    private static void TestRootShapes()
    {
        const string text = "root string";
        var textCopy = RuntimeSerializer.Deserialize<string>(RuntimeSerializer.Serialize(text));
        Assert(textCopy == text, "String root round-trip failed.");

        var list = new List<int> { 3, 5, 8, 13 };
        var listCopy = RuntimeSerializer.Deserialize<List<int>>(RuntimeSerializer.Serialize(list));
        Assert(listCopy.SequenceEqual(list), "List root round-trip failed.");

        var array = new[] { 2, 4, 6, 8 };
        var arrayCopy = RuntimeSerializer.Deserialize<int[]>(RuntimeSerializer.Serialize(array));
        Assert(arrayCopy.SequenceEqual(array), "Array root round-trip failed.");

        int? nullable = 1234;
        var nullableCopy = RuntimeSerializer.Deserialize<int?>(RuntimeSerializer.Serialize<int?>(nullable));
        Assert(nullableCopy == nullable, "Nullable value root round-trip failed.");
        var nullCopy = RuntimeSerializer.Deserialize<int?>(RuntimeSerializer.Serialize<int?>(null));
        Assert(nullCopy == null, "Null nullable root round-trip failed.");

        Assert(RuntimeSerializer.SizeOf<int?>() == -1,
            "Nullable values must retain the dedicated nullable codec.");


        object exactObject = new object();
        var exactObjectCopy = RuntimeSerializer.Deserialize<object>(RuntimeSerializer.Serialize(exactObject));
        Assert(exactObjectCopy != null && exactObjectCopy.GetType() == typeof(object), "System.Object root round-trip failed.");

        object polymorphicObject = new RuntimePayload { Text = "dynamic root", Amount = 42.75m };
        var polymorphicCopy = RuntimeSerializer.Deserialize<object>(RuntimeSerializer.Serialize(polymorphicObject));
        Assert(polymorphicCopy is RuntimePayload, "Polymorphic object root type was not restored.");
        var payloadCopy = (RuntimePayload)polymorphicCopy;
        Assert(payloadCopy.Text == "dynamic root" && payloadCopy.Amount == 42.75m, "Polymorphic object root data was not restored.");

        object boxedRawStruct = new RuntimeFixedScalarProbe { Int32Value = 991, DecimalValue = 6.25m };
        var boxedRawCopy = RuntimeSerializer.Deserialize<object>(RuntimeSerializer.Serialize(boxedRawStruct));
        Assert(boxedRawCopy is RuntimeFixedScalarProbe rawStructCopy &&
               rawStructCopy.Int32Value == 991 && rawStructCopy.DecimalValue == 6.25m,
            "Dynamic value-type raw serialization failed.");
    }

    private static void TestFixedScalarStruct()
    {
        var original = new RuntimeFixedScalarProbe
        {
            BooleanValue = true,
            SByteValue = -101,
            ByteValue = 239,
            Int16Value = -12345,
            UInt16Value = 54321,
            CharValue = '\u03A9',
            Int32Value = -123456789,
            UInt32Value = 3456789012,
            Int64Value = -1234567890123456789L,
            UInt64Value = 0xFEDCBA9876543210UL,
            SingleValue = -123.625f,
            DoubleValue = 987654.125,
            DecimalValue = -9876543210.123456789m,
            GuidValue = Guid.Parse("e5f63c42-3a82-4b91-a26f-7aee30c5ab71"),
            DateTimeValue = new DateTime(2026, 12, 31, 12, 30, 0, DateTimeKind.Utc),
            TimeSpanValue = TimeSpan.FromTicks(9876543210123L),
            EnumValue = RuntimeProbeEnum.Negative
        };

        var bytes = RuntimeSerializer.Serialize(original);
        Assert(bytes.Length == Unsafe.SizeOf<RuntimeFixedScalarProbe>(),
            "Struct payload length does not match Unsafe.SizeOf<T>().");
        Assert(bytes.SequenceEqual(original.Serialize()),
            "Struct payload is not byte-for-byte compatible with Legacy raw serialization.");
        Assert(RuntimeSerializer.SizeOf<RuntimeFixedScalarProbe>() == bytes.Length,
            "RuntimeSerializer.SizeOf<T>() did not return the raw CLR size.");

        var writer = new RuntimeWriter();
        RuntimeSerializer.Serialize(writer, original);
        Assert(writer.ToArray().SequenceEqual(original.Serialize()),
            "RuntimeWriter struct serialization differs from Legacy raw serialization.");

        var copy = RuntimeSerializer.Deserialize<RuntimeFixedScalarProbe>(bytes);
        Assert(copy.BooleanValue == original.BooleanValue, "Boolean fixed field failed.");
        Assert(copy.SByteValue == original.SByteValue, "SByte fixed field failed.");
        Assert(copy.ByteValue == original.ByteValue, "Byte fixed field failed.");
        Assert(copy.Int16Value == original.Int16Value, "Int16 fixed field failed.");
        Assert(copy.UInt16Value == original.UInt16Value, "UInt16 fixed field failed.");
        Assert(copy.CharValue == original.CharValue, "Char fixed field failed.");
        Assert(copy.Int32Value == original.Int32Value, "Int32 fixed field failed.");
        Assert(copy.UInt32Value == original.UInt32Value, "UInt32 fixed field failed.");
        Assert(copy.Int64Value == original.Int64Value, "Int64 fixed field failed.");
        Assert(copy.UInt64Value == original.UInt64Value, "UInt64 fixed field failed.");
        Assert(copy.SingleValue.Equals(original.SingleValue), "Single fixed field failed.");
        Assert(copy.DoubleValue.Equals(original.DoubleValue), "Double fixed field failed.");
        Assert(copy.DecimalValue == original.DecimalValue, "Decimal fixed field failed.");
        Assert(copy.GuidValue == original.GuidValue, "Guid fixed field failed.");
        Assert(copy.DateTimeValue == original.DateTimeValue, "DateTime fixed field failed.");
        Assert(copy.TimeSpanValue == original.TimeSpanValue, "TimeSpan fixed field failed.");
        Assert(copy.EnumValue == original.EnumValue, "Enum fixed field failed.");

        var dateTimeOffset = new DateTimeOffset(2026, 12, 31, 18, 45, 12, TimeSpan.FromMinutes(330));
        var dateTimeOffsetBytes = RuntimeSerializer.Serialize(dateTimeOffset);
        var dateTimeOffsetCopy = RuntimeSerializer.Deserialize<DateTimeOffset>(dateTimeOffsetBytes);
        Assert(dateTimeOffsetCopy.Equals(dateTimeOffset) &&
               dateTimeOffsetCopy.Offset == dateTimeOffset.Offset,
            "Raw DateTimeOffset serialization failed.");

        var joined = bytes.Concat(bytes).ToArray();
        var offset = 0;
        var first = RuntimeSerializer.Deserialize<RuntimeFixedScalarProbe>(joined, ref offset);
        var second = RuntimeSerializer.Deserialize<RuntimeFixedScalarProbe>(joined, ref offset);
        Assert(first.Int32Value == original.Int32Value && second.DecimalValue == original.DecimalValue,
            "Offset-based raw struct deserialization failed.");
        Assert(offset == joined.Length, "Raw struct offset was not advanced correctly.");
    }

    private static void TestCallerOwnedBuffers()
    {
        var original = new RuntimeFixedScalarProbe
        {
            BooleanValue = true,
            Int32Value = 123456789,
            Int64Value = -987654321012345678L,
            DecimalValue = 12345.6789m,
            GuidValue = Guid.Parse("e5f63c42-3a82-4b91-a26f-7aee30c5ab71"),
            EnumValue = RuntimeProbeEnum.Negative
        };

        var expected = RuntimeSerializer.Serialize(original);
        Span<byte> destination = stackalloc byte[RuntimeSerializer.SizeOf<RuntimeFixedScalarProbe>()];

        var written = RuntimeSerializer.Serialize(original, destination);
        Assert(written == expected.Length, "Span serialization returned an incorrect byte count.");
        Assert(destination.Slice(0, written).SequenceEqual(expected),
            "Span serialization differs from the byte-array API.");

        var spanCopy = RuntimeSerializer.Deserialize<RuntimeFixedScalarProbe>(
            destination.Slice(0, written).ToArray());
        Assert(spanCopy.Int32Value == original.Int32Value &&
               spanCopy.DecimalValue == original.DecimalValue &&
               spanCopy.GuidValue == original.GuidValue,
            "Span-serialized data did not round-trip.");

        var shortDestinationRejected = false;
        try
        {
            RuntimeSerializer.Serialize(original, destination.Slice(0, written - 1));
        }
        catch (ArgumentException)
        {
            shortDestinationRejected = true;
        }
        Assert(shortDestinationRejected, "Span serialization accepted an undersized destination.");

        var managedReferenceRejected = false;
        try
        {
            RuntimeSerializer.Serialize(
                new RuntimeManagedReferenceProbe { Text = "not raw", Number = 17 },
                new byte[64]);
        }
        catch (NotSupportedException)
        {
            managedReferenceRejected = true;
        }
        Assert(managedReferenceRejected,
            "Span serialization must reject structs containing managed references.");

        var writer = new RuntimeWriter(initialCapacity: expected.Length);
        Assert(writer.Capacity == expected.Length, "RuntimeWriter did not honor its initial capacity.");

        RuntimeSerializer.Serialize(writer, original);
        Assert(writer.WrittenCount == expected.Length, "RuntimeWriter reported an incorrect written count.");
        Assert(writer.WrittenSpan.SequenceEqual(expected), "RuntimeWriter written span differs from byte-array output.");
        Assert(writer.WrittenMemory.Span.SequenceEqual(expected), "RuntimeWriter written memory differs from byte-array output.");

        var retainedCapacity = writer.Capacity;
        writer.Reset();
        Assert(writer.WrittenCount == 0, "RuntimeWriter.Reset did not clear the written length.");
        Assert(writer.Capacity == retainedCapacity, "RuntimeWriter.Reset discarded its buffer.");

        RuntimeSerializer.Serialize(writer, original);
        Assert(writer.WrittenSpan.SequenceEqual(expected),
            "RuntimeWriter did not correctly reuse its buffer after Reset.");
    }

    private static void TestOwnedSerializedBuffer()
    {
        var original = new RuntimeNode
        {
            Id = 812,
            Name = "owned output",
            Values = Enumerable.Range(0, 128).Select(index => index * 17 - 9).ToList(),
            Raw = new byte[] { 9, 8, 7, 6 },
            Payload = new RuntimePayload { Text = "direct memory", Amount = 12.75m }
        };

        var expected = RuntimeSerializer.Serialize(original);
        RuntimeSerializedBuffer owned = RuntimeSerializer.SerializeOwned(original);

        Assert(owned.Length == expected.Length,
            "Owned serialized buffer reported an incorrect length.");
        Assert(owned.Span.SequenceEqual(expected),
            "Owned serialized buffer differs from the byte-array output.");
        Assert(owned.Memory.Span.SequenceEqual(expected),
            "Owned serialized memory differs from the byte-array output.");

        owned.Dispose();
        var disposedReadRejected = false;
        try
        {
            _ = owned.Memory;
        }
        catch (ObjectDisposedException)
        {
            disposedReadRejected = true;
        }
        Assert(disposedReadRejected,
            "Owned serialized memory remained accessible through its lease after disposal.");

        // Disposing one lease must make its pooled writer available for the next request.
        using (var next = RuntimeSerializer.SerializeOwned(original))
        {
            Assert(next.Span.SequenceEqual(expected),
                "The writer pool was not reset correctly after an owned-buffer lease.");
        }

        var fixedValue = new RuntimeFixedScalarProbe
        {
            Int32Value = 987654,
            DecimalValue = 456.125m,
            GuidValue = Guid.Parse("e5f63c42-3a82-4b91-a26f-7aee30c5ab71")
        };
        var fixedExpected = RuntimeSerializer.Serialize(fixedValue);
        using (var fixedOwned = RuntimeSerializer.SerializeOwned(fixedValue))
        {
            Assert(fixedOwned.Span.SequenceEqual(fixedExpected),
                "Owned serialization changed the reference-free struct wire format.");
        }

        var rejected = false;
        try
        {
            RuntimeSerializer.SerializeOwned(original, _ => throw new InvalidOperationException("trust callback"));
        }
        catch (InvalidOperationException)
        {
            rejected = true;
        }
        Assert(rejected, "Owned serialization did not propagate a type-trust callback failure.");

        using (var afterFailure = RuntimeSerializer.SerializeOwned(original))
        {
            Assert(afterFailure.Span.SequenceEqual(expected),
                "A failed owned serialization corrupted the writer pool.");
        }

        ReadOnlyMemory<byte> clearedMemory;
        using (var clearOnDispose = RuntimeSerializer.SerializeOwned(
            original,
            ClearBufferOnDispose: true))
        {
            clearedMemory = clearOnDispose.Memory;
        }

        foreach (var value in clearedMemory.Span)
            Assert(value == 0, "ClearBufferOnDispose did not clear the serialized payload.");
    }

    private static void TestManagedReferenceStructFallback()
    {
        var original = new RuntimeManagedReferenceProbe
        {
            Text = "managed reference fallback",
            Number = 781
        };

        var bytes = RuntimeSerializer.Serialize(original);
        Assert(bytes.Length != Unsafe.SizeOf<RuntimeManagedReferenceProbe>(),
            "A struct containing a managed reference must not use raw-memory serialization.");
        Assert(RuntimeSerializer.SizeOf<RuntimeManagedReferenceProbe>() == -1,
            "RuntimeSerializer.SizeOf<T>() must report managed-reference structs as variable.");

        var copy = RuntimeSerializer.Deserialize<RuntimeManagedReferenceProbe>(bytes);
        Assert(copy.Text == original.Text && copy.Number == original.Number,
            "Field-wise serialization for a managed-reference struct failed.");
    }

    private static void TestStructFieldAccess()
    {
        var original = new RuntimePrivateFields(17, 29, 41);
        var copy = RuntimeSerializer.Deserialize<RuntimePrivateFields>(RuntimeSerializer.Serialize(original));
        Assert(copy.PrivateValue == 17, "Private mutable struct field was not restored.");
        Assert(copy.ReadonlyValue == 29, "Readonly struct field was not restored.");
        Assert(copy.PublicValue == 41, "Public struct field was not restored.");

        object boxed = new RuntimeMutableFieldProbe();
        var setter = RuntimeFieldAccess.CreateSetter<int>(
            typeof(RuntimeMutableFieldProbe),
            nameof(RuntimeMutableFieldProbe.Value),
            typeof(RuntimeMutableFieldProbe).AssemblyQualifiedName);
        setter(boxed, 73);
        Assert(((RuntimeMutableFieldProbe)boxed).Value == 73, "Object-based IL setter failed for a mutable value-type field.");
    }

    private static void TestCyclicGraph()
    {
        var first = new RuntimeNode
        {
            Id = 1,
            Name = "گره اول",
            Values = Enumerable.Range(0, 256)
                .Select(index => unchecked(index * 7919 - 1234567))
                .ToList(),
            Raw = new byte[] { 10, 20, 30 },
            Payload = new RuntimePayload { Text = "داده", Amount = 12.5m },
            Fixed = new RuntimeFixedScalarProbe { Int32Value = 314159, DecimalValue = 2.718281828m }
        };

        var second = new RuntimeNode
        {
            Id = 2,
            Name = "گره دوم",
            Values = new List<int> { 11, 13 }
        };

        first.Next = second;
        second.Next = first;

        var bytes = RuntimeSerializer.Serialize(first);
        var copy = RuntimeSerializer.Deserialize<RuntimeNode>(bytes);

        Assert(copy.Id == 1, "Root scalar field was not restored.");
        Assert(copy.Name == "گره اول", "UTF-8 string was not restored.");
        Assert(copy.Next.Id == 2, "Nested object was not restored.");
        Assert(ReferenceEquals(copy, copy.Next.Next), "Cycle/reference identity was not preserved.");
        Assert(copy.Values.SequenceEqual(first.Values), "Nested bulk-list values were not restored.");
        Assert(copy.Raw.SequenceEqual(new byte[] { 10, 20, 30 }), "Byte array was not restored.");
        Assert(copy.Fixed.Int32Value == 314159 && copy.Fixed.DecimalValue == 2.718281828m,
            "Nested raw struct field was not restored.");

        var payload = (RuntimePayload)copy.Payload;
        Assert(payload.Text == "داده" && payload.Amount == 12.5m, "Runtime object field was not restored.");
    }

    private static void TestDynamicType()
    {
        RuntimeBase original = new RuntimeDerived
        {
            BaseValue = 91,
            Token = Guid.NewGuid()
        };

        var bytes = RuntimeSerializer.Serialize(original);
        var copy = RuntimeSerializer.Deserialize<RuntimeBase>(bytes);

        Assert(copy is RuntimeDerived, "Runtime-derived type was not reconstructed.");
        Assert(copy.BaseValue == 0, "The declared concrete-type shape must not serialize inherited base fields.");
        Assert(((RuntimeDerived)copy).Token == ((RuntimeDerived)original).Token, "Derived field was not restored.");
    }

    private static void Assert(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
