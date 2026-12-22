# DynamicAssembly tests

This test area references the runtime code-generation helpers in BasicFrameWorks/DynamicAssembly.

## Run

    dotnet run --project Tests/DynamicAssembly/_Test/_Test.csproj

The current project targets net5.0 and references the main library.

## Current status

The current Program.Main is empty. The file imports DynamicAssembly, Reflection, and Reflection.Emit namespaces, but no test operation is enabled. Use this folder as a starting point for adding tests rather than assuming it currently validates the module.

## Suggested test cases

- Emit a static method and invoke it through a typed delegate.
- Generate a type with fields, methods, and properties, then read/write its members.
- Verify method signatures and return values.
- Test invalid IL and invalid member definitions fail with expected exceptions.
- Verify generated methods behave correctly under the target runtime.

Run generated-code tests only in a controlled environment; emitted code runs with the application's process permissions.
