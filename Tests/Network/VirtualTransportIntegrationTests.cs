using Monsajem_Incs.Net.Base.Service;
using Monsajem_Incs.Net.Virtual;
using Xunit;

namespace Network.IntegrationTests;

public sealed class VirtualTransportIntegrationTests
{
    [Fact]
    public async Task Virtual_socket_supports_full_duplex_messages_and_array_operations()
    {
        var leftSocket = new Socket();
        IAsyncOprations left = new AsyncOprations(leftSocket);
        IAsyncOprations right = new AsyncOprations(leftSocket.OtherSide);

        var leftReceives = left.GetData<string>();
        var rightReceives = right.GetData<int>();

        await Task.WhenAll(
            left.SendData(42),
            right.SendData("reply-from-right"),
            leftReceives,
            rightReceives)
            .WaitAsync(NetworkTestSupport.Timeout);

        Assert.Equal("reply-from-right", await leftReceives);
        Assert.Equal(42, await rightReceives);

        var values = new[] { "alpha", "", "gamma", "delta" };
        await left.SendArray(values);
        Assert.Equal(values, await right.GetArray<string>());

        await left.SendArray(Array.Empty<long>());
        Assert.Empty(await right.GetArray<long>());
    }
}
