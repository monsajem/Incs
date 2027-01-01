using Monsajem_Incs.Serialization;
using System;
using static Monsajem_Incs.Database.Base.Runer;
using static System.Runtime.Serialization.FormatterServices;

namespace Monsajem_Incs.Database.Base
{
    public partial class Events<ValueType>
    {
        public Action<ValueType> loading;
    }

    public partial class Table<ValueType, KeyType>
    {

        public class ValueInfo
        {
            public ValueType Value;
            public ulong UpdateCode;
            public int Pos;
            public KeyType Key;
            public Table<ValueType, KeyType> Parent;
            public static implicit operator ValueType(ValueInfo ValueInfo)
            {
                return ValueInfo.Value;
            }
        }

        public ValueInfo this[int Position]
        {
            get => GetItem(Position);
        }
        public ValueInfo this[KeyType Key]
        {
            get => GetItem(Key);
        }
        public ValueInfo this[ValueType Key]
        {
            get => GetItem(Key);
        }

        private ValueInfo GetItemCore(int Position, bool MakeCopy)
        {
            var Item = KeyPos == 0 ||
                       this is PartOfTable<ValueType, KeyType>
                ? BasicActions.Items[Position]
                : GetSecondaryIndexItem(Position);

            if (MakeCopy)
                Item = Item.Serialize().Deserialize(Item);
            Events.loading?.Invoke(Item.Value);

            return new ValueInfo()
            {
                Value = Item.Value,
                UpdateCode = Item.UpdateCode,
                Pos = Position,
                Key = KeysInfo.Keys[Position],
                Parent = this
            };
        }

        public ValueInfo GetItem(int Position, bool MakeCopy = false)
        {
            lock (this)
            {
                using (Run.UseBlock())
                    return GetItemCore(Position, MakeCopy);
            }
        }

        private (ValueType Value, ulong UpdateCode) GetSecondaryIndexItem(int Position)
        {
            if (_GetSecondaryIndexItem != null)
                return _GetSecondaryIndexItem(Position);

            var Key = KeysInfo.Keys[Position];
            var Occurrence = 0;

            for (int i = Position - 1; i >= 0; i--)
            {
                if (KeysInfo.Keys[i].CompareTo(Key) != 0)
                    break;
                Occurrence++;
            }

            for (int i = 0; i < BasicActions.Items.Length; i++)
            {
                var Item = BasicActions.Items[i];
                if (GetKey(Item.Value).CompareTo(Key) == 0)
                {
                    if (Occurrence == 0)
                        return Item;
                    Occurrence--;
                }
            }

            throw new InvalidOperationException(
                $"Secondary index is out of sync: no underlying record was found for key '{Key}'.");
        }

        internal ValueInfo GetItemAtKeyOccurrence(KeyType Key, int Occurrence)
        {
            lock (this)
            {
                using (Run.UseBlock())
                {
                    if (Occurrence < 0)
                        throw new ArgumentOutOfRangeException(nameof(Occurrence));

                    var FirstPosition = LowerBound(Key);
                    if (FirstPosition >= KeysInfo.Keys.Length ||
                        KeysInfo.Keys[FirstPosition].CompareTo(Key) != 0)
                        throw new ArgumentOutOfRangeException(nameof(Key), Key, "Key Not Exist");

                    if (Occurrence >= KeysInfo.Keys.Length - FirstPosition)
                        throw new ArgumentOutOfRangeException(
                            nameof(Occurrence), Occurrence, "There are fewer matching keys in the table.");

                    var Position = FirstPosition + Occurrence;
                    if (KeysInfo.Keys[Position].CompareTo(Key) != 0)
                        throw new ArgumentOutOfRangeException(
                            nameof(Occurrence), Occurrence, "There are fewer matching keys in the table.");

                    return GetItemCore(Position, MakeCopy: false);
                }
            }
        }

        public ValueInfo GetItem(KeyType Key, bool MakeCopy = false)
        {
            lock (this)
            {
                using (Run.UseBlock())
                {
                    var Position = KeysInfo.Keys.BinarySearch(Key).Index;
                    if (Position < 0)
                        throw new ArgumentOutOfRangeException("Key", Key, "Key Not Exist");

                    return GetItemCore(Position, MakeCopy);
                }
            }
        }

        public void GetItem(KeyType Key, Action<ValueInfo> Action)
        {
            var Value = GetItem(Key);
            Action(Value);
        }

        public ValueInfo GetEqualOrNextItem(KeyType Key)
        {
            var Position = PositionOfEqualOrAfter(Key);
            if (Position < 0)
                throw new ArgumentOutOfRangeException(nameof(Key), Key, "No equal or next item exists.");
            return GetItem(Position);
        }

        public ValueInfo GetEqualOrBeforeItem(KeyType Key)
        {
            var Position = PositionOfEqualOrBefore(Key);
            if (Position < 0)
                throw new ArgumentOutOfRangeException(nameof(Key), Key, "No equal or previous item exists.");
            return GetItem(Position);
        }

        public ValueInfo GetItem(ValueType Value)
        {
            return GetItem(GetKey(Value));
        }

        public ValueInfo GetItemOrDefaultItem(KeyType Key)
        {
            lock (this)
            {
                ValueInfo Result = null;

                var Position = KeysInfo.Keys.BinarySearch(Key).Index;
                Result = Position > -1 ? GetItem(Position) : null;

                return Result;
            }
        }

        public PartOfTable<ValueType, KeyType> GetItems(KeyType[] Keys)
        {
            return new PartOfTable<ValueType, KeyType>
                (Keys, this);
        }

        public PartOfTable<ValueType, KeyType> GetElseItems(KeyType[] Keys)
        {
            var NewKeys = KeysInfo.Keys.MakeSameNew();
            NewKeys.BinaryDelete(Keys);

            return new PartOfTable<ValueType, KeyType>
                (NewKeys.ToArray(), this);
        }

        public PartOfTable<ValueType, KeyType> GetElseItems(Table<ValueType, KeyType> Items)
        {
            return GetElseItems(Items.KeysInfo.Keys.ToArray());
        }

        public ValueType GetOrInserItem(ValueType Value)
        {
            lock (this)
            {
                ValueType Result = default;


                var Key = GetKey(Value);
                var Position = KeysInfo.Keys.BinarySearch(Key).Index;
                if (Position > -1)
                {
                    Result = GetItem(Position).Value;
                }
                else
                {
                    var InsertedPosition = Insert(Value);
                    Result = GetItem(InsertedPosition).Value;
                }

                return Result;
            }

        }

        public ValueInfo GetItem(Action<ValueType> ValueAction)
        {
            var Value = (ValueType)GetUninitializedObject(typeof(ValueType));
            ValueAction(Value);
            return GetItem(Value);
        }

        public ValueType GetOrInserItem(Action<ValueType> ValueAction)
        {
            var Value = (ValueType)GetUninitializedObject(typeof(ValueType));
            ValueAction(Value);
            return GetOrInserItem(Value);
        }
    }
}