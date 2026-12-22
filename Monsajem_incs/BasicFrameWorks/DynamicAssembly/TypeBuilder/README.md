# Dynamic TypeBuilder

## Purpose

TypeBuilder wraps Reflection.Emit to create an in-memory dynamic assembly and define a new type. Its partial implementation provides helpers for declaring fields, methods, and properties before creating the final runtime Type.

## Create a type with a field

    using Monsajem_Incs.DynamicAssembly;
    using System;
    using System.Reflection;

    var builder = new TypeBuilder(
        "GeneratedPerson",
        TypeAttributes.Public | TypeAttributes.Class);

    builder.DeclareField<int>(FieldAttributes.Public, "Age");

    Type personType = builder.Create();
    object person = Activator.CreateInstance(personType);

    personType.GetField("Age").SetValue(person, 35);
    Console.WriteLine(personType.GetField("Age").GetValue(person)); // 35

## Define a method

The Method helper accepts method attributes, a name, parameter types, a return type, and an IL generator callback:

    using System.Reflection.Emit;

    builder.Method(
        MethodAttributes.Public,
        "GetAnswer",
        Type.EmptyTypes,
        typeof(int),
        il =>
        {
            il.Emit(OpCodes.Ldc_I4, 42);
            il.Emit(OpCodes.Ret);
        });

The emitted body must match the method signature. For a method returning int, every valid path must leave an int on the evaluation stack before Ret.

## Properties

The Property helpers create a property from existing getter/setter MethodBuilders or create accessors backed by a generated private field. Create the type only after all desired members have been declared.

## Lifecycle and limitations

- The builder creates an AssemblyBuilderAccess.Run assembly; it is intended for code that remains loaded for the process lifetime.
- A generated Type is runtime metadata and is not automatically persisted as C# source or a DLL file.
- The generated type may not be suitable for trimming or ahead-of-time-only environments.
- Validate generated signatures and IL in tests; invalid IL is difficult to debug.
