# HesabProject accounting sample

## Purpose

HesabProject is a Blazor WebAssembly accounting/contact sample. It models people and their transactions and uses the Monsajem table, relation, page, and database view-maker APIs.

The data model contains:
- Person: number, name, description, and a PartOfTable of transactions.
- Transaction: code, signed value, description, image identifiers, and a RelationItem pointing to its Person.

The UI includes login, person, transaction, menu, and main pages. It displays account balances and transaction history.

## Client database

The client DataBase derives from MonsajemData.DataBase and creates Persons and Transactions tables through a TableMaker. It registers a CDNTable-backed maker and joins a one-to-many relation between a person and that person's transactions.

The project has view configuration for PersonView and TransactionView. The views show running balances and register edit/delete callbacks.

## Run

Client:

    dotnet run --project Tests/WASM/HesabProject/BlazorApp_NetCore/BlazorApp_NetCore.csproj

Server:

    dotnet run --project Tests/WASM/HesabProject/Server/Server.csproj

The client targets net8.0, while the server project currently targets net5.0. This mixed framework setup may require an explicit compatibility update before both parts build cleanly with a modern SDK.

## Usage flow

1. Start the server and make sure its CDN/NetworkService endpoints match the settings in App and Server.
2. Launch the Blazor client in a browser.
3. Complete the login flow.
4. Open the people list, select a person, and inspect or add transactions.
5. Verify the signed transaction total and the per-person running balance.

## Important limitations

- The sample's DataBase.ClearData throws NotImplementedException.
- Several page and edit handlers are application-specific and should be reviewed before using this as a template.
- Network/server code uses remote action dispatch; do not expose it publicly without authentication and restricted delegate permissions.
- Do not use the example's data model as an accounting ledger without adding currency, precision, audit, concurrency, and transaction rules appropriate to the business.
