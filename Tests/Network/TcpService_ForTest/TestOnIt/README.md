# Legacy TCP/WebService server executable

This project hosts the server side of the TcpService_ForTest integration scenario. Its Server.cs file contains the server test flow.

## Run

Open Tests/Network/TcpService_ForTest/TcpService.sln in Visual Studio on Windows and build the .NET Framework 4.8 solution. Start TestOnIt first, then run the TestOnClient project.

The service uses the legacy WebService adapter and compiled framework assembly. Keep it on loopback or a trusted test network.
