# Shared base UI resources

The Base directory contains common HTML fragments and assets used by the WASM UI framework.

## Subdirectories

- Html: individual HTML element templates.
- Chat: chat box, sent message, and received message templates.
- Partials: modal and reusable partial UI structures, including edit fragments.
- Preneeds: CSS/JavaScript dependencies and the base HTML page shell.

The root of Base also contains shared markup such as permission-related UI.

## Generated C# access

The T4 resource generator mirrors this path under Monsajem_Incs.Resources.Base. For example, Base/Html/button.html becomes a generated class similar to Base.Html.button_html.

    var template = new Monsajem_Incs.Resources.Base.Html.button_html();
    parentElement.AppendChild(template.Main);

The generated wrappers depend on resource file type. Inspect Monsajem.cs if the resulting members differ from this simple HTML example.

## Maintenance

Edit the source resource files, regenerate Monsajem.cs with Monsajem.tt, and build the WASM project. Keep IDs referenced by the C# page code stable when changing HTML templates.
