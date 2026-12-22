# BlazorApp1 copied WASM sample

This folder contains a copied Blazor WebAssembly client with login, person, and transaction pages and a generated resource hierarchy.

## Run

    dotnet run --project "Tests/WASM_New/BlazorApp1 - Copy/BlazorApp1/BlazorApp1.csproj"

Inspect Program.cs, App.cs, DataBase.cs, and LoadPages for startup, data-table setup, and navigation. The resource templates under Resorces are compiled to C# wrappers through Monsajem.tt.

This is a copied test application. Compare it with the original HesabProject before applying changes; the two copies may have different database models and UI resources.
