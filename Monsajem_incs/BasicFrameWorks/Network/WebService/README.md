# WebService adapters

This folder contains the WebService adapter implementations used by the networking layer. The source distinguishes the framework's own web-service implementation from the Sharp-based implementation.

## Choosing an implementation

Inspect WebService_Own.cs and WebService_Sharp.cs to determine which host/runtime capabilities are required by the application. This folder contains adapters rather than a single high-level HTTP API.

## Usage guidance

Use the adapter that matches the runtime and endpoint contract of the application, and keep the client and server protocol configuration consistent. The repository does not provide a complete isolated usage sample in this folder, so the exact constructor and lifecycle should be taken from the implementation you intend to use rather than inferred from the folder name.

## Security and operations

- Use authenticated endpoints when sending private data.
- Validate all data received from a remote service.
- Prefer encrypted transport when crossing an untrusted network.
- Handle connection failures and remote service errors explicitly.
