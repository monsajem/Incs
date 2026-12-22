# CDN TestOnClient application

This project contains the primary client-side CDN integration test code. Program.Main sets the console title and invokes DB_Test.Test().

## Build and run

Open Tests/Network/CDN/CDN.sln in Visual Studio and select TestOnClient as the startup project. The project is an older .NET Framework application; check its target framework and package references before building on a modern SDK.

The client test uses ArrayTable and TCP NetworkService components as part of the CDN scenario. Run the matching server/data setup and ensure its endpoint/port matches the client configuration.

## Before running

- Back up CDN_Data if the test writes into it.
- Confirm the server is available.
- Inspect Client_DB.cs for the actual synchronization sequence.
- Validate the resulting records after each update.
