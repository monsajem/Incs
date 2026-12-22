# HesabProject server

This console project hosts the server-side database and remote actions for the HesabProject WASM client.

## Run

    dotnet run --project Tests/WASM/HesabProject/Server/Server.csproj

The current server project targets net5.0 and references the main library and the Blazor client project.

## Responsibilities

The server-side data model creates a Persons table and a Transactions table using CDNTable. The relation joins Person.Transactions to Transaction.Person, with the transaction side marked as a child. The CDN DataRegister stores the state used by synchronization.

The server output path is configured to write CDN files beneath the project's CDN/ServerInfo folder.

## Security

The server project uses the NetworkService remote-action path. This is a sample server intended for local development. Do not expose it to the public internet without authentication, authorization, a strict remote operation allow-list, TLS, and input validation.
