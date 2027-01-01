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
    public async Task RunOnOtherSide_supports_all_delegate_shapes_and_instance_and_static_methods()
    {
        var (listener, clientSocket, serverSocket) = await CreateTcpPair();

        try
        {
            IAsyncOprations client = new AsyncOprations<EndPoint>(clientSocket, IsServer: false);
            IAsyncOprations server = new AsyncOprations<EndPoint>(serverSocket, IsServer: true);
            var permissionChecks = 0;
            var arithmetic = new RemoteArithmetic();
            const int input = 14;

            // RunRecivedAction implements all twelve request codes. The instance
            // and static Func<Data, Result> cases are both checked.
            var serverTask = Task.Run(async () =>
            {
                for (var i = 0; i < 13; i++)
                {
                    await server.RunRecivedAction<int>(
                        _ => Interlocked.Increment(ref permissionChecks),
                        input);
                }
            });

            // 0: Action<ISyncOprations>
            await client.RunOnOtherSide(
                (Action<ISyncOprations>)RemoteDelegateHandlers.AcceptOperations);

            // 1: Action<ISyncOprations, Data>
            await client.RunOnOtherSide<int>(
                (Action<ISyncOprations, int>)RemoteDelegateHandlers.AcceptOperationsAndData);

            // 2: Action
            await client.RunOnOtherSide(
                (Action)RemoteDelegateHandlers.Accept);

            // 3: Action<Data>
            await client.RunOnOtherSide<int>(
                (Action<int>)RemoteDelegateHandlers.AcceptData);

            // 4: Func<Result>
            Assert.Equal(
                42,
                await client.RunOnOtherSide<int>(
                    (Func<int>)RemoteDelegateHandlers.ReturnFortyTwo));

            // 5: Func<Data, Result> (instance and static method targets)
            Assert.Equal(42, await client.RunOnOtherSide<int, int>(arithmetic.Triple));
            Assert.Equal(
                54,
                await client.RunOnOtherSide<int, int>(StaticRemoteArithmetic.AddForty));

            // 6: Func<IAsyncOprations, Task>
            await client.RunOnOtherSide(
                (Func<IAsyncOprations, Task>)RemoteDelegateHandlers.AcceptAsyncOperations);

            // 7: Func<IAsyncOprations, Data, Task>
            await client.RunOnOtherSide<int>(
                (Func<IAsyncOprations, int, Task>)RemoteDelegateHandlers.AcceptAsyncOperationsAndData);

            // 8: Func<Task>
            await client.RunOnOtherSide(
                (Func<Task>)RemoteDelegateHandlers.AcceptAsync);

            // 9: Func<Data, Task>
            await client.RunOnOtherSide<int>(
                (Func<int, Task>)RemoteDelegateHandlers.AcceptAsyncData);

            // 10: Func<Task<Result>>
            Assert.Equal(
                7,
                await client.RunOnOtherSide<int>(
                    (Func<Task<int>>)RemoteDelegateHandlers.ReturnAsync));

            // 11: Func<Data, Task<Result>>
            Assert.Equal(
                16,
                await client.RunOnOtherSide<int, int>(
                    (Func<int, Task<int>>)RemoteDelegateHandlers.ReturnAsyncWithData));

            await serverTask.WaitAsync(NetworkTestSupport.Timeout);
            Assert.Equal(13, permissionChecks);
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

public static class RemoteDelegateHandlers
{
    public static void AcceptOperations(ISyncOprations operations) { }
    public static void AcceptOperationsAndData(ISyncOprations operations, int data) { }
    public static void Accept() { }
    public static void AcceptData(int data) { }
    public static int ReturnFortyTwo() => 42;
    public static Task AcceptAsyncOperations(IAsyncOprations operations) => Task.CompletedTask;
    public static Task AcceptAsyncOperationsAndData(IAsyncOprations operations, int data) => Task.CompletedTask;
    public static Task AcceptAsync() => Task.CompletedTask;
    public static Task AcceptAsyncData(int data) => Task.CompletedTask;
    public static Task<int> ReturnAsync() => Task.FromResult(7);
    public static Task<int> ReturnAsyncWithData(int data) => Task.FromResult(data + 2);
}
