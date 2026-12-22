# AsyncTaskExtentions tests

This test area demonstrates the Task_EX helper methods in Monsajem_Incs.Async, particularly bounded execution with StartWait.

## Run

    dotnet run --project Tests/AsyncTaskExtentions/_Test/_Test.csproj

The current project targets net5.0 and references the main Monsajem_incs project.

## What the sample does

The program creates an array of ten Func<Task> actions. Each action writes its index to the console. It then invokes:

    await Monsajem_Incs.Async.Task_EX.StartWait(3, tasks);

The limit of 3 means at most three actions are run concurrently by this helper. The sample is useful for understanding bounded asynchronous work.

## Adapt it

Replace the console action with an asynchronous I/O operation while preserving the bounded concurrency limit:

    Func<Task>[] jobs = urls.Select(async url =>
    {
        await DownloadAsync(url);
    }).ToArray();

    await Task_EX.StartWait(3, jobs);

When using real operations, handle per-task exceptions and cancellation explicitly. This sample is a console harness, not a formal test framework.
