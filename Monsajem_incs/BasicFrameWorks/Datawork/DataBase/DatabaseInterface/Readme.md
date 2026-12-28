# KeyValueDatabase table interface

## Purpose

The DatabaseInterface module defines the framework's generic key-value table model. A table stores values of one type and identifies each value by a key extracted from that value. The key type must implement IComparable<TKey>, because keys are kept in an ordered index for lookup and range-oriented operations.

The main type is Table<TValue,TKey> in the Monsajem_Incs.Database.Base namespace. The base constructor is internal; applications normally create a table through a storage implementation such as DirectoryTable<TValue,TKey>, or through a database-specific provider.

## Create and use a persistent table

This example uses the DirectoryTable provider from the sibling FileDatabase folder:

    using Monsajem_Incs.Database.DirectoryTable;
    using System;
    using System.IO;

    public class Product
    {
        public int Id;
        public string Name;
        public decimal Price;
    }

    public static class Example
    {
        public static void Run()
        {
            string storePath = @"C:\Data\Incs\Products";
            Directory.CreateDirectory(storePath);

            var products = new DirectoryTable<Product, int>(
                storePath,
                product => product.Id,
                IsUpdateAble: true);

            products.Insert(new Product
            {
                Id = 101,
                Name = "Keyboard",
                Price = 49.90m
            });

            Product loaded = products.GetItem(101).Value;
            Console.WriteLine(loaded.Name);

            products.Update(101, product =>
            {
                product.Price = 44.90m;
            });

            products.Delete(101);
        }
    }

Create the directory before constructing DirectoryTable: the current provider opens its data file beneath that directory during construction. The implementation currently builds file paths using a backslash, so this sample uses a Windows path.

## Core operations

| Operation | Purpose |
|---|---|
| Insert(value) | Add a value and index it by the key returned by GetKey |
| GetItem(key) | Retrieve a ValueInfo for a key |
| table[key] | Retrieve the same ValueInfo through the key indexer |
| GetPosition(key) | Find the position of a key in the ordered key index |
| Update(key, action) | Modify an existing value |
| Delete(key) | Remove a value by key |
| GetItems(keys) | Create a PartOfTable view over selected keys |
| GetElseItems(keys) | Create a PartOfTable view excluding selected keys |

GetItem returns ValueInfo rather than the raw value. The stored object is available through the Value property, and metadata such as its update code and position is also available.

## Events and extension points

Table exposes Events and SecurityEvents collections for observing or validating operations. They allow application code to participate in insert, update, delete, save, and loading flows. AutoFillRelations can be used to populate related data before an operation.

Use these hooks for validation, auditing, relation management, or application-level integration. Keep event handlers fast and avoid performing long-running network operations while a table operation is in progress.

## Key rules

- The key type must implement IComparable<TKey>.
- GetKey must return a stable key for each stored value.
- If an update changes a value's key, the table must be allowed to process the key change; the table implementation maintains the ordered key index through its update pipeline.
- Use the table's public methods rather than editing BasicActions or KeysInfo directly.
- Do not assume that a table instance is safe for unsynchronized concurrent mutation. The implementation locks individual operations, but application workflows spanning multiple operations may still need a higher-level lock or transaction strategy.

## Where to look next

- FileDatabase: persistent directory-backed storage.
- KeyValueDB: additional table/storage backends.
- Register: persistent register abstractions for metadata and supporting values.
- CDN: update-code-based distribution and synchronization.


## IQueryable

`Table<TValue, TKey>.AsQueryable()` provides an expression-backed
`IQueryable<Table<TValue, TKey>.ValueInfo>`, preserving the element type
already exposed by the table's `IEnumerable<ValueInfo>` contract.
`AsValueQueryable()` is the additive entry point for querying `TValue`
directly. The explicit indexed overload `AsQueryable(Expression<Func<TValue,
TKey>>)` also returns `IQueryable<TValue>`.

For direct value queries, use `AsValueQueryable()`. For primary-index range
seeking, use the explicit selector overload:

```csharp
var query = products
    .AsQueryable(product => product.Id)
    .Where(product => product.Id >= 100 && product.Id < 500);
```

The no-argument call `products.AsQueryable()` continues to expose
`ValueInfo`, just as the previous LINQ `AsQueryable` extension did. For
example, access the record through `item.Value`.

The selector supplied to this overload must exactly describe the table's
primary `GetKey` function. It is an explicit assertion because existing
constructors accept `Func<TValue, TKey>` and do not retain an expression tree.
The range optimizer is deliberately conservative: it only recognizes a
single-use query root, a direct instance-field selector, and predicates made
entirely of built-in equality/range comparisons joined by `&&`, with literal
bounds. Property selectors and nested member paths fall back to normal
enumeration because getters and intermediate dereferences may have observable
side effects or throw exceptions.
Captured variables, method calls, mixed predicates, and reused roots (such as
self-joins) use normal table enumeration to preserve query semantics.
Secondary-index tables created by `MakeKey` are rejected with
`NotSupportedException`: their sorted index positions are not mapped back
to the primary record positions in the shared `BasicActions.Items` array.
Primary tables and `PartOfTable` subsets whose ultimate parent is a primary table remain supported.

