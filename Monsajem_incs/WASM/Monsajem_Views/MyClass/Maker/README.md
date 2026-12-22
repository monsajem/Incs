# Database and value-type view makers

The Maker area contains two layers:

- ValueTypes: creates display and edit views for a .NET value type using a browser-side view class.
- Databases: applies those makers to Table<TValue,TKey> and wires the generated controls to table operations.

## Register a simple table view

For each data member you want to display, add a corresponding HTMLElement field to the view class with the same name. The view class must also expose a Main HTMLElement field:

    public class Product
    {
        public int Id;
        public string Name;
        public decimal Price;
    }

    public class ProductView
    {
        public HTMLDivElement Main;
        public HTMLSpanElement Id;
        public HTMLSpanElement Name;
        public HTMLSpanElement Price;
        public HTMLButtonElement Edit;
        public HTMLButtonElement Delete;
    }

Register the maker:

    products.RegisterView(config =>
    {
        config.SetView<ProductView>();
    });

The maker finds matching fields by name and fills their TextContent using ConvertorToString when a readable converter exists. Edit and Delete fields are optional; when present, their click handlers are registered to the callbacks supplied by the table-view helper.

## Register an edit form

An edit view uses input elements whose names match the fields to edit. It must include a Main element and a Done button:

    public class ProductEditView
    {
        public HTMLDivElement Main;
        public HTMLInputElement Name;
        public HTMLInputElement Price;
        public HTMLButtonElement Done;
    }

    products.RegisterView(config =>
    {
        config.SetView<ProductView>();
        config.SetEdit<ProductEditView>();
    });

The default edit mapper copies the old value, reads input values through ConvertorToString, and creates the edited value when Done is clicked. Custom FillView, FillValue, SetEdited, and related delegates are available through the SetView/SetEdit configuration objects for applications with custom layouts.

## Use generated views

The database extension methods in the Databases area include MakeShowView, MakeEditView, MakeInsertView, and SyncUpdate. The Shower helpers can display table lists and edit/insert pages using the generated templates.

## Requirements

- Run in the browser/WASM environment with DOM and JavaScript interop initialized.
- The view type must have a public parameterless constructor.
- The Main field is required and must contain an HTMLElement.
- View member names must match the corresponding value member names exactly.
- Only data types with a readable converter are filled automatically; register conversions for custom field types.
- Register one view configuration per table/value/view combination and test it before using it in production.
