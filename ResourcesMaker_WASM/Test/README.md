# ResourcesMaker console smoke test

This .NET Framework 4.8 console project calls ResourcesMaker.MakeCs against the sibling Monsajem_ResourcesMaker/Resorces directory.

## Build and run

On Windows with the .NET Framework 4.8 developer pack and Visual Studio/MSBuild:

    msbuild ResourcesMaker_WASM/Monsajem_ResourcesMaker.sln /p:Configuration=Debug
    ResourcesMaker_WASM/Test/bin/Debug/Test.exe

Run from the expected solution-relative working directory because Program.cs computes the resource path from Environment.CurrentDirectory.

## Current behavior

Main invokes MakeCs and discards the returned source string. It verifies that the generator can traverse and process the current resource tree but does not write Monsajem.cs or compare the generated output.

For a real generation workflow, capture the returned string and write it to the target generated file, then compile the containing WASM project.
