# TradeProject sample

TradeProject is a Blazor WebAssembly application sample with trading-oriented pages and supporting server code. The project references Skender.Stock.Indicators and contains resource templates and browser-side static assets.

## Run

Client:

    dotnet run --project Tests/WASM/TradeProject/BlazorApp_NetCore/BlazorApp_NetCore.csproj

Server:

    dotnet run --project Tests/WASM/TradeProject/Server/Server.csproj

The client project currently targets net5.0 and contains a reference to a prebuilt Monsajem_incs DLL plus a developer-specific absolute JavaScript interop DLL path. It will not be portable to another machine without correcting those references.

## Maintenance notes

- The project has trimming enabled; reflection-based view/resource generation should be tested after publishing.
- It lazy-loads several assemblies, including networking and WebSocket components.
- Keep external indicator library versions and source data assumptions documented when changing trading calculations.
- This repository sample is not a trading system recommendation or a production-ready order-management platform.
