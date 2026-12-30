# KeyValueDB regression tests

This test guards against Windows filename collisions caused by case-insensitive paths and verifies that the directory-backed table can be disposed and immediately reopened without a racing metadata writer.

Run on .NET 8:

    dotnet run --project Tests/Datawork/KeyValueDBRegression/KeyValueDBRegression.csproj --configuration Release

The test deliberately inserts integer keys whose legacy Base64 filenames differ only by letter case (including 2/106, 20/124, and 5200/5304), then verifies every record before and after reopening.
