# CDN client/server integration tests

This test solution exercises the CDN update protocol using database tables and their update metadata. It contains a client application, a second lightweight client runner, and a CDN_Data folder containing test table data.

## Projects

- TestOnClient: .NET Framework client test project with the main DB_Test implementation.
- _TestOnClient: additional console wrapper that calls DB_Test.Test().
- CDN_Data: stored table data used by the local CDN test scenario.

## Run and inspect

Open Tests/Network/CDN/CDN.sln in Visual Studio and inspect the startup project and port configuration before running. The TestOnClient program sets the console title and calls DB_Test.Test().

The repository includes serialized table data beneath CDN_Data. Treat it as test fixtures; copy the folder before experimenting if you need to preserve the committed dataset.

## What to validate

- Initial client state is populated correctly.
- A server-side record insert/update is reflected by the client update call.
- Deleted keys are removed locally.
- Repeating synchronization without new server changes is idempotent.
- Client and server agree on table names, key types, and update-code metadata.

This is an integration harness rather than a self-contained unit test; verify how the server endpoint is hosted before running.
