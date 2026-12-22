# Hybrid database test runner

## Run

    dotnet run --project Tests/Datawork/Hybride_File_Memory_DB/Test/_Test.csproj -c Release

The project targets net5.0 and references the main library.

## Test paths

The Program.cs file contains more than one manually selectable test path, including file-backed DirectoryTable relations and a CDN register scenario using FileRegister<object>. Inspect Main to see which method is currently called.

The CDN example uses DataRegister.Register, CDNTable, and relation metadata. The relation example exercises many-to-many and one-to-many table relationships.

## Important

Some test methods delete existing directories/files before writing new test data. Run only with a disposable current working directory. Add assertions for persisted data and related records before treating this as a regression suite.
