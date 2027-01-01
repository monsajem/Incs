# Network integration tests

This project exercises the network code that is included in the main Monsajem_incs assembly. It is intentionally separate from the historical, manually coordinated client/server samples already under this directory.

## Run locally

Run the suite in both configurations:

    dotnet test Tests/Network/Network.IntegrationTests.csproj --configuration Debug
    dotnet test Tests/Network/Network.IntegrationTests.csproj --configuration Release

The project targets the same .NET version as Monsajem_incs.csproj and uses xUnit so the tests are discoverable by dotnet test.

## Coverage

- TCP connection state, duplicate connect, local and remote close, send-after-close, negative packet lengths, and the graceful disconnect handshake.
- Length-prefixed packet framing for empty payloads and the 1/125/126/65535/65536-byte boundaries.
- Fragmented packet headers and bodies, plus concurrent packet sends to verify that headers and bodies are not interleaved.
- Real TCP NetworkService exchanges for typed values, arrays, empty arrays, synchronization success/failure, and all twelve RunOnOtherSide delegate shapes. Both instance and static method delegates are exercised, and the remote permission callback is invoked for each request.
- Full-duplex virtual transport and its array operations.
- The custom WebSocket server handshake and outbound text/binary frames at the same important payload-length boundaries.

The workflow runs Debug and Release separately. Debug exercises the operation-order/parity path; Release exercises the production path without Debug parity messages.

## Scope notes

The delegate serializer now resolves both instance and static methods when restoring a delegate, so both forms can be exercised by the NetworkService remote-call tests.

The main project explicitly removes BasicFrameWorks/Network/WebService/WebService_Sharp.cs and the bundled BasicFrameWorks/Network/websocket-sharp sources from compilation. They are therefore not part of this assembly-level integration suite. The WebSocket test covers the compiled custom WebSocketServer/WebSocketSession send path; it does not claim to validate the excluded websocket-sharp implementation or every malformed inbound WebSocket frame.
