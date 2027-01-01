using System.Net;
using Monsajem_Incs.Net.Base.Service;
using Monsajem_Incs.Net.Tcp.Socket;
using Xunit;

namespace Network.IntegrationTests;

public sealed class NetworkServiceIntegrationTests
{
    [Fact]
    public async Task Typed_values_arrays_empty_arrays_and_sync_errors_round_trip_over_tcp()
    {
        var (listener, clientSocket, serverSocket) = await CreateTcpPair();

        try
        {
            IAsyncOprations client = new AsyncOprations<EndPoint>(clientSocket, IsServer: false);
            IAsyncOprations server = new AsyncOprations<EndPoint>(serverSocket, IsServer: true);

            var serverTask = Task.Run(async () =>
            {
                var request = await server.GetData<string>();
                await server.SendData("reply:" + request);

                var numbers = await server.GetArray<int>();
                await server.SendArray(numbers.Select(number => $"item-{number}").ToArray());

                var empty = await server.GetArray<int>();

                await server.Sync();

                string? syncError = null;
                try
                {
                    await server.Sync();
                }
                catch (Exception exception)
                {
                    syncError = exception.Message;
                }

                var finalValue = await server.GetData<long>();
                await server.SendData(finalValue + 1);

                return (Numbers: numbers, Empty: empty, SyncError: syncError);
            });

            await client.SendData("network-test");
            Assert.Equal("reply:network-test", await client.GetData<string>());

            var sourceNumbers = new[] { -1, 0, 1, 42, int.MaxValue };
            await client.SendArray(sourceNumbers);

            Assert.Equal(
                sourceNumbers.Select(number => $"item-{number}"),
                await client.GetArray<string>());

            await client.SendArray(Array.Empty<int>());

            await client.Sync(static () => { });
            await client.Sync(
                static () => throw new InvalidOperationException("intentional-sync-failure"));

            await client.SendData(9_876_543_210L);
            Assert.Equal(9_876_543_211L, await client.GetData<long>());

            var serverResult = await serverTask.WaitAsync(NetworkTestSupport.Timeout);
            Assert.Equal(sourceNumbers, serverResult.Numbers);
            Assert.Empty(serverResult.Empty);
            Assert.Contains("intentional-sync-failure", serverResult.SyncError);

            await Task.WhenAll(client.Stop(), server.Stop())
                .WaitAsync(NetworkTestSupport.Timeout);
        }
        finally
        {
            await CloseTcpPair(listener, clientSocket, serverSocket);
        }
    }

    [Fact]
    public async Task RunOnOtherSide_executes_a_remote_function_and_checks_permission_callback()
    {
        var (listener, clientSocket, serverSocket) = await CreateTcpPair();

        try
        {
            IAsyncOprations client = new AsyncOprations<EndPoint>(clientSocket, IsServer: false);
            IAsyncOprations server = new AsyncOprations<EndPoint>(serverSocket, IsServer: true);
            var permissionChecks = 0;
            var arithmetic = new RemoteArithmetic();

            var serverTask = Task.Run(async () =>
            {
                await server.RunRecivedAction<int>(
                    _ => Interlocked.Increment(ref permissionChecks),
                    14);
                await server.RunRecivedAction<int>(
                    _ => Interlocked.Increment(ref permissionChecks),
                    14);
            });

            var instanceResult = await client
                .RunOnOtherSide<int, int>(arithmetic.Triple)
                .WaitAsync(NetworkTestSupport.Timeout);

            var staticResult = await client
                .RunOnOtherSide<int, int>(StaticRemoteArithmetic.AddForty)
                .WaitAsync(NetworkTestSupport.Timeout);

            await serverTask.WaitAsync(NetworkTestSupport.Timeout);

            Assert.Equal(42, instanceResult);
            Assert.Equal(54, staticResult);
            Assert.Equal(2, permissionChecks);
        }
        finally
        {
            await CloseTcpPair(listener, clientSocket, serverSocket);
        }
    }


    private static async Task<(TcpServerSocket Listener, TcpClientSocket Client, TcpClientSocket Server)> CreateTcpPair()
    {
        var listener = new TcpServerSocket();
        listener.BeginService(new IPEndPoint(IPAddress.Loopback, 0));

        var endpoint = (IPEndPoint)listener.ServerSocket.LocalEndPoint!;
        var acceptedTask = Task.Run(() => listener.WaitForAccept());

        var client = new TcpClientSocket();

        try
        {
            await client.Connect(endpoint).WaitAsync(NetworkTestSupport.Timeout);
            var accepted = await acceptedTask.WaitAsync(NetworkTestSupport.Timeout);

            return (listener, client, (TcpClientSocket)accepted);
        }
        catch
        {
            listener.ServerSocket.Close();
            await client.Close();
            throw;
        }
    }

    private static async Task CloseTcpPair(
        TcpServerSocket listener,
        TcpClientSocket client,
        TcpClientSocket server)
    {
        try { await client.Close(); } catch { }
        try { await server.Close(); } catch { }
        try { listener.ServerSocket.Close(); } catch { }
    }
}

public sealed class RemoteArithmetic
{
    public int Triple(int value) => value * 3;
}

public static class StaticRemoteArithmetic
{
    public static int AddForty(int value) => value + 40;
}
