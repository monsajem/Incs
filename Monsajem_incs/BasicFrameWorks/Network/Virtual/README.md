# Virtual network transport

The Virtual folder contains the operation definitions used by the framework's in-process virtual socket transport. It is useful for connecting two NetworkService operation endpoints without opening a real TCP or WebSocket connection.

## Typical role

The database CDN synchronization implementation uses a pair of virtual socket endpoints to run the same update protocol locally on each side. This avoids needing a network listener for the internal synchronization algorithm while preserving the typed operation sequence.

## Guidance

Use the virtual transport for internal protocol composition and tests. It is not a network security boundary and does not provide remote connectivity. For actual client/server communication, use TcpService or the WebSocket transport.
