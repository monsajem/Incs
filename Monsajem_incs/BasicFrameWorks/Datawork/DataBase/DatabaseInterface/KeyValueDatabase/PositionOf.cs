using System;
namespace Monsajem_Incs.Database.Base
{
    public partial class Table<ValueType, KeyType>
    {
        private int LowerBound(KeyType Key)
        {
            var Low = 0;
            var High = KeysInfo.Keys.Length;

            while (Low < High)
            {
                var Middle = Low + ((High - Low) >> 1);
                if (KeysInfo.Keys[Middle].CompareTo(Key) < 0)
                    Low = Middle + 1;
                else
                    High = Middle;
            }

            return Low;
        }

        private int UpperBound(KeyType Key)
        {
            var Low = 0;
            var High = KeysInfo.Keys.Length;

            while (Low < High)
            {
                var Middle = Low + ((High - Low) >> 1);
                if (KeysInfo.Keys[Middle].CompareTo(Key) <= 0)
                    Low = Middle + 1;
                else
                    High = Middle;
            }

            return Low;
        }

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

        // Returns the exact key position, preserving the throwing behavior
        // used by update tracking and existing callers.
        public int GetPosition(KeyType Key)
        {
            var Position = PositionOf(Key);
            return Position > -1
                ? Position
                : throw new ArgumentOutOfRangeException("Key", Key, "Key Not Exist");
        }

        // Returns the first key whose value is >= Key, or -1 when none exists.
        public int PositionOfEqualOrAfter(KeyType Key)
        {
            lock (this)
            {
                var Position = LowerBound(Key);
                return Position < KeysInfo.Keys.Length ? Position : -1;
            }
        }

        // Returns the first key whose value is > Key, or -1 when none exists.
        public int PositionOfAfter(KeyType Key)
        {
            lock (this)
            {
                var Position = UpperBound(Key);
                return Position < KeysInfo.Keys.Length ? Position : -1;
            }
        }

        // Returns the last key whose value is <= Key, or -1 when none exists.
        public int PositionOfEqualOrBefore(KeyType Key)
        {
            lock (this)
                return UpperBound(Key) - 1;
        }

        public bool IsExist(ValueType Value) => PositionOf(Value) > -1;
        public bool IsExist(KeyType Key) => PositionOf(Key) > -1;

        public int Length { get => KeysInfo.Keys.Length; }
    }
}
