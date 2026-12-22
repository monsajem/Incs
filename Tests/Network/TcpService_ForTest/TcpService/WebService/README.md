# Legacy WebService adapters for TCP tests

This folder contains the client and server WebService adapters used by the legacy TcpService_ForTest project.

- Client: ClientWebService.cs.
- Server: WebService.cs.

These files belong to an older .NET Framework integration test project. Build them through the parent TcpService_test.csproj; they are not a standalone executable.

Use this code when maintaining the legacy test solution. For new applications, prefer the current NetworkService and WASM WebService client modules documented under BasicFrameWorks/Network and Monsajem_incs/WASM.
