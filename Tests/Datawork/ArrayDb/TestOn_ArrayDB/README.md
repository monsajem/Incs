# ArrayDb test runner

This folder contains the console executable for the ArrayDb tests.

## Execute

    dotnet run --project Tests/Datawork/ArrayDb/TestOn_ArrayDB/_TestOn_ArrayDB.csproj -c Release

The project targets net5.0 and references the main Monsajem_incs project.

## Enabled scenario

The current Main calls PerformanceTest(). It creates an ArrayTable<Person,string> and performs one million inserts, followed by one million updates and one million deletes, measuring each group with Timing.run.

The same Program.cs contains SimpleTest and SafeTest methods. They are not invoked by default; call them explicitly when working on those test paths.

This is a manual console harness rather than a unit test project. The performance loop uses memory-only ArrayTable and does not test disk durability.
