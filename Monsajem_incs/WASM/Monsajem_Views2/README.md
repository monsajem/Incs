# Monsajem Views 2

A smaller, task-oriented view layer for Monsajem WASM applications.

This implementation lives beside the original `Monsajem_Views` and does not change it.
Its namespace is `Monsajem_Incs.Views2`.

## Design goals

- No separate display/edit HTML classes are needed for ordinary CRUD screens.
- No reflection-based field-name convention: fields are declared explicitly with expressions.
- One fluent configuration creates the list, search box, add form, edit form and delete confirmation.
- Named pages can be registered in a small in-memory host; modal content uses a simple `Menu.Show(...)` helper.
- It works directly with Monsajem `Table<ValueType, KeyType>`, including a `PartOfTable` instance.
- All persistence operations stay in the Monsajem table; this layer only creates browser UI.
- URL routing and permissions remain the responsibility of the application/server.

## Minimal example

Assume a registered Monsajem table named `products` and a model:

    public sealed class Product
    {
        public int Id;
        public string Name;
        public decimal Price;
    }

Build and mount its UI:

    using System;
    using Monsajem_Incs.Views2;

    var host = new ViewHost(appMainElement);

    var productView = products
        .MakeSimpleView()
        .Title("کالاها")
        .Field("نام کالا", p => p.Name)
        .Field("قیمت", p => p.Price)
        .Search((p, query) =>
            p.Name != null &&
            p.Name.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)
        .Render();

    host.Show(productView);

The view has an automatic default search over configured fields when `Search(...)` is omitted. Basic styling and responsive layout are included; no extra CSS file is required.

## Named pages and modal content

The host can also manage named pages with in-memory back/forward history:

    host.Register("Products", () => products
            .MakeSimpleView()
            .Title("کالاها")
            .Field("نام کالا", p => p.Name)
            .Field("قیمت", p => p.Price)
            .Render())
        .Register("Settings", () => BuildSettingsView());

    host.Navigate("Products");
    host.Navigate("Settings");
    host.Back();

Open a modal without creating a separate page:

    var menu = Menu.Show(BuildSettingsView(), title: "تنظیمات");
    // Later:
    menu.Close();

This host history is intentionally in-memory only. It does not modify browser URLs or replace the application's `NavigationManager` route handling.

## Relation / PartOfTable

Pass the relation table itself, not a copied list:

    var detailView = order.Items
        .MakeSimpleView()
        .Title("اقلام سفارش")
        .Field("شرح", x => x.Name)
        .Field("تعداد", x => x.Count)
        .Render();

    host.Show(detailView);

Insertion and editing are executed against that `PartOfTable` instance. By default, the delete button calls `Ignore(key)`, so it removes the item from the relation/subset without deleting the parent record. This is intentional: `PartOfTable` is a view over the parent table, not a separately owned collection.

Only when you explicitly call `.DeleteUnderlyingRecord()` will the delete button remove the record from the parent table. Use that option carefully. The view does not create duplicate collections or keep a second copy of the records.

## Supported field mapping

`Field(label, x => x.Member)` maps one public, directly accessible field or property to:
- the display card,
- the add form,
- the edit form,
- automatic text search.

The member must be writable and its type must have a readable converter registered with `ConvertorToString`. For unsupported/custom types, register a Monsajem converter before building the view, or build a dedicated custom form outside this convenience API.

## Important boundaries

- Call this from the browser after the DOM bridge is initialized.
- The table must already be initialized and registered in the normal Monsajem database setup.
- This is UI convenience, not authorization. The server must check permissions for every insert, update and delete.
- Do not place secrets or trusted authorization data in client-side URLs.
- The DOM wrappers and the target WASM application should be built together; this repository currently targets .NET 8.

## What changed from the original design

The original maker relied on convention-based matching between data members and separate view-class members named `Main`, `Done`, `Edit`, and `Delete`. This version replaces that workflow with a fluent, explicit declaration and one generated CRUD surface. It deliberately does not duplicate Monsajem's database, table, relation, or synchronization implementation.
