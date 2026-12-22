# TradeProject copy

This folder contains a copied version of the TradeProject WebAssembly application and its server project. It is maintained as a separate experiment rather than a shared source-linked variant.

## Run

Client:

    dotnet run --project "Tests/WASM/TradeProject - Copy/BlazorApp_NetCore/BlazorApp_NetCore.csproj"

Server:

    dotnet run --project "Tests/WASM/TradeProject - Copy/Server/Server.csproj"

Check each csproj for target framework and references; the copied project may not stay synchronized with TradeProject. Compare the source before applying a fix to one or the other.

Use an isolated database directory for the server test and do not expose its remote action protocol to untrusted clients.
