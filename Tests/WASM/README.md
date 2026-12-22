# WebAssembly application samples

## Purpose

This folder contains standalone Blazor/WebAssembly applications that demonstrate the Monsajem_Incs browser layer and database/view helpers. These are sample applications, not part of the main library build.

## Samples

| Folder | Application purpose |
|---|---|
| DatabaseView | Product/category browser using browser Web Storage on the client and directory-backed tables on the server |
| HesabProject | Accounting/contact and transaction application with Person and Transaction tables |
| HesabProject0 | Earlier/alternate accounting sample |
| MultiProccesing | WebAssembly worker/multi-processing experiments |
| ObjectView | Object/database view sample |
| ShowPages | Page-routing and view display sample |
| StoreProject | Store/catalog sample |
| TradeProject | Trading-oriented application sample |
| TradeProject_Crypto | Crypto-oriented variant of the trading sample |
| TradeProject - Copy | Copy of the trade application used as a separate experiment |

## Build and run

Each sample has its own Blazor client project and, where needed, a separate server project. For example:

    dotnet run --project Tests/WASM/DatabaseView/BlazorApp_NetCore/BlazorApp_NetCore.csproj

The server side is a separate project:

    dotnet run --project Tests/WASM/DatabaseView/Server/Server.csproj

Many samples still target net5.0 while some newer samples use net8.0. Several older project files also contain prebuilt DLL references with absolute developer-specific paths. Check the target framework and project references in the exact sample before building.

## Runtime model

- Client applications run in the browser through Blazor WebAssembly.
- Server projects create tables and register remote NetworkService actions.
- CDN/static files may be written beneath a sample's CDN/ServerInfo folder.
- Pages and table views are generated from embedded resource templates.

## Security and test-data warnings

- These examples are development samples. Some server programs call RunRecivedAction without a restricted permission callback; keep them on localhost or a trusted isolated network.
- The sample clients may clear browser LocalStorage at startup.
- Server projects may delete/recreate their DB folders before inserting sample data.
- Never point a sample at production storage and do not place secrets in WASM client code.
