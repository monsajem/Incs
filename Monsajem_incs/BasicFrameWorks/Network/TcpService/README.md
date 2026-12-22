# TcpService

## Purpose

TcpService supplies the TCP transport adapter used by the higher-level NetworkService client. The client adapter wraps System.Net.Sockets.Socket and implements the generic ClientSocket<EndPoint> contract.

The main public types are:

- Monsajem_Incs.Net.Tcp.Client: convenient client that uses the TCP socket implementation.
- Monsajem_Incs.Net.Tcp.Socket.TcpClientSocket: TCP-backed ClientSocket.
- Monsajem_Incs.Net.Tcp.Socket.TcpServerSocket: listener that accepts TCP connections and returns connected client sockets.

## Connect using the high-level client

    using Monsajem_Incs.Net.Tcp;
    using System;
    using System.Net;
    using System.Threading.Tasks;

    public static class Example
    {
        public static async Task Run()
        {
            var client = new Client();
            var address = new IPEndPoint(IPAddress.Loopback, 5050);

            await client.Connect(address, async channel =>
            {
                await channel.SendData("request");
                string response = await channel.GetData<string>();
                Console.WriteLine(response);
            });
        }
    }

The callback receives IAsyncOprations. It can send and receive typed values using the same operation sequence expected by the server. When the callback returns, the high-level client disposes the operations wrapper and disconnects the TCP socket.

## Use the TCP socket directly

For applications that need to control packet framing themselves, create TcpClientSocket and use SendPacket / RecivePacket:

    using Monsajem_Incs.Net.Tcp.Socket;
    using System.Net;
    using System.Text;
    using System.Threading.Tasks;

    public static async Task RunRawClient()
    {
        var socket = new TcpClientSocket();
        await socket.Connect(new IPEndPoint(IPAddress.Loopback, 5051));

        await socket.SendPacket(Encoding.UTF8.GetBytes("hello"));
        byte[] response = await socket.RecivePacket();

        await socket.Disconncet();
    }

The peer must use the same four-byte length-prefixed packet format.

## Server listener

TcpServerSocket wraps a TCP listening socket. Its BeginService method binds and starts listening; WaitForAccept blocks until a client connects and returns the connected ClientSocket abstraction. NetworkService can then wrap that socket in AsyncOprations<TAddress>.

## Current implementation notes

- The TCP adapter currently calls synchronous Socket.Connect, Socket.Send, and Socket.Receive operations inside methods that return Task. Do not assume all transport operations are truly non-blocking.
- The socket layer uses the EndPoint type as its address.
- Keep the client and server operation order consistent. A mismatch can cause the NetworkService parity checks in Debug builds to fail.
- Add timeouts and cancellation at the application layer where required; do not assume the transport's Debug-only timeout settings are production request deadlines.
