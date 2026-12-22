# FileDatabase test runner

## Run

    dotnet run --project Tests/Datawork/FileDatabase/Test/_Test.csproj -c Release

The console project targets net5.0 and references the main library.

## Default test

Main calls Test(), which creates two DirectoryTable instances, joins a many-to-many relation between Person and Product records, inserts records, accepts a relation key, updates both records, and reads the resulting items.

There is also a Test2 path containing three-table relation examples and a PerformanceTest method that is not enabled by Main.

## Prepare a safe working directory

The program removes selected files beneath Persons and Products under Environment.CurrentDirectory before rebuilding the test data. Do not execute it from a folder containing a real database.

After running, inspect both directories and add assertions for the expected parent/child relation membership. The program currently uses Console.ReadKey and is intended for interactive manual testing.
