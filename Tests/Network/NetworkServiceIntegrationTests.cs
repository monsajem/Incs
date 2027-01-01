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
            using var dispatchSignals = new SemaphoreSlim(0);
            var arithmetic = new RemoteArithmetic();
            const int input = 14;

            // RunRecivedAction implements all twelve request codes. The instance
            // and static Func<Data, Result> cases are both checked.
            var serverTask = Task.Run(async () =>
            {
                for (var i = 0; i < 13; i++)
                {
                    await server.RunRecivedAction<int>(
                        _ =>
                        {
                            Interlocked.Increment(ref permissionChecks);
                            dispatchSignals.Release();
                        },
                        input);
                }
            });

            // 0: Action<ISyncOprations>
            await RunRemoteCall("0: Action<ISyncOprations>", () =>
                client.RunOnOtherSide(
                    (Action<ISyncOprations>)RemoteDelegateHandlers.AcceptOperations),
                dispatchSignals, serverTask);

            // 1: Action<ISyncOprations, Data>
            await RunRemoteCall("1: Action<ISyncOprations, Data>", () =>
                client.RunOnOtherSide<int>(
                    (Action<ISyncOprations, int>)RemoteDelegateHandlers.AcceptOperationsAndData),
                dispatchSignals, serverTask);

            // 2: Action
            await RunRemoteCall("2: Action", () =>
                client.RunOnOtherSide(
                    (Action)RemoteDelegateHandlers.Accept),
                dispatchSignals, serverTask);

            // 3: Action<Data>
            await RunRemoteCall("3: Action<Data>", () =>
                client.RunOnOtherSide<int>(
                    (Action<int>)RemoteDelegateHandlers.AcceptData),
                dispatchSignals, serverTask);

            // 4: Func<Result>
            Assert.Equal(
                42,
                await RunRemoteCall("4: Func<Result>", () =>
                    client.RunOnOtherSide<int>(
                        (Func<int>)RemoteDelegateHandlers.ReturnFortyTwo),
                    dispatchSignals, serverTask));

            // 5: Func<Data, Result> (instance and static method targets)
            Assert.Equal(
                42,
                await RunRemoteCall("5a: instance Func<Data, Result>", () =>
                    client.RunOnOtherSide<int, int>(arithmetic.Triple),
                    dispatchSignals, serverTask));
            Assert.Equal(
                54,
                await RunRemoteCall("5b: static Func<Data, Result>", () =>
                    client.RunOnOtherSide<int, int>(StaticRemoteArithmetic.AddForty),
                    dispatchSignals, serverTask));

            // 6: Func<IAsyncOprations, Task>
            await RunRemoteCall("6: Func<IAsyncOprations, Task>", () =>
                client.RunOnOtherSide(
                    (Func<IAsyncOprations, Task>)RemoteDelegateHandlers.AcceptAsyncOperations),
                dispatchSignals, serverTask);

            // 7: Func<IAsyncOprations, Data, Task>
            await RunRemoteCall("7: Func<IAsyncOprations, Data, Task>", () =>
                client.RunOnOtherSide<int>(
                    (Func<IAsyncOprations, int, Task>)RemoteDelegateHandlers.AcceptAsyncOperationsAndData),
                dispatchSignals, serverTask);

            // 8: Func<Task>
            await RunRemoteCall("8: Func<Task>", () =>
                client.RunOnOtherSide(
                    (Func<Task>)RemoteDelegateHandlers.AcceptAsync),
                dispatchSignals, serverTask);

            // 9: Func<Data, Task>
            await RunRemoteCall("9: Func<Data, Task>", () =>
                client.RunOnOtherSide<int>(
                    (Func<int, Task>)RemoteDelegateHandlers.AcceptAsyncData),
                dispatchSignals, serverTask);

            // 10: Func<Task<Result>>
            Assert.Equal(
                7,
                await RunRemoteCall("10: Func<Task<Result>>", () =>
                    client.RunOnOtherSide<int>(
                        (Func<Task<int>>)RemoteDelegateHandlers.ReturnAsync),
                    dispatchSignals, serverTask));

            // 11: Func<Data, Task<Result>>
            Assert.Equal(
                16,
                await RunRemoteCall("11: Func<Data, Task<Result>>", () =>
                    client.RunOnOtherSide<int, int>(
                        (Func<int, Task<int>>)RemoteDelegateHandlers.ReturnAsyncWithData),
                    dispatchSignals, serverTask));

            await serverTask.WaitAsync(NetworkTestSupport.Timeout);
            Assert.Equal(13, permissionChecks);
        }
        finally
        {
            await CloseTcpPair(listener, clientSocket, serverSocket);
        }
    }

    private static async Task RunRemoteCall(
        string name,
        Func<Task> call,
        SemaphoreSlim dispatchSignals,
        Task serverTask)
    {
        try
        {
            var operation = call();
            var completed = await Task.WhenAny(
                operation,
                serverTask,
                Task.Delay(NetworkTestSupport.Timeout));

            if (completed == serverTask &&
                (serverTask.IsFaulted || serverTask.IsCanceled))
                await serverTask;

            await operation.WaitAsync(NetworkTestSupport.Timeout);
            await WaitForDispatch(name, dispatchSignals, serverTask);
        }
        catch (Exception exception)
        {
            throw new InvalidOperationException(
                $"Remote delegate request '{name}' failed.",
                exception);
        }
    }

    private static async Task<T> RunRemoteCall<T>(
        string name,
        Func<Task<T>> call,
        SemaphoreSlim dispatchSignals,
        Task serverTask)
    {
        try
        {
            var operation = call();
            var completed = await Task.WhenAny(
                operation,
                serverTask,
                Task.Delay(NetworkTestSupport.Timeout));

            if (completed == serverTask &&
                (serverTask.IsFaulted || serverTask.IsCanceled))
                await serverTask;

            var result = await operation.WaitAsync(NetworkTestSupport.Timeout);
            await WaitForDispatch(name, dispatchSignals, serverTask);
            return result;
        }
        catch (Exception exception)
        {
            throw new InvalidOperationException(
                $"Remote delegate request '{name}' failed.",
                exception);
        }
    }

    private static async Task WaitForDispatch(
        string name,
        SemaphoreSlim dispatchSignals,
        Task serverTask)
    {
        if (serverTask.IsFaulted || serverTask.IsCanceled)
            await serverTask;

        var signal = dispatchSignals.WaitAsync(NetworkTestSupport.Timeout);
        var completed = await Task.WhenAny(signal, serverTask);

        if (serverTask.IsFaulted || serverTask.IsCanceled)
            await serverTask;

        try
        {
            await signal;
        }
        catch (TimeoutException exception)
        {
            throw new TimeoutException(
                $"The server did not dispatch remote delegate request '{name}'.",
                exception);
        }

        if (serverTask.IsFaulted || serverTask.IsCanceled)
            await serverTask;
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
