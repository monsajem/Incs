# TcpService integration solution

This solution contains separate client and server console projects to exercise TCP transport and NetworkService operations.

## Projects

- _TestOnClient: client-side tests for ordinary requests and remote object/delegate operations.
- _TestOnServer: server-side listener and matching operations.

Both projects target net5.0 in the current source and reference the main library.

## Run

Open Tests/Network/TcpService/TcpService.sln in Visual Studio. Configure the server project as a startup project and run it first. Then run the client project in a second process.

## Protocol requirements

Client and server must:
- Use the same address/port.
- Agree on the sequence and type of SendData/GetData operations.
- Use matching remote operation registrations.
- Handle disconnects and errors explicitly.

The test harness is intended for local integration testing. Do not expose the sample server to untrusted networks without authentication, authorization, input validation, and request limits.
