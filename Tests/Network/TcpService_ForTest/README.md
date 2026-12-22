# Legacy TcpService / WebService integration solution

This folder contains an older multi-project test setup for TCP and WebService integration. Unlike the newer net5.0 tests in TcpService, these projects target .NET Framework 4.7/4.8 and reference a prebuilt Monsajem_incs_NetFramework DLL.

## Projects

- TcpService: library/test host project containing Test.cs and WebService client/server implementations.
- TestOnClient: client executable.
- TestOnIt: server executable.

## Build and run

Open Tests/Network/TcpService_ForTest/TcpService.sln in Visual Studio on Windows with the matching .NET Framework developer packs installed. Build the solution and check the HintPath references to the compiled Monsajem_incs_NetFramework assembly.

Run the server project first, then the client. Verify the port and endpoint settings in Server.cs and Client.cs.

## Maintenance note

The solution references build outputs and legacy framework targets. It is not automatically aligned with the current net8.0 library project. Update project references and framework targets deliberately before migrating it.
