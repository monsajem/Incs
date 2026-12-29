using System;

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

            var Result = new Table<ValueType, NewKeyType>(
                BasicActions, GetKey, new NewKeyType[0], BasicActions.Keys, IsUnique, false);

            // Build the index for records that already exist.
            foreach (var Item in BasicActions.Items)
            {
                var Key = GetKey(Item.Value);
                if (IsUnique && Result.KeysInfo.Keys.BinarySearch(Key).Index >= 0)
                    throw new InvalidOperationException(
                        $"The existing records contain duplicate secondary key '{Key}'.");
                _ = Result.KeysInfo.Keys.BinaryInsert(Key);
            }

            // The primary table runs every secondary index's security and
            // lifecycle handlers as part of its own insert/update/delete
            // transaction, keeping all key arrays synchronized.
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
