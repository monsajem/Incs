# TradeProject_Crypto sample

This folder contains the crypto-oriented variant of the TradeProject Blazor WebAssembly sample, including the browser client, server, and its own resources and data structures.

## Run

Client:

    dotnet run --project Tests/WASM/TradeProject_Crypto/BlazorApp_NetCore/BlazorApp_NetCore.csproj

Server:

    dotnet run --project Tests/WASM/TradeProject_Crypto/Server/Server.csproj

The client currently uses the older net5.0 Blazor WebAssembly stack and references a prebuilt Monsajem_incs assembly path. Update the framework and references intentionally before building with a current SDK.

Use this sample to compare the crypto-specific application flow with TradeProject. Validate all market data, order calculations, and external API responses before relying on them.
