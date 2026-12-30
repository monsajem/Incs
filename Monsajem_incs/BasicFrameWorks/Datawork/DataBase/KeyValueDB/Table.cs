using Monsajem_Incs.Collection.Array.Base;
using Monsajem_Incs.Database.Base;
using Monsajem_Incs.Serialization;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Monsajem_Incs.Database.KeyValue.Base
{
    public class Table<ValueType, KeyType> :
        Monsajem_Incs.Database.Base.Table<ValueType, KeyType>,
        IDisposable
        where KeyType : IComparable<KeyType>
    {
        [Monsajem_Incs.Serialization.NonSerialized]
        private bool NeedToSave = true;

        [Monsajem_Incs.Serialization.NonSerialized]
        private bool IsDisposed;

        [Monsajem_Incs.Serialization.NonSerialized]
        private CancellationTokenSource SaveCancellation;

        [Monsajem_Incs.Serialization.NonSerialized]
        private Task SaveTask;

        private Action Save;

        public Table(
            Action<byte[]> SaveKeys,
            Func<byte[]> LoadKeys,
            Collection.IDictionary<KeyType, (ValueType Value, ulong UpdateCode)> Data,
            Func<ValueType, KeyType> GetKey, bool IsUpdateAble) :
            base(new DynamicArray<(ValueType, ulong)>(), new Register.MemoryRegister<ulong>(), GetKey, IsUpdateAble)
        {
            var OldData = LoadKeys();

            if (OldData != null)
            {
                var OldTable = OldData.Deserialize(this);
                KeysInfo.Keys = OldTable.KeysInfo.Keys;
            }

            var Ar = (DynamicArray<(ValueType Value, ulong UpdateCode)>)BasicActions.Items;

            Ar._GetItem = Pos => Data[KeysInfo.Keys[Pos]];

            Ar._SetItem = (Pos, Value) =>
            {
                var OldKey = KeysInfo.Keys[Pos];
                var NewKey = GetKey(Value.Value);
                if (OldKey.CompareTo(NewKey) != 0)
                {
                    _ = Data.Remove(OldKey);
                    Data.Add(NewKey, Value);
                }
                else
                    Data[OldKey] = Value;
            };

            Ar._DeleteByPosition = c =>
            {
                _ = Data.Remove(KeysInfo.Keys[c]);
                Ar.Length--;
            };

            Ar._insert = (Value, pos) =>
            {
                Data.Add(KeysInfo.Keys[pos], Value);
                Ar.Length++;
            };

            Ar.Length = KeysInfo.Keys.Length;

            Save = () => SaveKeys(this.Serialize());

            // All table mutations use lock(this). The periodic metadata save uses
            // the same lock, so it cannot serialize a half-applied mutation.
            Action MarkDirty = () =>
            {
                lock (this)
                {
                    if (!IsDisposed)
                        NeedToSave = true;
                }
            };

            Events.Inserted += info => MarkDirty();
            Events.Deleted += info => MarkDirty();
            KeyChanged += info => MarkDirty();
            Events.Updated += info => MarkDirty();

            SaveCancellation = new CancellationTokenSource();
            SaveTask = SavePeriodicallyAsync(SaveCancellation.Token);
        }

        private async Task SavePeriodicallyAsync(CancellationToken cancellationToken)
        {
            while (true)
            {
                await Task.Delay(1000, cancellationToken).ConfigureAwait(false);

                lock (this)
                {
                    if (IsDisposed)
                        return;

                    if (NeedToSave)
                    {
                        Save();
                        NeedToSave = false;
                    }
                }
            }
        }

        public void Dispose()
        {
            lock (this)
            {
                if (IsDisposed)
                    return;

                IsDisposed = true;
            }

            // Stop and join the background saver before the final synchronous save.
            SaveCancellation?.Cancel();

            try
            {
                SaveTask?.GetAwaiter().GetResult();
            }
            catch (OperationCanceledException)
            {
                // Expected when Dispose cancels the periodic delay.
            }
            catch
            {
                // A failed periodic save is retried by the final save below.
            }

            try
            {
                lock (this)
                {
                    Save();
                    NeedToSave = false;
                }
            }
            finally
            {
                SaveCancellation?.Dispose();
                System.GC.SuppressFinalize(this);
            }
        }
    }
}