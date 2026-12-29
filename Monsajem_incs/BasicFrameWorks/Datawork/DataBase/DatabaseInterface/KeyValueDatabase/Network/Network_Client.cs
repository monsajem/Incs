using Monsajem_Incs.Net.Base.Service;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Monsajem_Incs.Database.Base
{
    public static partial class Extentions
    {
        private class IRemoteUpdateReciver<ValueType, KeyType> :
            IRemoteUpdateSender<ValueType, KeyType>
            where KeyType : IComparable<KeyType>
        {
            public Collection.Array.TreeBased.Array<KeyType> ShouldDelete =
                new();
            public int StartPos;
            public int ServerItemsCount;
            public int EndPos;
            private readonly Action<ValueType> MakeingUpdate;
            private readonly Action<KeyType> Deleted;

            public IRemoteUpdateReciver(
                IAsyncOprations Client,
                Table<ValueType, KeyType> Table,
                UpdateAble<KeyType>[] UpdateCodes,
                Func<KeyType, Task<ValueType>> GetItem,
                bool IsPartOfTable,
                int ServerItemsCount,
                Action<ValueType> MakeingUpdate,
                Action<KeyType> Deleted) :
                base(Client, Table, UpdateCodes, GetItem, IsPartOfTable)
            {
                this.ServerItemsCount = ServerItemsCount;
                this.MakeingUpdate = MakeingUpdate;
                this.Deleted = Deleted;
                EndPos = Math.Min(Table.UpdateAble.UpdateCodes.Length, ServerItemsCount) - 1;

                UpdateFromPosToUpCode = async (Pos, ClientUpCode) =>
                {
                    await UpdateNextItems();
                };
                UpdateFromPosToEnd = async (Pos) =>
                {
                    await UpdateNextItems();
                };

#if DEBUG_UpdateAble
                Debuger = async () =>
                {
                    {
                        var ClientUpdates = Table.UpdateAble.UpdateCodes;
                        var ServerUpdates = await Client.GetData(ClientUpdates);//1
                        if (ServerUpdates.Length != ClientUpdates.Length)
                            throw new FormatException("Updates are wrong. Count is Wrong.");
                        for (int i = 0; i < ServerUpdates.Length; i++)
                        {
                            var ClientUpdate = ClientUpdates[i];
                            var ServerUpdate = ServerUpdates[i];
                            if (ClientUpdate.Key.CompareTo(ServerUpdate.Key)!=0)
                                throw new FormatException("Updates are wrong. key is wrong.");
                            if (ClientUpdate.UpdateCode!=ServerUpdate.UpdateCode)
                                throw new FormatException("Updates are wrong. Update Code is wrong.");
                        }
                    }

                    {
                        var ClientDatas = Table.KeysInfo.Keys.ToArray();
                        var ServerDatas = await Client.GetData(ClientDatas);//2
                        if (ServerDatas.Length != ClientDatas.Length)
                            throw new FormatException("Updates are wrong. Count is Wrong.");
                        for (int i = 0; i < ServerDatas.Length; i++)
                        {
                            var ClientData = ClientDatas[i];
                            var ServerData = ServerDatas[i];
                            if (ClientData.CompareTo(ServerData) != 0)
                                throw new FormatException("Updates are wrong. key is wrong.");    
                        }
                    }
                };
#endif
            }

            private void Added(KeyType Key, ulong UpdateCode, ulong ParentUpdateCode = 0)
            {
                Table.UpdateAble.Changed(Key, Key, UpdateCode);
                if (IsPartOfTable)
                    ParentTable.UpdateAble.Changed(Key, Key, ParentUpdateCode);
                if (ShouldDelete.BinarySearch(Key).Index > -1)
                    _ = ShouldDelete.BinaryDelete(Key);
            }

            private void AddShouldDelete(KeyType Key)
            {
                if (ShouldDelete.BinarySearch(Key).Index < 0)
                    _ = ShouldDelete.BinaryInsert(Key);
            }

            private void Removed(KeyType Key)
            {
                Table.UpdateAble.DeleteDontUpdate(Key);
                AddShouldDelete(Key);
            }

            private async Task UpdateNextItems()
            {
#if DEBUG
                if (IsPartOfTable)
                    Console.WriteLine("[DBSYNC-C] waiting for PartOfTable count");
#endif
                var Len = await Client.GetData<int>();
#if DEBUG
                if (IsPartOfTable)
                    Console.WriteLine($"[DBSYNC-C] received count={Len}");
#endif
                var ServerUpCodes = new ulong[Len];
                ulong[] ServerUpCodes_Parent = null;
                if (IsPartOfTable)
                    ServerUpCodes_Parent = new ulong[Len];
                for (int i = 0; i < Len; i++)
                {
#if DEBUG
                    if (IsPartOfTable)
                        Console.WriteLine($"[DBSYNC-C] waiting partCode[{i}]");
#endif
                    var UpCode = await Client.GetData<ulong>();
#if DEBUG
                    if (IsPartOfTable)
                        Console.WriteLine($"[DBSYNC-C] received partCode[{i}]={UpCode}");
#endif
                    if (IsPartOfTable)
                    {
#if DEBUG
                        Console.WriteLine($"[DBSYNC-C] waiting parentCode[{i}]");
#endif
                        var ParentUpCode = await Client.GetData<ulong>();
#if DEBUG
                        Console.WriteLine($"[DBSYNC-C] received parentCode[{i}]={ParentUpCode}");
#endif
#if DEBUG
                        Console.WriteLine($"[DBSYNC-C] entry {i}: part={UpCode}, parent={ParentUpCode}");
#endif
                        if (ParentTable.UpdateAble.IsExist(ParentUpCode))
                        {
                            var ParentUpDate = ParentTable.UpdateAble[ParentUpCode];
                            if (PartTable.IsExist(ParentUpDate.Key) == false)
                                _ = PartTable.Accept(ParentUpDate.Key);
                            Added(ParentUpDate.Key, UpCode, ParentUpCode);
#if DEBUG
                            Console.WriteLine($"[DBSYNC-C] parent code exists for {ParentUpDate.Key}; sending include=false");
#endif
                            _ = await Client.SendData(false);
#if DEBUG
                            Console.WriteLine($"[DBSYNC-C] include=false sent for {ParentUpDate.Key}");
#endif
                            StartPos++;
                            Len--;
                            i--;
                        }
                        else
                        {
#if DEBUG
                            Console.WriteLine($"[DBSYNC-C] parent code {ParentUpCode} not found; sending include=true");
#endif
                            _ = await Client.SendData(true);
                            ServerUpCodes[i] = UpCode;
                            ServerUpCodes_Parent[i] = ParentUpCode;
                        }
                    }
                    else
                    {
                        _ = await Client.SendData(true);
                        ServerUpCodes[i] = UpCode;
                    }
                }
#if DEBUG
                if (IsPartOfTable)
                    Console.WriteLine($"[DBSYNC-C] metadata complete; remaining values={Len}");
#endif
                for (int i = 0; i < Len; i++)
                {
#if DEBUG
                    if (IsPartOfTable)
                        Console.WriteLine($"[DBSYNC-C] waiting for value {i}");
#endif
                    var Value = await Client.GetData<ValueType>();
#if DEBUG
                    if (IsPartOfTable)
                        Console.WriteLine($"[DBSYNC-C] received value {i}");
#endif
                    MakeingUpdate?.Invoke(Value);
                    var Key = Table.GetKey(Value);
                    _ = Table.UpdateOrInsert(Key, (c) =>
                    {
                        Table.MoveRelations?.Invoke(c, Value);
                        return Value;
                    });
                    if (IsPartOfTable)
                        Added(Key, ServerUpCodes[i], ServerUpCodes_Parent[i]);
                    else
                        Added(Key, ServerUpCodes[i]);
                    StartPos++;
                }
            }

            public async Task FindLastTrue()
            {
                var StartPos = this.StartPos;
                var EndPos = this.EndPos;
                var EndPosParameter = EndPos;
                var Update = Table.UpdateAble;
                if (StartPos == EndPos &&
                    Update.UpdateCodes[StartPos].UpdateCode !=
                        await GetUpdateCodeAtPos(StartPos))
                {
                    this.StartPos--;
                    return;
                }
                while (StartPos < EndPos &&
                       EndPos <= EndPosParameter)
                {
                    if (Update.UpdateCodes[EndPos].UpdateCode !=
                        await GetUpdateCodeAtPos(EndPos))
                        EndPos = (EndPos + StartPos) / 2;
                    else
                    {
                        var OldEnd = EndPos;
                        EndPos = (EndPos * 2) - StartPos;
                        StartPos = OldEnd;
                    }
                }
                this.StartPos = EndPos > EndPosParameter ? EndPosParameter : EndPos;
            }

            public void DeleteExtraItems(ulong UpdateCode)
            {
                while (Table.UpdateAble.UpdateCodes.Length > StartPos)
                {
                    UpdateAble<KeyType> MyUpCode = Table.UpdateAble.UpdateCodes[StartPos];
                    if (MyUpCode.UpdateCode < UpdateCode)
                    {
                        Table.UpdateAble.DeleteDontUpdate(MyUpCode.Key);
                        AddShouldDelete(MyUpCode.Key);
                    }
                    else
                        return;
                }
            }

            public void DeleteItemsFrom(int Pos)
            {
                while (Pos < Table.UpdateAble.UpdateCodes.Length)
                {
                    var MyUpCode = Table.UpdateAble.UpdateCodes[Pos];
                    Table.UpdateAble.DeleteDontUpdate(MyUpCode.Key);
                    AddShouldDelete(MyUpCode.Key);
                }
            }

            public async Task MakeUpdate(ulong ServerLastUpCode)
            {
                if (Table.UpdateAble.UpdateCode > ServerLastUpCode)
                {
                    // Reconcile the current local keys against the full server snapshot.
                    for (int i = 0; i < Table.UpdateAble.UpdateCodes.Length; i++)
                        AddShouldDelete(Table.UpdateAble.UpdateCodes[i].Key);

                    Table.UpdateAble.Clear();
                    StartPos = 0;
                    EndPos = -1;
                }
                while (StartPos <= EndPos)
                {
                    await FindLastTrue();
                    StartPos++;
                    if (StartPos >= ServerItemsCount)
                        break;
                    else
                    {
                        var NextUpCode = await GetUpdateCodeAtPos(StartPos);
                        DeleteExtraItems(NextUpCode);
                        if (StartPos >= Table.UpdateAble.UpdateCodes.Length)
                            break;
                        var MyUpCode = Table.UpdateAble.UpdateCodes[StartPos];
                        if (MyUpCode.UpdateCode > NextUpCode)
                            await UpdateFromPosToUpCode(StartPos, MyUpCode.UpdateCode);
                    }
                }
                if (StartPos < ServerItemsCount)
                    await UpdateFromPosToEnd(StartPos);
                else
                    DeleteItemsFrom(ServerItemsCount);

                if (IsPartOfTable)
                {
                    foreach (var Delete in ShouldDelete.ToArray())
                    {
                        if (await IsExistAtParent(Delete) ||
                            PartTable.Parent is PartOfTable<ValueType, KeyType>)
                            PartTable.Ignore(Delete);
                        else
                            PartTable.DeleteUnderlyingRecord(Delete);
                        Deleted?.Invoke(Delete);
                    }
                }
                else
                {
                    foreach (var Delete in ShouldDelete.ToArray())
                    {
                        Table.Delete(Delete);
                        Deleted?.Invoke(Delete);
                    }
                }

                Table.UpdateAble.UpdateCode.Save(ServerLastUpCode);

                if (IsPartOfTable)
                    PartTable.SaveToParent?.Invoke();
#if DEBUG_UpdateAble
                await Debuger();
#endif
            }
        }

        private static async Task<bool> I_GetUpdate<ValueType, KeyType>(
            this IAsyncOprations Client,
            Table<ValueType, KeyType> Table,
            Action<ValueType> MakeingUpdate,
            Action<KeyType> Deleted,
            bool IsPartOfTable)
            where KeyType : IComparable<KeyType>
        {
            if (Table.UpdateAble == null)
                throw new InvalidOperationException(
                    "GetUpdate requires update tracking to be enabled on the table.");

            if (IsPartOfTable &&
                ((PartOfTable<ValueType, KeyType>)Table).Parent.UpdateAble == null)
                throw new InvalidOperationException(
                    "GetUpdate on a PartOfTable also requires update tracking on its parent table.");

            var Result = false;

            _ = await Client.SendData(Table.UpdateAble.UpdateCode.Value);//1
            var LastUpdateCode = await Client.GetData<ulong>();//2
            if (Table.UpdateAble.UpdateCode.Value != LastUpdateCode)
            {
                var ServerItemsCount = await Client.GetData<int>();//3
                var Remote = new IRemoteUpdateReciver<ValueType, KeyType>(
                                    Client, Table, null, null, IsPartOfTable,
                                    ServerItemsCount, MakeingUpdate, Deleted);
                await Client.Remote(Remote,
                async (Remote) => await Remote.MakeUpdate(LastUpdateCode));
                Result = true;
            }
            return Result;
        }
    }
}