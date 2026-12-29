# PartOfTable<TValue,TKey>

## Purpose

PartOfTable is a view over a selected set of keys from a parent Table<TValue,TKey>. It shares the parent's values and key extraction logic while maintaining its own list of included keys.

Use it for filtered subsets, relation collections, partial synchronization, or workflows that should operate on a selected group of rows without copying the underlying records.

## Create a subset

    var selectedProducts = products.GetItems(new[] { 10, 20, 30 });

    Console.WriteLine(selectedProducts.Length);
    var first = selectedProducts[0].Value;

The supplied keys must already exist in the parent table. They are normalized into sorted order, and duplicates are rejected. A `PartOfTable` can also be created over a secondary index, but that index does not provide a unique record-position map; `IQueryable` materialization over a secondary-index view is therefore unsupported. Prefer the primary-key table for row-oriented operations. Use GetElseItems to create the complementary view excluding a supplied set of keys.

## Add or remove membership

    selectedProducts.Accept(40); // include key 40 in the view
    selectedProducts.Ignore(20); // remove key 20 from the view

Accept checks that the key is not already in the subset and that it exists in the parent. Ignore removes the key from the subset.

These operations change subset membership; they do not mean "delete the parent record". The inherited `Delete(key)` method on a `PartOfTable` also removes only that key from the view. To delete the underlying record itself, call `selectedProducts.DeleteUnderlyingRecord(key)` (or `DeleteUnderlyingRecord()` to delete every record currently in the view).

## Work with a subset

PartOfTable inherits the Table API, so it can be used for lookup, enumeration, and update-oriented work over the selected key set:

    foreach (var item in selectedProducts)
        Console.WriteLine(item.Value.Name);

    selectedProducts.Update(10, product =>
    {
        product.Price *= 0.9m;
    });

Updates are routed through the parent table's event pipeline. The parent table remains the source of the stored values.

## Synchronization and relations

PartOfTable has an Extras event collection for Accepting, Accepted, Ignoring, and Ignored notifications. Relation code uses these notifications to keep related tables aligned.

The KeyValueDatabase Network extensions can SendUpdate/GetUpdate a PartOfTable, allowing only the selected keys to participate in the update exchange.

## Notes

- A subset is not a copied database and does not own independent record storage.
- The parent table must remain available while the subset is in use.
- Use valid, unique keys. A key cannot be accepted twice.
- If the subset is being used as a relation, configure the corresponding relation descriptors and join them before modifying membership.
