# DatabaseView WebAssembly sample

## Purpose

DatabaseView is a Blazor WebAssembly sample for browsing product groups, products, and related key/value data. It demonstrates the database view-maker API, the browser Web Storage table provider, and server-side directory-backed tables with update tracking.

## Client architecture

The client:
- Starts the Monsajem DOM bridge and loads the generated BasePage resource.
- Registers built-in database pages using Page.SubmitPage.
- Clears browser LocalStorage during startup.
- Creates ClientDataBase with the browser Storage object.
- Uses KeyValue.WebStorageBased.Table for local tables.
- Registers GroupView and GroupEdit templates.
- Displays the Groups table using ShowItems.

The main table model includes ProductGroup, Product, and SimpleData. Product groups can have parent/child group relations and product relations.

## Server architecture

The Server project creates a MyDataBase with update tracking enabled. Its table maker uses KeyValue.DirBased.Table for persistent data under the DB directory. It seeds a Root group and starts the WebSocket-based NetworkService listener on port 8845.

The client also has a configured CDN/static-data URL:
- CDN base: http://localhost:49696/ServerInfo/net5.0/DB
- NetworkService endpoint: 127.0.0.1:8845

Check App.Client and App.Main_Run if changing these addresses. They are separate paths for published files and remote operations.

## Build and run

Client:

    dotnet run --project Tests/WASM/DatabaseView/BlazorApp_NetCore/BlazorApp_NetCore.csproj

Server:

    dotnet run --project Tests/WASM/DatabaseView/Server/Server.csproj

Both projects currently target net5.0 and reference the main library project. Use a compatible runtime or deliberately retarget both sides together.

## Important data warnings

- Client startup calls LocalStorage.Clear(), deleting browser data for the current origin.
- Server startup deletes its DB directory before recreating the sample database.
- Server remote-action handling uses RunRecivedAction. Do not expose it to untrusted clients without implementing a strict permission/authentication layer.
- This is a local development sample, not a production database deployment template.
