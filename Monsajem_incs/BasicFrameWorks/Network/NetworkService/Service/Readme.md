# NetworkService operations

## Purpose

The Service folder contains the typed operation protocol used over a connected ClientSocket. It provides asynchronous and synchronous operation interfaces, the concrete AsyncOprations<TAddress> implementation, and a client helper that connects, runs an operation callback, and disconnects.

The public operation interface is IAsyncOprations in the Monsajem_Incs.Net.Base.Service namespace. The implementation is AsyncOprations<TAddress>.

## Common client pattern

    using Monsajem_Incs.Net.Tcp;
    using System;
    using System.Net;
    using System.Threading.Tasks;

    public static class Example
    {
        public static async Task Run()
        {
            var client = new Client();

            await client.Connect(
                new IPEndPoint(IPAddress.Loopback, 5050),
                async operations =>
                {
                    await operations.SendData("lookup");
                    string result = await operations.GetData<string>();
                    Console.WriteLine(result);
                });
        }
    }

The client callback is the lifetime of the request session. When it returns, Client.Connect disposes the operation wrapper and disconnects the socket. Keep all required request/response operations inside the callback.

## Sending and receiving data

IAsyncOprations provides single-value and array methods:

    await operations.SendData(42);
    int received = await operations.GetData<int>();

    await operations.SendArray(new[] { "red", "green", "blue" });
    string[] colors = await operations.GetArray<string>();

The array API sends the element count first. Both peers must agree on the element type and operation order.

## Synchronizing a result

Sync can exchange whether the local action succeeded and propagate an error message to the other side:

    await operations.Sync(() =>
    {
        // Perform a short local action.
    });

    await operations.Sync();

Call the matching Sync operation on the peer at the corresponding point in the protocol. It is not a general transaction manager and does not roll back application state.

## Remote actions

The interface includes RunOnOtherSide overloads for executing a delegate on the peer. The receiving side dispatches pending work through RunRecivedAction and may provide a permission callback.

This facility serializes delegates and is intended for controlled trusted-peer scenarios. Do not expose it directly to arbitrary internet clients. Inspect/allow-list the delegate in the receiving permission callback, or use explicit message commands for untrusted clients.

## Synchronous wrapper

SyncOprations<TAddress> implements ISyncOprations by waiting on the asynchronous methods. It can simplify legacy synchronous flows, but it blocks the calling thread. Prefer AsyncOprations<TAddress> and await in server, desktop, and web application code.

## Client lifecycle

Client<TAddress>.Connect performs the following steps:

1. Connect the underlying ClientSocket<TAddress>.
2. Construct an AsyncOprations<TAddress> or SyncOprations<TAddress> wrapper.
3. Invoke the caller's callback.
4. Dispose the wrapper and disconnect the socket.

If the callback throws, handle that exception at the call site. Do not assume the callback may keep using the operations object after it has returned.
