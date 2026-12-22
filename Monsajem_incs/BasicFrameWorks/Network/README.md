# Network

## Purpose

This module groups the framework's network transports and communication layers. It includes TCP client/server support, the generic NetworkService protocol, WebService adapters, WebSocket wrappers, and the bundled websocket-sharp implementation.

## Main parts

| Folder | Responsibility |
|---|---|
| TcpService | TCP client socket and server listener adapters |
| NetworkService | Transport abstraction, packet framing, typed data transfer, and request/response helpers |
| WebService | HTTP/WebService adapter implementations |
| WebSocket | Framework WebSocket client/server wrappers |
| websocket-sharp | Bundled WebSocket protocol and server implementation |
| Virtual | In-process virtual transport operations |

## Example: TCP request

The higher-level Monsajem_Incs.Net.Tcp.Client class uses the TCP socket adapter and the NetworkService operation protocol:

    using Monsajem_Incs.Net.Tcp;
    using System;
    using System.Net;
    using System.Threading.Tasks;

    public static class TcpExample
    {
        public static async Task Run()
        {
            var client = new Client();
            var endpoint = new IPEndPoint(IPAddress.Loopback, 5050);

            await client.Connect(endpoint, async channel =>
            {
                await channel.SendData("ping");
                string response = await channel.GetData<string>();
                Console.WriteLine(response);
            });
        }
    }

The server must speak the same typed operation sequence. The callback completes when the request/response exchange is finished; the client helper then disconnects the socket.

## Choosing the right layer

- Use TcpService when the transport should be TCP.
- Use NetworkService when you need typed send/receive operations and request/response helpers independent of the transport.
- Use WebSocket or WebService when the endpoint/application specifically requires those web protocols.
- Use Virtual for in-process communication/testing rather than a real network connection.

## Important considerations

- Both sides must agree on message types and operation order.
- TCP is a byte stream, not a message protocol; use the packet APIs or NetworkService framing rather than assuming one receive call equals one send call.
- Remote delegate execution should only be enabled for trusted peers and should be guarded by an explicit permission callback.
- Do not expose a server listener without authentication, authorization, input validation, and sensible request limits.
