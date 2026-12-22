# ArrayDb tests

## Purpose

This test project exercises ArrayTable<TValue,TKey>, the in-memory table provider. It demonstrates basic record operations and contains a large insert/update/delete workload.

## Run

    dotnet run --project Tests/Datawork/ArrayDb/TestOn_ArrayDB/_TestOn_ArrayDB.csproj -c Release

The console project currently targets net5.0 and references the main library.

## Simple usage shown in the source

    var people = new ArrayTable<Person, string>(
        person => person.Name,
        IsUpdateAble: false);

    people.Insert(person => person.Name = "babak");
    people.Insert(person => person.Name = "ali");

    people.Update(
        person => person.Name = "ali",
        person => person.Name = "alex");

ArrayTable is in-memory; this test does not measure disk persistence.

## Default run

Program.Main runs PerformanceTest(), which inserts one million records, updates them, and then deletes them. SimpleTest and SafeTest are alternative methods in the same file but are not enabled by Main.

Run with enough memory and in Release configuration. The workload is large and may take time depending on the machine. Do not compare it directly with file-backed database results.
