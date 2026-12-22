# WebSocket wrappers

## Purpose

This folder contains framework-level WebSocket client/server wrapper classes in clsCL.cs and clsSV.cs. They sit above the underlying WebSocket implementation and adapt it to the framework's networking conventions.

## Where to start

Inspect clsCL.cs for client-side connection and message handling and clsSV.cs for server-side behavior. The lower-level implementation is in the sibling websocket-sharp folder; the higher-level TCP and typed NetworkService APIs are documented in the Network and NetworkService README files.

## Choosing between this folder and NetworkService

- Use these wrappers when the application is working directly with the WebSocket-specific wrapper API.
- Use NetworkService when the application needs the framework's typed SendData/GetData and remote-operation protocol on top of a socket transport.

## Security notes

Use authenticated and encrypted WebSocket endpoints for private data. Validate every received message and impose message-size and request limits at the server. WebSocket communication is not authenticated merely because the connection was successfully upgraded.
