# Newer WASM application experiments

This folder contains a newer/copy variant of the Blazor application previously kept under Tests/WASM. It includes a BlazorApp1 client, page classes for login/person/transactions, and its own resource hierarchy.

## Run

    dotnet run --project "Tests/WASM_New/BlazorApp1 - Copy/BlazorApp1/BlazorApp1.csproj"

The project has a separate solution and resource tree. Check its csproj for the target framework and package versions before building; do not assume it is automatically the latest supported variant just because the folder is named WASM_New.

## Explore

Start at Program.cs and App.cs, then follow DataBase.cs and LoadPages. Compare these files with HesabProject to understand which fixes or page implementations have diverged.
