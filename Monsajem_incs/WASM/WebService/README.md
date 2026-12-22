# WebAssembly WebService client

## Purpose

This folder contains a NetworkService client transport implemented on top of System.Net.WebSockets.ClientWebSocket. It allows a browser/WebAssembly client to use the framework's typed NetworkService operations over a WebSocket connection.

The main public types are Monsajem_Incs.Net.Web.EndPoint and Monsajem_Incs.Net.Web.Client.

## Connect to a WebSocket service

    using Monsajem_Incs.Net.Web;
    using System.Threading.Tasks;

    public static async Task Connect()
    {
        var client = new Client();

        await client.Connect(
            new EndPoint
            {
                IpAddress = "127.0.0.1",
                Port = 5050
            },
            async operations =>
            {
                await operations.SendData("hello");
                string response = await operations.GetData<string>();
            });
    }

The callback uses IAsyncOprations. The peer must implement the same typed operation sequence over the matching WebSocket protocol.

## Transport behavior

The client:
- Opens a ClientWebSocket connection to the configured host and port.
- Sends serialized payload bytes as binary WebSocket messages.
- Receives bytes from the WebSocket and passes them to the shared ClientSocket buffering/framing layer.
- Closes the WebSocket with NormalClosure during disconnect.

## Current limitations

- The current implementation constructs a ws:// URI. It does not choose wss:// for secure WebSocket transport.
- The WebSocket calls use CancellationToken.None; the caller cannot pass cancellation through this helper.
- The endpoint model contains only IP address and port; it does not expose a custom path, query, headers, or subprotocol configuration.
- Use only with a server that speaks the corresponding Monsajem NetworkService binary protocol; this is not a generic JSON WebSocket client.
