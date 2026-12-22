# BlazorApp1 worker sample

This folder contains the BlazorApp1 project used by the WASM multi-processing experiment. Program.cs registers the BlazorWorker factory through dependency injection and starts the WebAssembly host.

## Run

    dotnet run --project Tests/WASM/MultiProccesing/BlazorApp1/BlazorApp1/BlazorApp1.csproj

Use this project to experiment with worker creation and UI/background coordination. Check the component source for the actual worker operation; the startup registration alone does not run background work.

Test on each target browser because WebAssembly worker support and browser isolation rules can differ.
