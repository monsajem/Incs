# Network integration tests

This directory contains end-to-end console tests for the networking layer, including CDN synchronization and TCP client/server communication.

## Areas

- CDN: table update/synchronization tests with server data under CDN_Data and client test applications.
- TcpService: a client project, a server project, and helper types for testing remote operations.
- TcpService_ForTest: an older .NET Framework 4.7/4.8 test solution with separate service, client, and server projects.

## Run

Build/run the relevant solution under its own folder. The newer TcpService console projects target net5.0; TcpService_ForTest targets .NET Framework 4.7/4.8 and references a prebuilt Monsajem_incs_NetFramework assembly.

## Important

- Start the server before the client unless the client test explicitly starts the server itself.
- Ensure the configured port is available and the local firewall permits loopback traffic.
- Both peers must use the same message types and NetworkService operation sequence.
- CDN tests use table data and update codes; keep test data isolated.
- Some test sources include legacy binaries/paths and may require adjustment for the current .NET 8 main project.
