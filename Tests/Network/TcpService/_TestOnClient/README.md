# TCP client test project

This console project exercises the client side of the TCP NetworkService protocol. It contains Client_DB.cs and remote-call test files for client-side requests.

## Run

    dotnet run --project Tests/Network/TcpService/_TestOnClient/_TestOnClient.csproj

The project targets net5.0 and references both the main library and the _TestOnServer project. This reference means the server-side test code is also available to the client test build; check _Program.cs to see whether it starts or invokes any server component.

## Usage

Start the client against the expected local server endpoint. Confirm that the server uses the same operation sequence and data types.

Review RemoteObjTest_Client.cs and RemoteTest_Client.cs when adding remote-operation cases. Keep tests restricted to local/trusted peers.
