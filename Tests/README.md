# Test and sample projects

## Purpose

This directory contains console test harnesses, integration tests, and full sample applications for the Monsajem.Incs library. Most tests are executable programs rather than xUnit/NUnit projects, so running dotnet test at the repository root will not execute every test.

## Test areas

- AsyncTaskExtentions: bounded asynchronous task execution.
- Datawork: arrays, database providers, upgrade/migration, serialization, and stream collection behavior.
- DynamicAssembly: runtime code-generation test project.
- Network: TCP and CDN client/server integration.
- Tester: timing and linked-object traversal experiment.
- WASM: browser applications such as DatabaseView, ObjectView, HesabProject, StoreProject, and TradeProject.
- WASM_New: a newer Blazor/WebAssembly sample tree.
- WebsiteService: Windows Forms host that launches the library's HTTP service and opens a browser.

## Run a console test

Run the individual project that contains the Main method, for example:

    dotnet run --project Tests/Datawork/ArrayDb/TestOn_ArrayDB/_TestOn_ArrayDB.csproj -c Release

Many console test projects target net5.0, while the main library now targets net8.0. Use a compatible SDK/runtime or update the project target/reference configuration before assuming the test will run with a current runtime.

## Safety and reproducibility

- Read the project's Main method before executing it; that determines which test path actually runs.
- Several tests create, truncate, or delete files/directories beneath Environment.CurrentDirectory.
- Networking tests may open local ports and expect another process to act as the peer.
- WASM samples are separate applications with their own client/server projects and should be built/run from their respective project paths.
- These harnesses are useful for regression and manual inspection, but they are not one unified automated test suite.
