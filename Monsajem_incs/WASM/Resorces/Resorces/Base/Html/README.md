# Reusable HTML element templates

This folder contains small HTML templates for common browser elements: div, image, link, button, headings, script, input, checkbox, file, text, telephone, and input-button.

## Use a generated element

After running the Monsajem.tt resource generator, each file is represented by a C# wrapper class in Monsajem_Incs.Resources.Base.Html.

    var button = new Monsajem_Incs.Resources.Base.Html.button_html();
    button.Main.TextContent = "Save";
    button.Main.OnClick += (sender, args) =>
    {
        // Handle the click.
    };

    parentElement.AppendChild(button.Main);

The example uses the generated Main DOM element. Specific template classes may expose additional named fields for IDs defined inside the HTML; inspect the generated class for its exact fields.

## Add a template

Add the HTML file to this folder, use a C#-identifier-compatible name, regenerate Monsajem.cs, and then use the generated wrapper. Keep element IDs consistent with the C# code that accesses them.

Treat HTML content as code. Do not interpolate untrusted strings directly into template markup without encoding.
