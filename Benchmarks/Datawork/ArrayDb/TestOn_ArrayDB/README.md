# ArrayDb benchmark executable

This folder contains the console project that runs the ArrayDb data-work benchmark.

## Run

From the repository root:

    dotnet run --project Benchmarks/Datawork/ArrayDb/TestOn_ArrayDB/_TestOn_ArrayDB.csproj -c Release

The project targets net5.0 and references the main Monsajem_incs library. If the required .NET 5 runtime is not installed, the project may compile with a compatible SDK but the executable will need an appropriate runtime or retargeting.

## Default behavior

Program.Main calls PerformanceTest(), which inserts, updates, and deletes a large number of records in an ArrayTable<Person,string>. The other test methods in Program.cs are not automatically run.

This is an executable experiment, not a unit-test project with isolated assertions. Review the enabled code before changing the record count or using it as a benchmark baseline.
