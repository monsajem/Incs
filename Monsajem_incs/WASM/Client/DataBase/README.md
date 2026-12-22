# Browser-side database construction

This folder contains the database construction hook used by the WASM client. TableMaker defines the abstraction used to create a Table<TValue,TKey> for a named table, and DataBase<UserType>.MakeDB assigns the provider-created table to a field/reference.

## Implement a table provider

    using Monsajem_Incs.Database.Base;
    using Monsajem_Incs.WasmClient;
    using System;

    public sealed class BrowserTableMaker : TableMaker
    {
        public override Table<TValue, TKey> MakeDB<TValue, TKey>(
            string name,
            Func<TValue, TKey> getKey)
        {
            throw new NotImplementedException(
                "Connect this factory to the chosen browser storage provider.");
        }
    }

The example shows the provider extension point. The repository does not supply a universal concrete TableMaker implementation in this file, so an application must provide the storage-specific implementation.

## Using MakeDB from a DataBase subclass

DataBase<UserType> exposes a protected MakeDB method. A derived database class can call it to initialize table fields through the configured TableMaker.

The concrete provider must return a compatible Table<TValue,TKey> and should define how data is persisted, how keys are indexed, and how the table is recovered after reload.

## Notes

- KeyType must implement IComparable<KeyType>.
- The Name should be stable across application versions if the provider uses it as a persistent table identifier.
- Browser storage APIs have quotas and browser-specific lifecycle behavior; handle quota failures and user-cleared storage.
- Do not store authentication secrets in IndexedDB or LocalStorage unless the security design explicitly accounts for access by page scripts.
