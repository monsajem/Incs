# View helper elements

This folder contains the helper elements used by the Monsajem Views layer for HTML rendering, editing, and display. The source files are Edit.cs, Html.cs, and View.cs.

## Where they fit

These helpers are used by the value-type and database view makers to build a view from a .NET value and its matching view type. They are implementation components rather than a replacement for the Browser DOM element wrappers.

## Usage guidance

For ordinary record display or editing, prefer the higher-level APIs:

    table.RegisterView(config =>
    {
        config.SetView<ProductView>();
        config.SetEdit<ProductEditView>();
    });

    var list = table.MakeShowView();
    var form = table.MakeEditView(101);

The helper elements are used internally by the maker and should be customized only when the default value-to-DOM mapping is insufficient. Inspect Edit.cs, Html.cs, and View.cs for their specific members before depending on lower-level behavior.
