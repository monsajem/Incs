# DynamicAssembly

## Purpose

DynamicAssembly contains runtime code-generation and reflection helpers. It allows an application to inspect types, create dynamic methods and delegates, construct types at runtime, and discover fields or methods across inheritance hierarchies.

These are advanced .NET APIs. They are useful when ordinary generics, delegates, reflection, or source-generated code cannot meet the runtime requirements.

## Generate a delegate

DynamicMethodBuilder can create a DynamicMethod and convert it to a strongly typed delegate:

    using Monsajem_Incs.DynamicAssembly;
    using System;
    using System.Reflection.Emit;

    Func<int, int> addOne = DynamicMethodBuilder.Delegate<Func<int, int>>(
        "AddOne",
        il =>
        {
            il.Emit(OpCodes.Ldarg_0);
            il.Emit(OpCodes.Ldc_I4_1);
            il.Emit(OpCodes.Add);
            il.Emit(OpCodes.Ret);
        });

    Console.WriteLine(addOne(41)); // 42

The IL generator must emit a valid method body that matches the delegate's parameter and return types. Invalid IL may fail when the method is created or invoked.

## Inspect members

TypeController exposes reflection helpers for fields, methods, and members, including members inherited from base classes:

    using Monsajem_Incs.DynamicAssembly;
    using System;
    using System.Reflection;

    FieldInfo[] fields = TypeController<MyRecord>.GetAllFields();
    MethodInfo[] methods = TypeController<MyRecord>.GetAllMethods();

The default search includes public and non-public, instance and static members and flattened hierarchy. Pass BindingFlags or a filter when you need a narrower result.

## Build a type dynamically

TypeBuilder creates an in-memory dynamic assembly and a type builder:

    using Monsajem_Incs.DynamicAssembly;
    using System;
    using System.Reflection;

    var builder = new TypeBuilder(
        "GeneratedMarker",
        TypeAttributes.Public | TypeAttributes.Class);

    Type generatedType = builder.Create();
    object instance = Activator.CreateInstance(generatedType);

The TypeBuilder partial files add methods for declaring fields, methods, and properties before calling Create. The minimal sample above creates an empty public class.

## Other helpers

- AseemblyReader contains helpers for reading method bodies and IL instructions from assemblies.
- ClassHelpers provides field discovery and an AutoRun attribute/extension for invoking marked methods.
- TypeBuilder groups field, method, and property declarations for emitted types.
- DelegateTypeFactory can create a runtime delegate type based on a MethodInfo signature.

## Important considerations

- Dynamic code generation may be restricted in environments that require ahead-of-time compilation or impose runtime code-generation restrictions.
- Emitted IL must obey the CLR evaluation stack and type rules.
- Reflection over non-public members may depend on runtime implementation details and can change across framework versions.
- Do not use reflection or emitted code to bypass security boundaries. Treat loaded assemblies and reflected metadata as trusted only when the application has established that trust.
- Cache generated delegates/types where appropriate instead of generating them repeatedly in a hot path.
