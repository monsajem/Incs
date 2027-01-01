using System.Net;
using System.Net.Sockets;

namespace Network.IntegrationTests;

internal static class NetworkTestSupport
{
    internal static readonly TimeSpan Timeout = TimeSpan.FromSeconds(15);

    internal static async Task<byte[]> ReadExactlyAsync(Stream stream, int count)
    {
        var result = new byte[count];
        var offset = 0;

        while (offset < count)
        {
            var read = await stream.ReadAsync(result.AsMemory(offset, count - offset))
                .AsTask()
                .WaitAsync(Timeout);

            if (read == 0)
                throw new EndOfStreamException(
                    $"The peer closed the stream after {offset} of {count} bytes.");

            offset += read;
        }

        return result;
    }

    internal static async Task<byte[]> ReadPacketAsync(Stream stream)
    {
        var header = await ReadExactlyAsync(stream, sizeof(int));
        var size = BitConverter.ToInt32(header, 0);

        if (size < 0 || size > 4 * 1024 * 1024)
            throw new InvalidDataException($"Invalid test packet length: {size}.");

        return await ReadExactlyAsync(stream, size);
    }

    internal static async Task WritePacketFragmentedAsync(Stream stream, byte[] payload)
    {
        var header = BitConverter.GetBytes(payload.Length);

        for (var i = 0; i < header.Length; i++)
        {
            await stream.WriteAsync(header.AsMemory(i, 1))
                .AsTask()
                .WaitAsync(Timeout);
            await Task.Yield();
        }

        for (var offset = 0; offset < payload.Length; offset += 37)
        {
            var count = Math.Min(37, payload.Length - offset);
            await stream.WriteAsync(payload.AsMemory(offset, count))
                .AsTask()
                .WaitAsync(Timeout);
        }

        await stream.FlushAsync().WaitAsync(Timeout);
    }

    internal static int GetAvailableTcpPort()
    {
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();

        try
        {
            return ((IPEndPoint)listener.LocalEndpoint).Port;
        }
        finally
        {
            listener.Stop();
        }
    }
}
