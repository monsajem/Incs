using System.Net.WebSockets;
using System.Text;
using Monsajem_Incs.Net.Web.WebSocket.Server;
using Xunit;

namespace Network.IntegrationTests;

public sealed class WebSocketIntegrationTests
{
    [Fact]
    public async Task WebSocket_server_handshakes_and_sends_text_and_binary_frames_at_length_boundaries()
    {
        var port = NetworkTestSupport.GetAvailableTcpPort();
        var server = new WebSocketServer();
        WebSocketSession? session = null;

        server.Listen(port);

        try
        {
            var acceptTask = Task.Run(() => server.Accept());

            using var client = new ClientWebSocket();
            using var timeout = new CancellationTokenSource(NetworkTestSupport.Timeout);

            await client.ConnectAsync(
                new Uri($"ws://127.0.0.1:{port}/"),
                timeout.Token);

            session = await acceptTask.WaitAsync(NetworkTestSupport.Timeout);
            Assert.Equal(WebSocketState.Open, client.State);

            var lengths = new[] { 0, 1, 125, 126, 65_535, 65_536 };

            for (var index = 0; index < lengths.Length; index++)
            {
                var length = lengths[index];
                var isBinary = index % 2 == 1;

                var payload = isBinary
                    ? Enumerable.Range(0, length).Select(i => (byte)(i % 251)).ToArray()
                    : Encoding.UTF8.GetBytes(new string('x', length));

                session.Send(payload, isBinary);

                var (received, messageType) = await ReceiveMessage(client, timeout.Token);

                Assert.Equal(payload, received);
                Assert.Equal(
                    isBinary ? WebSocketMessageType.Binary : WebSocketMessageType.Text,
                    messageType);
            }

            session.Close();

            var closeBuffer = new byte[16];
            var closeResult = await client.ReceiveAsync(
                new ArraySegment<byte>(closeBuffer),
                timeout.Token);

            Assert.Equal(WebSocketMessageType.Close, closeResult.MessageType);
        }
        finally
        {
            try { session?.Close(); } catch { }
            server.Stop();
        }
    }

    private static async Task<(byte[] Payload, WebSocketMessageType MessageType)> ReceiveMessage(
        ClientWebSocket client,
        CancellationToken cancellationToken)
    {
        using var message = new MemoryStream();
        var buffer = new byte[8192];
        WebSocketReceiveResult result;

        do
        {
            result = await client.ReceiveAsync(
                new ArraySegment<byte>(buffer),
                cancellationToken);

            if (result.MessageType == WebSocketMessageType.Close)
                return (message.ToArray(), result.MessageType);

            message.Write(buffer, 0, result.Count);
        }
        while (!result.EndOfMessage);

        return (message.ToArray(), result.MessageType);
    }
}
