# Database upgrade executable

This console project hosts the DatabaseUpgrider migration scenario.

## Run

    dotnet run --project Tests/Datawork/DB_Upgrade/TestOn_ArrayDB/_TestOn_ArrayDB.csproj -c Release

The project targets net5.0.

## Default behavior

Program.Main:
1. Constructs OldDataBase.
2. Inserts several Person records.
3. Creates friend and parent/child relation entries.
4. Constructs NewDataBase.
5. Calls DatabaseUpgrider.UpgridDatabase(OldDB, NewDB).

The old and new classes currently have very similar schemas, so this is a starting point for testing a migration, not a demonstration of a complex schema transformation.

Extend the test with explicit assertions for record count, key preservation, field mapping, relation integrity, and failure handling when modifying the upgrade algorithm.
