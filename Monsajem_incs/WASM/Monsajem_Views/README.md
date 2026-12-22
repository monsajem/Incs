# Monsajem Views

## Purpose

Monsajem_Views is the browser-side page, menu, database-view, and form-generation layer used by the WASM application. It is built on the Browser DOM wrappers and the resource templates under WASM/Resorces.

The main namespaces are Monsajem_Incs.Views, Monsajem_Incs.Views.Maker.ValueTypes, Monsajem_Incs.Views.Maker.Database, and Monsajem_Incs.Views.Shower.Database.

## Register and show pages

A page derives from Page, provides a unique Address, and builds its MainElement in Ready():

    using Monsajem_Incs.Views;
    using WebAssembly.Browser.DOM;
    using WebAssembly.Browser.MonsajemDomHelpers;
    using System.Threading.Tasks;

    public sealed class AboutPage : Page
    {
        public override string Address => "About";

        protected override Task Ready()
        {
            var heading = js.Document.CreateElement<HTMLHeadingElement>();
            heading.TextContent = "About this application";
            MainElement.AppendChild(heading);
            return Task.CompletedTask;
        }
    }

Register pages once after the main application element and JS runtime are ready:

    Page.SubmitPage(appMainElement, new AboutPage());

Navigate to the page:

    await new AboutPage().Show();

Address values must be unique. Page.SubmitPage also registers the built-in database show/insert/update pages the first time it is called.

## Pages with URL data

Derive from Page.HaveData when a page needs string parameters or a serialized object in its URL. Use Show(params string[] values) for escaped string parameters, or Show<T>(value) for a serialized value. In Ready(), read them with GetDataStringParameters() or GetData<T>().

    public sealed class ProductPage : Page.HaveData
    {
        public override string Address => "Product";

        public async override Task Ready()
        {
            var id = GetDataStringParameters()[0];
            // Use id to load the product and populate MainElement.
        }
    }

    await new ProductPage().Show("101");

The current Show(int) overload calls itself recursively; do not use that overload. Use Show<string> or Show(params string[]) for URL values. Treat URL data as untrusted input and validate it before using it as a database key.

## Database views

The database maker layer can generate item views and edit forms from simple view classes. Register a view type against a table, then use MakeShowView, MakeEditView, and MakeInsertView or the Shower helpers.

A view class needs a Main HTMLElement field. A show view can include Edit and Delete HTMLElement fields; matching field names from the data type are filled automatically when a string converter exists. An edit view needs Main and Done; fields matching editable data members are populated from and written back to the data object.

See the Maker and Shower guides for complete examples.

## Modal menus

Menu.Show(element, onBack) appends an element inside the embedded modal template and registers browser history handling so the close button and Back navigation close the modal.

## Current limitations

- Pages and database views require the initialized browser JavaScript bridge.
- Table view registration and automatic field mapping rely on reflection and matching field names; rename fields or view members together.
- Automatic conversion only applies to member types with a registered readable converter.
- Do not use page URLs as a trusted data channel. Validate keys and permissions on the server.
