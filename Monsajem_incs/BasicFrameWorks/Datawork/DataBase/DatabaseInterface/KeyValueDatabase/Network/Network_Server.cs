using Monsajem_Incs.Net.Base.Service;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Monsajem_Incs.Database.Base
{
    public static partial class Extentions
    {
        private class IRemoteUpdateSender<ValueType, KeyType>
            where KeyType : IComparable<KeyType>
        {
            protected IAsyncOprations Client;
            protected Table<ValueType, KeyType> Table;
            protected Table<ValueType, KeyType> ParentTable;
            protected UpdateAble<KeyType>[] UpdateCodes;
            protected Func<KeyType, Task<ValueType>> GetItem;
            protected bool IsPartOfTable;
            protected PartOfTable<ValueType, KeyType> PartTable;
            public IRemoteUpdateSender(
                IAsyncOprations Client,
                Table<ValueType, KeyType> Table,
                UpdateAble<KeyType>[] UpdateCodes,
                Func<KeyType, Task<ValueType>> GetItem,
                bool IsPartOfTable)
            {
                this.Client = Client;
                this.Table = Table;
                this.UpdateCodes = UpdateCodes;
                this.GetItem = GetItem;
                this.IsPartOfTable = IsPartOfTable;
                if (IsPartOfTable)
                {
                    PartTable = (PartOfTable<ValueType, KeyType>)Table;
                    ParentTable = PartTable.Parent;
                    if (ParentTable.UpdateAble == null)
                        throw new InvalidOperationException(
                            "PartOfTable synchronization requires update tracking on its parent table.");
                    Table.MoveRelations = ParentTable.MoveRelations;
                }

                GetUpdateCodeAtPos = async (c) => UpdateCodes[c].UpdateCode;
                IsExistAtParent = async (c) => ParentTable.IsExist(c);

                async Task SendUpdate(UpdateAble<KeyType>[] MyUpCodes)
                {
                    var IsPartOfTable = this.IsPartOfTable;
                    var len = MyUpCodes.Length;
#if DEBUG
                    if (IsPartOfTable)
                        Console.WriteLine($"[DBSYNC-S] SendUpdate starts, count={len}");
#endif
                    await Client.SendData(len);
#if DEBUG
                    if (IsPartOfTable)
                        Console.WriteLine("[DBSYNC-S] count sent");
#endif
                    for (int i = 0; i < len; i++)
                    {
                        var MyUpCode = MyUpCodes[i];
#if DEBUG
                        if (IsPartOfTable)
                            Console.WriteLine($"[DBSYNC-S] sending row {i}: key={MyUpCode.Key}, partCode={MyUpCode.UpdateCode}");
#endif
                        await Client.SendData(MyUpCode.UpdateCode);
                        if (IsPartOfTable)
                        {
                            var ParentUpdate = ParentTable.UpdateAble[MyUpCode.Key];
                            if (ParentUpdate == null)
                                throw new InvalidOperationException(
                                    $"Parent update tracking does not contain key '{MyUpCode.Key}'.");
#if DEBUG
                            Console.WriteLine($"[DBSYNC-S] sending row {i}: parentCode={ParentUpdate.UpdateCode}");
#endif
                            await Client.SendData(ParentUpdate.UpdateCode);
                        }
                    }
#if DEBUG
                    if (IsPartOfTable)
                        Console.WriteLine("[DBSYNC-S] metadata sent; reading include flags");
#endif
                    for (int i = 0; i < len; i++)
                    {
#if DEBUG
                        if (IsPartOfTable)
                            Console.WriteLine($"[DBSYNC-S] waiting include[{i}]");
#endif
                        var Include = await Client.GetData<bool>();
#if DEBUG
                        if (IsPartOfTable)
                            Console.WriteLine($"[DBSYNC-S] include[{i}]={Include}");
#endif
                        if (Include)
                            await Client.SendData(await GetItem(MyUpCodes[i].Key));
                    }
#if DEBUG
                    if (IsPartOfTable)
                        Console.WriteLine("[DBSYNC-S] SendUpdate completed");
#endif
                }

                UpdateFromPosToUpCode = async (Pos, ClientUpCode) =>
                {
                    var MyUpCodes = UpdateCodes.
                                    Skip(Pos).
                                    TakeWhile((c) => ClientUpCode >= c.UpdateCode).ToArray();
                    await SendUpdate(MyUpCodes);
                };
                UpdateFromPosToEnd = async (Pos) =>
                {
#if DEBUG
                    if (IsPartOfTable)
                        Console.WriteLine($"[DBSYNC-S] UpdateFromPosToEnd invoked at {Pos}");
#endif
                    var MyUpCodes = UpdateCodes.Skip(Pos).ToArray();
                    await SendUpdate(MyUpCodes);
#if DEBUG
                    if (IsPartOfTable)
                        Console.WriteLine("[DBSYNC-S] UpdateFromPosToEnd completed");
#endif
                };

#if DEBUG_UpdateAble
                Debuger = async () =>
                {
                    await Client.SendData(Table.UpdateAble.UpdateCodes);//1
                    await Client.SendData(Table.KeysInfo.Keys.ToArray());//2
                };
#endif
            }

            [Remotable]
            protected Func<int, Task<ulong>> GetUpdateCodeAtPos;
            [Remotable]
            protected Func<KeyType, Task<bool>> IsExistAtParent;

            [Syncable]
            protected Func<int, ulong, Task> UpdateFromPosToUpCode;
            [Syncable]
            protected Func<int, Task> UpdateFromPosToEnd;

#if DEBUG_UpdateAble
            [Syncable]
            protected Func<Task> Debuger;
#endif

        }

        private static async Task I_SendUpdate<ValueType, KeyType>
                   (this IAsyncOprations Client,
                    Table<ValueType, KeyType> Table,
                    UpdateAble<KeyType>[] UpdateCodes,
                    Func<KeyType, Task<ValueType>> GetItem,
                    bool IsPartOfTable)
                   where KeyType : IComparable<KeyType>
        {
            if (Table.UpdateAble == null)
                throw new InvalidOperationException(
                    "SendUpdate requires update tracking to be enabled on the table.");

            var LastUpdateCode = await Client.GetData<ulong>();//1
            _ = await Client.SendData(Table.UpdateAble.UpdateCode.Value);//2
            if (Table.UpdateAble.UpdateCode < LastUpdateCode)
                LastUpdateCode = 0;
            if (Table.UpdateAble.UpdateCode != LastUpdateCode)
            {
                _ = await Client.SendData(Table.UpdateAble.UpdateCodes.Length);//3
                var Remote = new IRemoteUpdateSender<ValueType, KeyType>(
                                    Client, Table, UpdateCodes, GetItem, IsPartOfTable);
                await Client.Remote(Remote);
            }
        }
    }
}
