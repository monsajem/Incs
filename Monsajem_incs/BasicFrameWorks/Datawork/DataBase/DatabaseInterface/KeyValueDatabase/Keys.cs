using System;
using System.Collections.Generic;

namespace Monsajem_Incs.Database.Base
{
    public partial class BasicActions<ValueType>
    {
        public int Keys = 1;
    }

    public partial class Table<ValueType, KeyType>
    {
        private Table<ValueType, NewKeyType> MakeSecondaryKey<NewKeyType>(
            Func<ValueType, NewKeyType> GetKey,
            bool IsUnique)
            where NewKeyType : IComparable<NewKeyType>
        {
            if (GetKey == null)
                throw new ArgumentNullException(nameof(GetKey));

            if (KeyPos != 0 || this is PartOfTable<ValueType, KeyType>)
                throw new NotSupportedException(
                    "Secondary indexes must be created from the primary table, not from another index or a PartOfTable.");

            var SecondaryKeyPosition = BasicActions.Keys;
            var Result = new Table<ValueType, NewKeyType>(
                BasicActions, GetKey, new NewKeyType[0], SecondaryKeyPosition, IsUnique, false);

            // Keep the secondary key and primary key together. Sorting by the
            // pair reproduces the old duplicate-key order (primary-key order),
            // while allowing a secondary lookup to reach the primary record
            // with one binary search instead of scanning every stored value.
            var EntryComparer = Comparer<
                (NewKeyType SecondaryKey, KeyType PrimaryKey)>.Create((Left, Right) =>
            {
                var Compare = Left.SecondaryKey.CompareTo(Right.SecondaryKey);
                return Compare != 0
                    ? Compare
                    : Left.PrimaryKey.CompareTo(Right.PrimaryKey);
            });
            var IndexEntries = new Collection.Array.BTreeBased.Array<
                (NewKeyType SecondaryKey, KeyType PrimaryKey)>
            {
                Comparer = EntryComparer
            };

            // The primary table's key array and item array are position-aligned.
            // Read the primary key directly instead of invoking GetKey a second time.
            for (int ItemPosition = 0; ItemPosition < BasicActions.Items.Length; ItemPosition++)
            {
                var Item = BasicActions.Items[ItemPosition];
                var SecondaryKey = GetKey(Item.Value);
                if (IsUnique && Result.KeysInfo.Keys.BinarySearch(SecondaryKey).Index >= 0)
                    throw new InvalidOperationException(
                        $"The existing records contain duplicate secondary key '{SecondaryKey}'.");

                var PrimaryKey = KeysInfo.Keys[ItemPosition];
                _ = IndexEntries.BinaryInsert((SecondaryKey, PrimaryKey));
            }

            // The pair index is already sorted by secondary key, so adjacent
            // entries are sufficient to validate uniqueness without building
            // a second temporary search index.
            if (IsUnique)
            {
                for (int i = 1; i < IndexEntries.Length; i++)
                {
                    if (IndexEntries[i - 1].SecondaryKey.CompareTo(
                        IndexEntries[i].SecondaryKey) == 0)
                        throw new InvalidOperationException(
                            $"The existing records contain duplicate secondary key '{IndexEntries[i].SecondaryKey}'.");
                }
            }

            // Both arrays must have exactly the same order. For duplicate
            // secondary keys, IndexEntries orders records by their primary key.
            var OrderedKeys = new NewKeyType[IndexEntries.Length];
            for (int i = 0; i < OrderedKeys.Length; i++)
                OrderedKeys[i] = IndexEntries[i].SecondaryKey;
            Result.KeysInfo.Keys =
                new Collection.Array.TreeBased.Array<NewKeyType>(OrderedKeys);

            // Resolve an index position through its primary key. The primary
            // key array and Items array share positions in the owning table.
            Result._GetSecondaryIndexItem = (Position) =>
            {
                var PrimaryKey = IndexEntries[Position].PrimaryKey;
                var PrimaryPosition = KeysInfo.Keys.BinarySearch(PrimaryKey).Index;
                if (PrimaryPosition < 0)
                    throw new InvalidOperationException(
                        $"Secondary index is out of sync: primary key '{PrimaryKey}' was not found.");
                return BasicActions.Items[PrimaryPosition];
            };

            Result.SecurityEvents.Inserting += (Info) =>
            {
                var MyInfo = Info.Info[SecondaryKeyPosition];
                var Entry = (
                    SecondaryKey: (NewKeyType)MyInfo.Key,
                    PrimaryKey: (KeyType)Info.Info[0].Key);
                var Place = IndexEntries.BinarySearch(Entry).Index;
                if (Place >= 0)
                    throw new InvalidOperationException(
                        "A secondary index entry for this primary key already exists.");
                MyInfo.Pos = ~Place;
            };

            Result.SecurityEvents.Deleting += (Info) =>
            {
                var MyInfo = Info.Info[SecondaryKeyPosition];
                var Entry = (
                    SecondaryKey: (NewKeyType)MyInfo.Key,
                    PrimaryKey: (KeyType)Info.Info[0].Key);
                var Place = IndexEntries.BinarySearch(Entry).Index;
                if (Place < 0)
                    throw new InvalidOperationException(
                        "Secondary index mapping is missing the record being deleted.");
                MyInfo.Pos = Place;
            };

            Result.SecurityEvents.Updating += (Info) =>
            {
                var MyInfo = Info.Info[SecondaryKeyPosition];
                var OldEntry = (
                    SecondaryKey: (NewKeyType)MyInfo.OldKey,
                    PrimaryKey: (KeyType)Info.Info[0].OldKey);
                var NewEntry = (
                    SecondaryKey: (NewKeyType)MyInfo.Key,
                    PrimaryKey: (KeyType)Info.Info[0].Key);

                var OldPlace = IndexEntries.BinarySearch(OldEntry).Index;
                if (OldPlace < 0)
                    throw new InvalidOperationException(
                        "Secondary index mapping is missing the record being updated.");

                var NewPlace = IndexEntries.BinarySearch(NewEntry).Index;
                if (NewPlace >= 0 && NewPlace != OldPlace)
                    throw new InvalidOperationException(
                        "Secondary index mapping already contains the updated record.");

                MyInfo.OldPos = OldPlace;
                MyInfo.Pos = NewPlace >= 0 ? NewPlace : ~NewPlace;
            };

            Result.Events.Inserted += (Info) =>
            {
                var MyInfo = Info.Info[SecondaryKeyPosition];
                var Entry = (
                    SecondaryKey: (NewKeyType)MyInfo.Key,
                    PrimaryKey: (KeyType)Info.Info[0].Key);
                IndexEntries.Insert(Entry, MyInfo.Pos);
            };

            Result.Events.Updated += (Info) =>
            {
                var MyInfo = Info.Info[SecondaryKeyPosition];
                var OldEntry = (
                    SecondaryKey: (NewKeyType)MyInfo.OldKey,
                    PrimaryKey: (KeyType)Info.Info[0].OldKey);
                var NewEntry = (
                    SecondaryKey: (NewKeyType)MyInfo.Key,
                    PrimaryKey: (KeyType)Info.Info[0].Key);

                if (EntryComparer.Compare(OldEntry, NewEntry) == 0)
                    return;

                var NewPlace = MyInfo.Pos;
                if (MyInfo.OldPos < NewPlace)
                    NewPlace--;

                IndexEntries.DeleteByPosition(MyInfo.OldPos);
                IndexEntries.Insert(NewEntry, NewPlace);
            };

            Result.Events.Deleted += (Info) =>
            {
                IndexEntries.DeleteByPosition(Info.Info[SecondaryKeyPosition].Pos);
            };

            // Subscribe only after attaching the mapping handlers above.
            // Events use multicast delegates, so registering the completed
            // invocation lists ensures inserts/updates/deletes keep IndexEntries
            // synchronized with the secondary key array.
            SecurityEvents.MakeKeys += Result.SecurityEvents.MakeKeys;
            SecurityEvents.Inserting += Result.SecurityEvents.Inserting;
            SecurityEvents.Updating += Result.SecurityEvents.Updating;
            SecurityEvents.Deleting += Result.SecurityEvents.Deleting;

            Events.Inserted += Result.Events.Inserted;
            Events.Updated += Result.Events.Updated;
            Events.Deleted += Result.Events.Deleted;
            Result.Events.loading += (Value) => Events.loading?.Invoke(Value);
            Result.Events.Saving += (Value) => Events.Saving?.Invoke(Value);

            Result.AutoFillRelations = (Value) => AutoFillRelations?.Invoke(Value);
            Result.MoveRelations = (OldValue, NewValue) =>
                MoveRelations?.Invoke(OldValue, NewValue);

            BasicActions.Keys += 1;
            return Result;
        }

        public Table<ValueType, NewKeyType> MakeKey<NewKeyType>(
            Func<ValueType, NewKeyType> GetKey)
            where NewKeyType : IComparable<NewKeyType>
        {
            return MakeSecondaryKey(GetKey, false);
        }

        public Table<ValueType, NewKeyType> MakeUniqueKey<NewKeyType>(
            Func<ValueType, NewKeyType> GetKey)
            where NewKeyType : IComparable<NewKeyType>
        {
            return MakeSecondaryKey(GetKey, true);
        }
    }
}
