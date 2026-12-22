# AssemblyReader

## Purpose

AssemblyReader contains helpers for inspecting method bodies in loaded .NET assemblies. It groups the global/assembly metadata helpers, IL instruction representation, and method-body reader.

Use this module when building diagnostics, analyzers, debugging tools, or runtime inspection utilities that need to examine a method's IL rather than execute it.

## Typical workflow

1. Obtain a MethodInfo from a type.
2. Read its method body and IL bytes through the assembly-reader APIs.
3. Interpret the byte stream as IL instructions.
4. Use the resulting instruction metadata for diagnostics or analysis.

The exact reader APIs are implementation-specific; inspect MethodBodyReader.cs and ILInstruction.cs before binding an application to a particular return shape. This directory is a low-level inspection tool rather than a source-code parser.

## Limitations

- IL is runtime/compiler output, not the original C# source.
- Optimizations, async state machines, iterators, and compiler-generated methods can make the IL differ significantly from source code.
- Private implementation details may vary between .NET versions.
- Reading IL does not prove that the method is safe to invoke.
