# Array extension test executable

## Run the test

    dotnet run --project Benchmarks/Datawork/ArrayExtentions/Test/_Test.csproj -c Release

The project targets net8.0 and references the main Monsajem_incs project.

## Default run

Main opens a local file named DB, wraps it in StreamCollection<string>, then runs the randomized SafeTest, SafeTestBinary, and BugTest paths. The source also contains optional Timing-based read and insert/delete experiments, but these are not the methods selected by Main.

## Important

The program may create or modify DB, a.txt, and DebugLog in its working directory. Use a disposable working directory. If adapting this code into a formal benchmark, fix the random seed, use repeatable inputs, warm up the code, isolate each test, and add correctness assertions after every operation sequence.
