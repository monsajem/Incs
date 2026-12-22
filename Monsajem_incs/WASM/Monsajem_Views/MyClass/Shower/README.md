# Database page and navigation helpers

## Purpose

Shower provides page-level navigation helpers for displaying database table lists, inserting records, and editing one record. It uses the Maker/Databases extensions and Page routing infrastructure.

The extension methods are in Monsajem_Incs.Views.Shower.Database.Shower.

## Show a table

    using Monsajem_Incs.Views.Shower.Database;

    products.ShowItems();
    products.ShowItems(Query: "keyboard");

The list page obtains TableInfo from TableFinder and calls MakeShowViewForItems. The optional query is passed to the configured SelectorItems function.

## Navigate to insert or edit

    products.ShowInsert();
    products.ShowUpdate(101);

For a subset, ShowInsert navigates to the relation-specific insertion page using the holder table name, relation name, and owner key. ShowUpdate resolves a subset to its parent table before navigating.

## Get a page URL

    string url = products.ProvideUri();

This returns the route URL for displaying the table. Use it when creating links within the WASM application.

## Requirements and notes

- Call Page.SubmitPage with the application's main element to register the built-in database pages.
- Register the table and view/edit makers before using the helpers.
- The table must have a TableName and be registered in TableFinder.
- The database pages rely on browser navigation and DOM initialization.
- URL query/record values are user-controlled input; validate the user and permission to view, add, update, or delete each record.
