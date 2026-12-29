using System;
using System.Collections.Generic;
using System.Linq;
using static Monsajem_Incs.Database.Base.Runer;
using static System.Runtime.Serialization.FormatterServices;

namespace Monsajem_Incs.Database.Base
{
    public partial class PartOfTable<ValueType, KeyType>
    {
        public partial class TableExtras
        {
            public Action<KeyInfo> Ignoring;
            public Action<KeyInfo> Ignored;
        }

        public int Ignore(KeyType Key)
        {
            using (Run.UseBlock())
            {
                var Position = KeysInfo.Keys.BinarySearch(Key).Index;
                if (Position < 0)
                    return Position;

                var Keyinfo = new TableExtras.KeyInfo
                {
                    Key = Key,
                    Pos = Position
                };

                // Raise the pre-removal event only for an existing member.
                Extras.Ignoring?.Invoke(Keyinfo);
                KeysInfo.Keys.DeleteByPosition(Position);
                Extras.Ignored?.Invoke(Keyinfo);
                return Position;
            }
        }

        public void Ignore(Action<ValueType> ValueCreator)
        {
            var Value = (ValueType)GetUninitializedObject(typeof(ValueType));
            ValueCreator(Value);
            Ignore(Value);
        }

        public void Ignore(ValueType Value)
        {
            var Key = base.GetKey(Value);
            _ = Ignore(Key);
        }

        public void Ignore(Table<ValueType, KeyType> Values)
        {
            foreach (var Key in Values.KeysInfo.Keys.ToArray())
                _ = Ignore(Key);
        }

        public void Ignore(IEnumerable<ValueType> Values)
        {
            foreach (var Value in Values.ToArray())
                Ignore(Value);
        }
        public void Ignore(IEnumerable<KeyType> Keys)
        {
            foreach (var Key in Keys.ToArray())
                _ = Ignore(Key);
        }

        public void Ignore()
        {
            foreach (var Key in KeysInfo.Keys.ToArray())
                _ = Ignore(Key);
        }

        private Table<ValueType, KeyType> GetUnderlyingTable()
        {
            var Result = Parent ??
                throw new InvalidOperationException("PartOfTable has no parent table.");

            while (Result is PartOfTable<ValueType, KeyType> Part &&
                   Part.Parent != null)
                Result = Part.Parent;

            return Result;
        }

        /// <summary>
        /// Deletes the underlying record from the storage-owning table.
        /// Unlike Delete/Ignore, this operation removes the record itself.
        /// </summary>
        public void DeleteUnderlyingRecord(KeyType Key)
        {
            if (PositionOf(Key) < 0)
                throw new ArgumentOutOfRangeException(nameof(Key), Key,
                    "Key is not a member of this PartOfTable.");

            var Underlying = GetUnderlyingTable();
            if (Underlying.KeyPosition != 0)
                throw new NotSupportedException(
                    "Deleting an underlying record through a secondary-key PartOfTable is not supported. Use the primary-key table.");

            if (Underlying.IsExist(Key))
                Underlying.Delete(Key);
            else
                _ = Ignore(Key);
        }

        public void DeleteUnderlyingRecord(ValueType Value)
        {
            DeleteUnderlyingRecord(GetKey(Value));
        }

        /// <summary>
        /// Deletes every underlying record currently included in this view.
        /// </summary>
        public void DeleteUnderlyingRecord()
        {
            foreach (var Key in KeysInfo.Keys.ToArray())
                DeleteUnderlyingRecord(Key);
        }

        public void DeleteUnderlyingRecord(IEnumerable<KeyType> Keys)
        {
            foreach (var Key in Keys.ToArray())
                DeleteUnderlyingRecord(Key);
        }
    }
}
