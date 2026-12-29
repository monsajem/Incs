using Monsajem_Incs.Async;
using Monsajem_Incs.Collection.Array.ArrayBased.DynamicSize;
using Monsajem_Incs.Net.Base;
using Monsajem_Incs.Net.Base.Service;
using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;

namespace Monsajem_Incs.Net.Virtual
{

    public class Socket
    {
        public readonly Socket OtherSide;
        private AsyncLocker<Array<object>> Data =
            new() { Value = new Array<object>(10) };

#if DEBUG
        // Control messages are deliberately separate from payloads. The
        // virtual transport supports full-duplex operations, so a parity
        // reader must never consume another operation's control message.
        private sealed class AsyncQueue<t>
        {
            private readonly ConcurrentQueue<t> Items = new();
            private readonly SemaphoreSlim Available = new(0);

            public void Enqueue(t Item)
            {
                Items.Enqueue(Item);
                Available.Release();
            }

            public async Task<t> Dequeue()
            {
                await Available.WaitAsync().ConfigureAwait(false);
                if (Items.TryDequeue(out var Item))
                    return Item;
                throw new InvalidOperationException("Virtual socket parity queue became inconsistent.");
            }
        }

        private readonly AsyncQueue<OprationType> ParityOperations = new();
        private readonly AsyncQueue<OprationType> ParityResponses = new();

        internal void SendParityOperation(OprationType Type) =>
            OtherSide.ParityOperations.Enqueue(Type);

        internal Task<OprationType> ReceiveParityOperation() =>
            ParityOperations.Dequeue();

        internal void SendParityResponse(OprationType Type) =>
            OtherSide.ParityResponses.Enqueue(Type);

        internal Task<OprationType> ReceiveParityResponse() =>
            ParityResponses.Dequeue();
#endif

        public Socket()
        {
            OtherSide = new Socket(this);
        }
        private Socket(Socket OtherSide)
        {
            this.OtherSide = OtherSide;
        }

        public async Task Send(object Data)
        {
            await OtherSide.Data.LockWrite(async () =>
            {
                OtherSide.Data.Value.Insert(Data, 0);
                OtherSide.Data.Changed();
            });
        }
        public Task Send<t>(t Data) => Send((object)Data);

        public async Task<object> Recive()
        {
            while (true)
            {
                object Result = null;
                Task Wait = null;
                await Data.LockWrite(async () =>
                {
                    if (Data.Value.Length > 0)
                    {
                        Result = Data.Value.Pop();
                    }
                    else
                        Wait = Data.WaitForChangeQuque();
                });
                if (Wait == null)
                    return Result;
                await Wait;
                Wait = null;
            }
        }
        public async Task<t> Recive<t>() => (t)await Recive();
    }

    public class AsyncOprations :
        IDisposable, IAsyncOprations
    {
        private Socket Socket;
#if DEBUG
        // Preserve FIFO ordering within each direction, while allowing
        // independent send and receive operations to run at the same time.
        private readonly SemaphoreSlim SendLock = new(1, 1);
        private readonly SemaphoreSlim ReceiveLock = new(1, 1);
#endif
        public AsyncOprations(Socket Socket)
        {
            this.Socket = Socket;
        }

        public async Task<t> SendData<t>(t Data)
        {
#if DEBUG
            await SendLock.WaitAsync().ConfigureAwait(false);
            try
            {
                await SendParity(OprationType.SendData, OprationType.GetData);
                await Socket.Send(Data);
            }
            finally
            {
                SendLock.Release();
            }
#else
            await Socket.Send(Data);
#endif
            return Data;
        }

        public async Task<t> GetData<t>()
        {
#if DEBUG
            await ReceiveLock.WaitAsync().ConfigureAwait(false);
            try
            {
                await GetParity(OprationType.GetData, OprationType.SendData);
                return await Socket.Recive<t>();
            }
            finally
            {
                ReceiveLock.Release();
            }
#else
            return await Socket.Recive<t>();
#endif
        }


        public void Dispose()
        { }

        public Task Stop()
        {
            throw new NotImplementedException();
        }

#if DEBUG

        private async Task SendParity(OprationType ThisType, OprationType ThatType)
        {
            Socket.SendParityOperation(ThisType);

            var Status = await Socket.ReceiveParityResponse();
            if (Status != ThatType)
            {
                var EX = "Wrong opration, This side is '" + ThisType.ToString() + "'" +
                                      " And other side must be '" + ThatType.ToString() + "'" +
                                      " But that is '" + Status.ToString() + "'";
                throw new InvalidOperationException(EX);
            }
        }

        private async Task GetParity(
                      OprationType ThisType,
                      OprationType ThatType)
        {
            var Status = await Socket.ReceiveParityOperation();
            Socket.SendParityResponse(ThisType);
            if (Status != ThatType)
            {
                var EX = "Wrong opration, This side is '" + ThisType.ToString() + "'" +
                        " And other side must be '" + ThatType.ToString() + "'" +
                        " But that is '" + Status.ToString() + "'";
                throw new InvalidOperationException(EX);
            }
        }

        public Task RemoteServices(params Func<object, Task<object>>[] Services)
        {
            throw new NotImplementedException();
        }

        public Task RunServices(Func<Func<(int Position, object Data), Task<object>>, Task> Service)
        {
            throw new NotImplementedException();
        }
#endif

    }

    public class SyncOprations :
        AsyncOprations,
        ISyncOprations
    {
        public SyncOprations(Socket Socket) :
            base(Socket)
        { }

        public new void Stop()
        {
            throw new NotImplementedException();
        }
    }
}