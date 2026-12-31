using System;
using System.Collections.Generic;
using System.Linq;
using Monsajem_Incs.Serialization.Runtime;

public class RuntimeNode
{
    public int Id;
    public string Name;
    public RuntimeNode Next;
    public object Payload;
    public List<int> Values;
    public byte[] Raw;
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
        TestRootShapes();
        TestStructFieldAccess();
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

        object exactObject = new object();
        var exactObjectCopy = RuntimeSerializer.Deserialize<object>(RuntimeSerializer.Serialize(exactObject));
        Assert(exactObjectCopy != null && exactObjectCopy.GetType() == typeof(object), "System.Object root round-trip failed.");

        object polymorphicObject = new RuntimePayload { Text = "dynamic root", Amount = 42.75m };
        var polymorphicCopy = RuntimeSerializer.Deserialize<object>(RuntimeSerializer.Serialize(polymorphicObject));
        Assert(polymorphicCopy is RuntimePayload, "Polymorphic object root type was not restored.");
        var payloadCopy = (RuntimePayload)polymorphicCopy;
        Assert(payloadCopy.Text == "dynamic root" && payloadCopy.Amount == 42.75m, "Polymorphic object root data was not restored.");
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
            Values = new List<int> { 2, 3, 5, 7 },
            Raw = new byte[] { 10, 20, 30 },
            Payload = new RuntimePayload { Text = "داده", Amount = 12.5m }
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
        Assert(copy.Values.SequenceEqual(new[] { 2, 3, 5, 7 }), "List values were not restored.");
        Assert(copy.Raw.SequenceEqual(new byte[] { 10, 20, 30 }), "Byte array was not restored.");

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
