# WebAssembly multi-processing experiments

This folder contains two Blazor WebAssembly applications used to experiment with browser-side worker/multi-processing support.

## Projects

- BlazorApp1: a small Blazor application whose Program.cs registers the BlazorWorker service through AddWorkerFactory().
- BlazorApp_MultiProcessTest: a separate app for testing multi-process/worker behavior.

## Run

    dotnet run --project Tests/WASM/MultiProccesing/BlazorApp1/BlazorApp1/BlazorApp1.csproj

Run the second application from its own project file:

    dotnet run --project Tests/WASM/MultiProccesing/BlazorApp_MultiProcessTest/BlazorApp_MultiProcessTest.csproj

## What to verify

- Worker creation succeeds in the target browser.
- Messages and data are transferred correctly between the UI and worker.
- UI rendering remains responsive while work is running.
- Exceptions and worker termination are handled.
- Unsupported APIs fail gracefully.

Worker support depends on browser/runtime capabilities and the project's BlazorWorker package version. These are experiments, not a general task scheduler.
