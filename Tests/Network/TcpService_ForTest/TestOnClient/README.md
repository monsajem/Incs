# Legacy TCP/WebService client executable

This project is the client application in the legacy TcpService_ForTest solution. Its Client.cs file contains the client-side test flow.

## Run

Open Tests/Network/TcpService_ForTest/TcpService.sln in Visual Studio on Windows, build the solution, start TestOnIt (server), and then run TestOnClient.

The project targets .NET Framework 4.8 and references the compiled TcpService_test project plus a legacy Monsajem_incs_NetFramework DLL. Confirm the configured endpoints before starting the client.
