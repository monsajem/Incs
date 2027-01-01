using System.Net;
using System.Net.Sockets;
using Monsajem_Incs.Net.Base.Socket.Exceptions;
using Monsajem_Incs.Net.Tcp.Socket;
using Xunit;

namespace Network.IntegrationTests;

public sealed class TcpSocketIntegrationTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(125)]
    [InlineData(126)]
    [InlineData(65_535)]
    [InlineData(65_536)]
    public async Task Packet_framing_handles_empty_small_and_large_payloads(int length)
    {
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();

        var socket = new TcpClientSocket();
        TcpClient? peer = null;

        try
        {
            var endpoint = (IPEndPoint)listener.LocalEndpoint;
            var acceptTask = listener.AcceptTcpClientAsync();

            await socket.Connect(endpoint).WaitAsync(NetworkTestSupport.Timeout);
            peer = await acceptTask.WaitAsync(NetworkTestSupport.Timeout);

            var payload = Enumerable.Range(0, length)
                .Select(i => (byte)(i % 251))
                .ToArray();

            var readFromClient = NetworkTestSupport.ReadPacketAsync(peer.GetStream());
            await socket.SendPacket(payload).WaitAsync(NetworkTestSupport.Timeout);
            Assert.Equal(payload, await readFromClient);

            var reply = Enumerable.Range(0, length)
                .Select(i => (byte)((i * 7) % 253))
                .ToArray();

            var fragmentedWrite = NetworkTestSupport.WritePacketFragmentedAsync(
                peer.GetStream(), reply);

            var received = await socket.RecivePacket()
                .WaitAsync(NetworkTestSupport.Timeout);

            await fragmentedWrite;
            Assert.Equal(reply, received);
        }
        finally
        {
            peer?.Dispose();
            await socket.Close();
            listener.Stop();
        }
    }

    [Fact]
    public async Task Concurrent_packet_sends_never_interleave_headers_and_payloads()
    {
        const int packetCount = 48;

        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();

        var socket = new TcpClientSocket();
        TcpClient? peer = null;

        try
        {
            var acceptTask = listener.AcceptTcpClientAsync();
            await socket.Connect((IPEndPoint)listener.LocalEndpoint)
                .WaitAsync(NetworkTestSupport.Timeout);

            peer = await acceptTask.WaitAsync(NetworkTestSupport.Timeout);

            var packets = Enumerable.Range(0, packetCount)
                .Select(index =>
                {
                    var payload = new byte[512 + index * 13];
                    BitConverter.TryWriteBytes(payload.AsSpan(), index);
                    Array.Fill(payload, (byte)(index + 1), sizeof(int), payload.Length - sizeof(int));
                    return payload;
                })
                .ToArray();

            var reader = Task.Run(async () =>
            {
                var received = new List<byte[]>(packetCount);
                for (var i = 0; i < packetCount; i++)
                    received.Add(await NetworkTestSupport.ReadPacketAsync(peer.GetStream()));
                return received;
            });

            var sends = packets.Select(packet => socket.SendPacket(packet)).ToArray();
            await Task.WhenAll(sends).WaitAsync(NetworkTestSupport.Timeout);

            var receivedPackets = await reader.WaitAsync(NetworkTestSupport.Timeout);

            Assert.Equal(
                packets.Select(packet => Convert.ToBase64String(packet)).OrderBy(value => value),
                receivedPackets.Select(packet => Convert.ToBase64String(packet)).OrderBy(value => value));
        }
        finally
        {
            peer?.Dispose();
            await socket.Close();
            listener.Stop();
        }
    }

    [Fact]
    public async Task Connection_state_duplicate_connect_and_send_after_close_are_reported()
    {
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();

        var socket = new TcpClientSocket();
        TcpClient? peer = null;

        try
        {
            var endpoint = (IPEndPoint)listener.LocalEndpoint;
            var acceptTask = listener.AcceptTcpClientAsync();

            await socket.Connect(endpoint).WaitAsync(NetworkTestSupport.Timeout);
            peer = await acceptTask.WaitAsync(NetworkTestSupport.Timeout);

            Assert.True(socket.IsConnected);
            await Assert.ThrowsAsync<ConnectionFailedExeption>(
                () => socket.Connect(endpoint));

            await socket.Close();

            Assert.False(socket.IsConnected);
            await Assert.ThrowsAsync<SocketClosedExeption>(
                () => socket.Send(new byte[] { 1, 2, 3 }));

            await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
                () => socket.Recive(-1));
        }
        finally
        {
            peer?.Dispose();
            await socket.Close();
            listener.Stop();
        }
    }

    [Fact]
    public async Task Negative_packet_length_is_rejected()
    {
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();

        var socket = new TcpClientSocket();
        TcpClient? peer = null;

        try
        {
            var acceptTask = listener.AcceptTcpClientAsync();
            await socket.Connect((IPEndPoint)listener.LocalEndpoint)
                .WaitAsync(NetworkTestSupport.Timeout);

            peer = await acceptTask.WaitAsync(NetworkTestSupport.Timeout);
            await peer.GetStream().WriteAsync(BitConverter.GetBytes(-1));

            await Assert.ThrowsAsync<InvalidOperationException>(
                async () => await socket.RecivePacket().WaitAsync(NetworkTestSupport.Timeout));
        }
        finally
        {
            peer?.Dispose();
            await socket.Close();
            listener.Stop();
        }
    }

    [Fact]
    public async Task Remote_close_is_reported_as_socket_closed()
    {
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();

        var socket = new TcpClientSocket();
        TcpClient? peer = null;

        try
        {
            var acceptTask = listener.AcceptTcpClientAsync();
            await socket.Connect((IPEndPoint)listener.LocalEndpoint)
                .WaitAsync(NetworkTestSupport.Timeout);

            peer = await acceptTask.WaitAsync(NetworkTestSupport.Timeout);
            peer.Close();

            await Assert.ThrowsAsync<SocketClosedExeption>(
                async () => await socket.Recive(1).WaitAsync(NetworkTestSupport.Timeout));

            Assert.False(socket.IsConnected);
        }
        finally
        {
            peer?.Dispose();
            await socket.Close();
            listener.Stop();
        }
    }

    [Fact]
    public async Task Graceful_disconnect_waits_for_the_peer_handshake_and_closes()
    {
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();

        var socket = new TcpClientSocket();
        TcpClient? peer = null;

        try
        {
            var acceptTask = listener.AcceptTcpClientAsync();
            await socket.Connect((IPEndPoint)listener.LocalEndpoint)
                .WaitAsync(NetworkTestSupport.Timeout);

            peer = await acceptTask.WaitAsync(NetworkTestSupport.Timeout);

            var disconnect = socket.Disconncet();
            var handshakeByte = await NetworkTestSupport.ReadExactlyAsync(peer.GetStream(), 1);
            await peer.GetStream().WriteAsync(handshakeByte);

            await disconnect.WaitAsync(NetworkTestSupport.Timeout);
            Assert.False(socket.IsConnected);
        }
        finally
        {
            peer?.Dispose();
            await socket.Close();
            listener.Stop();
        }
    }
}
