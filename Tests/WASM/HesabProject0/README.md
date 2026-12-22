# HesabProject0 sample

This folder contains an earlier or alternative version of the accounting WebAssembly application. Its project structure includes a Blazor client, a server project, resource templates, and application page classes.

The client is launched from its own Blazor project:

    dotnet run --project Tests/WASM/HesabProject0/BlazorApp_NetCore/BlazorApp_NetCore.csproj

The server is separate:

    dotnet run --project Tests/WASM/HesabProject0/Server/Server.csproj

Inspect each csproj for its exact target framework and package references before building. The sample contains its own resources and data models; do not assume its schema or route configuration is interchangeable with HesabProject.

Use this folder when comparing earlier UI/data-model experiments. Review the startup and database setup before running because sample servers can create or reset local storage.
