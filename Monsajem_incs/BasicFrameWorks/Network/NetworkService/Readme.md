# NetworkService

## Purpose

NetworkService is the framework's typed communication layer over a socket transport. It separates byte transport from application operations: a ClientSocket handles connection and bytes, while AsyncOprations exposes typed values, arrays, synchronization, and remote-operation helpers.

The primary namespace is Monsajem_Incs.Net.Base.Service. The socket abstractions are in Monsajem_Incs.Net.Base.Socket.

## Use the TCP client helper

For common TCP request/response work, the easiest entry point is Monsajem_Incs.Net.Tcp.Client:

    using Monsajem_Incs.Net.Tcp;
    using System;
    using System.Net;
    using System.Threading.Tasks;

    public static class Example
    {
        public static async Task Run()
        {
            var client = new Client();
            var server = new IPEndPoint(IPAddress.Loopback, 5050);

            await client.Connect(server, async operations =>
            {
                await operations.SendData("get-status");
                string status = await operations.GetData<string>();
                Console.WriteLine(status);
            });
        }
    }

The code assumes the server reads a string and replies with a string in the same order. The connection is closed after the callback returns.

## Typed operations

IAsyncOprations exposes the common asynchronous operations:

- SendData<T>(value) and GetData<T>() transfer one typed value.
- SendArray<T>(items) and GetArray<T>() transfer a count-prefixed sequence.
- RunOnOtherSide(...) requests execution of a delegate on the peer.
- RunRecivedAction(...) receives and dispatches a remote delegate request.
- Sync(...) exchanges success/error state between the two sides.
- Stop() ends the operation session and disconnects the underlying socket.

SyncOprations provides synchronous wrappers around the asynchronous methods. Prefer IAsyncOprations in asynchronous applications; blocking synchronous wrappers can block a UI thread or cause thread-pool starvation.

## Direct socket / operation construction

If the application already has a connected ClientSocket<TAddress>, it can construct an operations object directly:

    using Monsajem_Incs.Net.Base.Service;
    using Monsajem_Incs.Net.Tcp.Socket;
    using System.Net;
    using System.Threading.Tasks;

    public static async Task UseConnectedSocket()
    {
        var socket = new TcpClientSocket();
        await socket.Connect(new IPEndPoint(IPAddress.Loopback, 5050));

        using var operations =
            new AsyncOprations<EndPoint>(socket, IsServer: false);

        await operations.SendData("hello");
        string response = await operations.GetData<string>();

        await operations.Stop();
    }

The IsServer flag selects the side-specific diagnostic/parity behavior. It does not authenticate the peer.

## Protocol rules

- Both peers must call SendData and GetData in matching order and agree on each value's type.
- Variable-size serialized values are sent as length-prefixed packets; fixed-size values use their known serialized size.
- SendArray sends the item count before the individual elements.
- Debug builds exchange operation-type and sequence information to detect mismatched call order.
- The connection helper disconnects after the user callback completes.

## Remote delegate security

RunOnOtherSide serializes delegate information so the peer can invoke the corresponding operation. The receiving side can pass a permission callback to RunRecivedAction to inspect the delegate before it is executed.

Remote delegate execution is powerful and should be restricted to trusted peers. Do not accept arbitrary delegate execution from unauthenticated clients. Prefer a small explicit command protocol when peers are not fully trusted.

## Related folders

- Socket: base ClientSocket and ServerSocket abstractions, framing, and connection lifecycle.
- Service: synchronous/asynchronous operation interfaces and the higher-level client request helper.
- TcpService: TCP transport implementation.
