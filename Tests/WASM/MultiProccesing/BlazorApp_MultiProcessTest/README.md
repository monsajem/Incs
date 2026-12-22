# Blazor multi-process test application

This project is the second WebAssembly application in the MultiProccesing sample group. It has its own Blazor host and test components for exercising the multi-process scenario.

## Run

    dotnet run --project Tests/WASM/MultiProccesing/BlazorApp_MultiProcessTest/BlazorApp_MultiProcessTest.csproj

Inspect the project's Program.cs and components to identify the active worker scenario. The project is a test host, not a production worker abstraction.

Validate message ordering, cancellation, error propagation, and cleanup when changing the sample.
