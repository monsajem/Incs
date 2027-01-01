using Monsajem_Incs.Net.Base.Socket.Exceptions;
using System;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;

namespace Monsajem_Incs.Net.Tcp.Socket
{
    public partial class TcpClientSocket : Base.Socket.ClientSocket<System.Net.EndPoint>
    {
        public System.Net.Sockets.Socket ClientSocket;

        internal new bool IsConnected { set => base.IsConnected = value; }

        public TcpClientSocket(System.Net.Sockets.Socket ClientSocket)
        {
            this.ClientSocket = ClientSocket;
        }
        public TcpClientSocket()
        { }

        protected override Task Inner_Connect(EndPoint Address)
        {
            ClientSocket = new System.Net.Sockets.Socket(
                System.Net.Sockets.AddressFamily.InterNetwork,
                System.Net.Sockets.SocketType.Stream,
                System.Net.Sockets.ProtocolType.Tcp);

            return ClientSocket.ConnectAsync(Address);
        }

        protected override Task Inner_Disconnect()
        {
            ClientSocket?.Dispose();
            return Task.CompletedTask;
        }

        protected override async Task Inner_Send(byte[] Data)
        {
            var sent = 0;
            while (sent < Data.Length)
            {
                var count = await ClientSocket.SendAsync(
                    Data.AsMemory(sent),
                    SocketFlags.None).ConfigureAwait(false);

                if (count == 0)
                    throw new SocketClosedExeption(
                        "The TCP connection was closed while sending data.");

                sent += count;
            }
        }

        public override async Task<int> Recive(byte[] Buffer)
        {
            if (Buffer.Length == 0)
                return 0;

            var received = await ClientSocket.ReceiveAsync(
                Buffer.AsMemory(),
                SocketFlags.None).ConfigureAwait(false);

            if (received == 0)
            {
                IsConnected = false;
                ClientSocket.Dispose();
                throw new SocketClosedExeption(
                    "The remote TCP endpoint closed the connection.");
            }

            return received;
        }
    }
}
