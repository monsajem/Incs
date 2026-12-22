# TableFinder runtime metadata

## Purpose

RuntimeInfo contains TableFinder, a process-level registry for tables that have a TableName. It lets framework components locate a table by its stable name and access generic operations through a non-generic TableInfo abstraction.

Table providers typically assign TableName during construction; the Table setter registers the table with TableFinder.

## Register and find a table

    using Monsajem_Incs.Database.Base;

    // Create the table using a storage provider that assigns a TableName.
    var products = new ArrayTable<Product, int>(
        product => product.Id,
        IsUpdateAble: true,
        Name: "Products");

    TableFinder.AddTable(products);

    var info = TableFinder.FindTable<Product, int>("Products");

    string keyText = info.ConvertKeyToString(101);
    object key = info.ConvertStringToKey(keyText);

ArrayTable's optional Name is assigned to TableName by its constructor. Providers that already register a table should not be added again: duplicate names cause TableFinder.AddTable to throw.

## Generic and non-generic access

- FindTable(name) returns the non-generic TableInfo.
- FindTable<TValue,TKey>(name) returns a typed TableInfo<TKey,TValue>.
- TableInfo provides conversion and generic operation hooks such as Insert, Update, Delete, SendUpdate, and GetUpdate.
- The typed metadata also supports selector delegates used by view-generation components.

The public base TableInfo.Table property is object-typed. Cast it to the expected Table<TValue,TKey> only when the runtime table type is known.

## Use cases

TableFinder is useful for application modules that address database tables by configuration or a logical name rather than by a strongly typed field reference. It is also used by the view-maker layer to create table-oriented UI.

## Limitations

- The registry is static process state, not a persistent catalogue.
- Table names must be unique within the current process.
- Finding a table by name does not prove that the returned table has the type expected by the caller.
- Register tables only after their provider has completed construction and assigned the intended name.
