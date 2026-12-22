# ResourcesMaker_WASM

## Purpose

ResourcesMaker_WASM contains the legacy resource generator used to convert a directory tree of HTML/CSS/JavaScript resources into strongly typed C# wrappers. The solution contains the ResourcesMaker library and a console test project.

The generator is used by the WASM resource template Monsajem.tt to produce Monsajem.cs in the Monsajem_Incs.Resources namespace.

## Projects

- Monsajem_ResourcesMaker: .NET Framework 4.8 class library containing ResourcesMaker.MakeCs.
- Test: .NET Framework 4.8 console project that calls MakeCs on the Resorces directory.

## Run the test generator

On Windows with the .NET Framework 4.8 developer pack and Visual Studio build tools installed:

    msbuild ResourcesMaker_WASM/Monsajem_ResourcesMaker.sln /p:Configuration=Debug

Then run the test project:

    ResourcesMaker_WASM/Test/bin/Debug/Test.exe

The Test program passes a relative path to Monsajem_ResourcesMaker/Resorces and calls MakeCs. The current test program does not save the returned generated C# string to a file; it is primarily a smoke test of the generator.

## Important build limitation

The library csproj contains a hard-coded HintPath to a developer-specific Monsajem_LanguageCompiler.dll under a C:\Users\... directory. That reference will not resolve on another machine unless the project is updated to use a repository-relative/project reference or the DLL is placed at the expected path.

The project also writes output into MakeResource and uses legacy .NET Framework references. It is not a portable dotnet-tool project as currently configured.
