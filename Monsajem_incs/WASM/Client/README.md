# WASM client helpers

## Purpose

Client contains helpers for communication and application integration in the browser/WebAssembly client. The main Network type connects to the configured remote service and exposes typed NetworkService operations. Other files provide exception, safe-execution, publishing, and user-control helpers.

## Configure and connect

    using Monsajem_Incs.WasmClient;
    using System.Threading.Tasks;

    public static async Task RequestStatus()
    {
        Network.Service_IpAddress = "127.0.0.1";
        Network.Service_Port = 5050;

        await Network.Connect(async operations =>
        {
            await operations.SendData("status");
            string status = await operations.GetData<string>();
        });
    }

Network.Connect executes the callback while the connection is active and closes the session when the callback completes.

## Remote calls

The Network helper includes Remote overloads that call BaseLogin before issuing a remote operation. These use the NetworkService remote delegate feature; only call them against a server that authenticates and authorizes the caller and validates the requested operation.

## Current implementation notes

- Configure Service_IpAddress and Service_Port before calling Connect. The Connect overload parameters Port and Ip are not currently used to select the endpoint in the implementation.
- ShowMessages controls whether the helper displays its built-in progress messages.
- The helper is browser/client code. Do not place API keys, passwords, or other secrets in its static fields or compiled client assets.
- Network operations use the same serialized typed protocol as the server. Client and server must agree on message order and types.
