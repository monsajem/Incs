# Database view extensions

## Purpose

This module connects the generic value-type view makers to Table<TValue,TKey>. It can create a list of records, display a single record, create an edit view, insert a record, and synchronize a table or relation subset through the configured remote service.

The API is in Monsajem_Incs.Views.Maker.Database.

## Register view and edit classes

    products.RegisterView(config =>
    {
        config.SetView<ProductView>();
        config.SetEdit<ProductEditView>();
    });

ProductView and ProductEditView are described in the parent Maker README. Register the view makers before calling MakeShowView, MakeEditView, MakeInsertView, or the Shower helpers.

## Generate a list or item element

    using Monsajem_Incs.Views.Maker.Database;

    HTMLElement list = products.MakeShowView(
        Query: null,
        OnUpdate: item => Console.WriteLine("Edit " + item.Key),
        OnDelete: item => Console.WriteLine("Delete " + item.Key));

    HTMLElement edit = products.MakeEditView(101);
    HTMLElement insert = products.MakeInsertView();

MakeShowView iterates values selected by the TableFinder selector. For PartOfTable it uses the parent table's name for lookup and the subset keys for records.

MakeEditView reads the current value by key, builds the edit form, and writes the edited value through TableFinder.Update. MakeInsertView inserts a new value through TableFinder.Insert. For a PartOfTable it uses the relation metadata to insert under the owning parent record.

## Synchronize a table from the WASM client

    await products.SyncUpdate();

SyncUpdate uses the WASM client's Remote helper and the table's TableName to request updates from the server. For a PartOfTable, it sends the owner table name, owner key, and relation name so the server can send the appropriate relation subset.

The server must implement the matching Remote protocol and the table/relation must be registered with TableFinder. This is not a generic HTTP API; it relies on the framework's NetworkService remote delegate protocol.

## Custom selection

SetSelector on RegisterViewes configures the selector function for list display. It receives the values and the optional query and returns the records to render. Use this to implement application-specific filtering; validate any query supplied from the URL or user input.
