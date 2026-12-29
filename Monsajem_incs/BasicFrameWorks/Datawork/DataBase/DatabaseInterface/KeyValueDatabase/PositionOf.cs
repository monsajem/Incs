namespace Monsajem_Incs.Database.Base
{
    public partial class Table<ValueType, KeyType>
    {
        public int PositionOf(ValueType Value)
        {
            AutoFillRelations?.Invoke(Value);
            return PositionOf(GetKey(Value));
        }

        public int PositionOf(KeyType Key)
        {
            lock (this)
            {
                return KeysInfo.Keys.BinarySearch(Key).Index;
            }
        }

        // Returns the first key whose value is >= Key, or -1 when no such
        // element exists.
        public int PositionOfEqualOrAfter(KeyType Key)
        {
            lock (this)
            {
                var Position = KeysInfo.Keys.BinarySearch(Key).Index;
                if (Position < 0)
                    Position = ~Position;
                else
                    while (Position > 0 &&
                           KeysInfo.Keys[Position - 1].CompareTo(Key) == 0)
                        Position--;

                return Position < KeysInfo.Keys.Length ? Position : -1;
            }
        }

        // Returns the first key strictly greater than Key, or -1 when the
        // key is already the last element or lies beyond the end.
        public int PositionOfAfter(KeyType Key)
        {
            lock (this)
            {
                var Position = KeysInfo.Keys.BinarySearch(Key).Index;
                if (Position < 0)
                    Position = ~Position;
                else
                {
                    while (Position < KeysInfo.Keys.Length &&
                           KeysInfo.Keys[Position].CompareTo(Key) == 0)
                        Position++;
                }

                return Position < KeysInfo.Keys.Length ? Position : -1;
            }
        }

        // Returns the last key whose value is <= Key, or -1 when no such
        // element exists.
        public int PositionOfEqualOrBefore(KeyType Key)
        {
            lock (this)
            {
                var Position = KeysInfo.Keys.BinarySearch(Key).Index;
                if (Position < 0)
                {
                    Position = ~Position;
                    return Position > 0 ? Position - 1 : -1;
                }

                while (Position + 1 < KeysInfo.Keys.Length &&
                       KeysInfo.Keys[Position + 1].CompareTo(Key) == 0)
                    Position++;

                return Position;
            }
        }

        public bool IsExist(ValueType Value) => PositionOf(Value) > -1;
        public bool IsExist(KeyType Key) => PositionOf(Key) > -1;

        public int Length { get => KeysInfo.Keys.Length; }
    }
}
