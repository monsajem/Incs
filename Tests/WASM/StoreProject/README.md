# StoreProject sample

StoreProject is a Blazor WebAssembly sample for a store/catalog application. The folder contains a client application, a server project, generated resource templates, and product/store-related static assets.

## Run

Client:

    dotnet run --project Tests/WASM/StoreProject/BlazorApp_NetCore/BlazorApp_NetCore.csproj

Server:

    dotnet run --project Tests/WASM/StoreProject/Server/Server.csproj

Check the target framework and dependencies of each project before building. The server and client are separate processes with their own configuration.

## Explore

Use the client App and page classes to inspect navigation, database setup, and view generation. The Resorces folder contains reusable templates; wwwroot contains browser-served assets.

Do not expose the sample's remote database actions publicly without adding access control and validation.
