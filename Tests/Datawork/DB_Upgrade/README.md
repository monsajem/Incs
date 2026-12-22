# Database upgrade tests

## Purpose

This test scenario demonstrates the DatabaseUpgrider API by creating an old database object, inserting records and relations, then migrating its data into a new database object.

The example defines OldDataBase and NewDataBase classes. Each exposes a Persons table with a key selector based on Person.Name and relation fields for friends, parent, and child links.

## Run

    dotnet run --project Tests/Datawork/DB_Upgrade/TestOn_ArrayDB/_TestOn_ArrayDB.csproj -c Release

The project targets net5.0 and references the main library.

## Core migration sequence

The test's main flow is:

    var oldDb = new OldDataBase();
    oldDb.Persons.Insert(person => person.Name = "dave");
    oldDb.Persons.Insert(person => person.Name = "john");

    // Set up relation values on oldDb...

    var newDb = new NewDataBase();
    DatabaseUpgrider.UpgridDatabase(oldDb, newDb);

The exact source uses the misspelled API name UpgridDatabase. Keep that spelling when calling the current implementation.

## What this test does and does not prove

The test exercises transfer between two database model objects and includes relation data in the old model. The current program does not contain explicit assertions for every migrated record or relation. Add count, key, field, and relation assertions before using it as a migration acceptance test.

Use copies of test data only. Do not point an upgrade experiment at the only copy of a production database.
