# KeyValueDB smoke-test executable

## Run

    dotnet run --project Benchmarks/Datawork/KeyValueDB/_Test/_Test.csproj -c Release

The executable targets net5.0 and references the main library.

## What it does

The program creates a directory-backed table for Person records, inserts a record with Name = "ali", and reads the first table entry. The test verifies a basic insert/read path; it does not currently perform a full performance comparison or assert persistence across process restarts.

Run it in a disposable working directory because the backing table creates files beneath the current directory. For a persistence test, close the table, launch a new process, reopen the same directory, and assert the stored record is still present.
