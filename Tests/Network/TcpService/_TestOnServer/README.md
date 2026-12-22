# TCP server test project

This console project contains the TCP server-side code used by the matching client test. Files include Server_DB.cs and remote operation handlers.

## Run

    dotnet run --project Tests/Network/TcpService/_TestOnServer/_TestOnServer.csproj

The project targets net5.0 and references the main Monsajem_incs library.

Run the server before starting the matching client, unless the test's own startup code creates the service. Check _Program.cs and Server_DB.cs for the configured port, table setup, and operation sequence.

This is a local integration test harness; do not bind it publicly without adding an explicit security layer.
