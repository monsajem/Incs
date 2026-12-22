# NetworkService socket layer

## Purpose

The Socket folder contains the transport-neutral socket contract and the common connection/framing implementation used by NetworkService.

The core types live in Monsajem_Incs.Net.Base.Socket:

- IClientSocket: send, receive, packet framing, and disconnect operations.
- ClientSocket<TAddress>: common connection state, buffered receive logic, packet framing, and lifecycle handling.
- ServerSocket<TAddress>: server-side hooks for starting a listener, accepting a client, and disconnecting the listener.
- SocketExeption and derived exception types: report connection and socket lifecycle failures. These class names retain the spelling used by the source.

## Raw bytes versus packets

Raw Send and Recive operate on the byte stream. A TCP stream does not preserve application message boundaries, so one receive call must not be assumed to return exactly one send call.

SendPacket and RecivePacket add a four-byte length prefix before the payload. Use them when both peers agree to the same packet framing.

## Direct TCP packet example

    using Monsajem_Incs.Net.Tcp.Socket;
    using System.Net;
    using System.Text;
    using System.Threading.Tasks;

    public static async Task Run()
    {
        var socket = new TcpClientSocket();

        await socket.Connect(
            new IPEndPoint(IPAddress.Loopback, 5051));

        await socket.SendPacket(Encoding.UTF8.GetBytes("hello"));
        byte[] response = await socket.RecivePacket();

        await socket.Disconncet();
    }

This example requires a server that accepts the connection and replies with a packet using the same framing.

## Connection lifecycle

ClientSocket<TAddress> provides:

- Connect(address): invoke the transport-specific connection hook and mark the socket connected.
- Close(): close the transport and clear the connection state.
- Disconncet(): wait for pending sends, attempt the final handshake, and close.
- Send(data) and Recive(buffer): transfer raw bytes.
- Recive(size): read until the requested number of bytes has been accumulated.
- SendPacket(data) and RecivePacket(): transfer a length-prefixed packet.
- OnError: event raised when a socket error is detected.

The source spells Recive and Disconncet this way; use those exact member names when calling this API.

## Implementing another transport

To add another transport, derive from ClientSocket<TAddress> and override the protected transport hooks:

- Inner_Connect(address)
- Inner_Disconnect()
- Inner_Send(data)

The base class handles shared buffering, packet framing, and the connection lifecycle. The transport adapter is responsible for moving bytes and for feeding received bytes into the base class's receive buffer.

## Error handling and safety

- Subscribe to OnError and handle connection loss in the application.
- Use packet framing or the typed NetworkService protocol instead of assuming byte-stream message boundaries.
- Validate packet sizes and deserialize only expected message types.
- Use TLS or another authenticated transport when data crosses an untrusted network.
- The socket layer does not by itself provide application authentication or authorization.
- Do not assume thread safety for multiple independent protocol conversations over one socket unless the application serializes their access.
