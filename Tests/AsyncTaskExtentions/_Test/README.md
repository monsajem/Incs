# AsyncTaskExtentions console runner

## Run

    dotnet run --project Tests/AsyncTaskExtentions/_Test/_Test.csproj

This project targets net5.0 and references the main library.

## Default test

Main creates ten asynchronous delegates, each printing its captured index, and passes them to Task_EX.StartWait(3, tasks). The harness exercises the bounded concurrency overload.

To test a different limit, change the first argument and compare the number of concurrently active operations. Use a controlled test action with a counter and a maximum-observed-concurrency value when verifying the limit programmatically.
