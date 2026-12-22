# Embedded resource tree

This directory contains the HTML/CSS/JavaScript resources consumed by the Monsajem WASM UI layer. Its structure is mirrored into generated nested C# resource classes by Monsajem.tt.

## Resource groups

- Base: common application UI templates and supporting resources.
- Base/Html: individual HTML element templates such as button, input, div, image, headings, and script.
- Base/Chat: chat window and sent/received message templates.
- Base/Partials: modal and reusable form/content fragments.
- Base/Preneeds: CSS/JavaScript dependencies and the base HTML shell.

## Use a generated template

After regenerating Monsajem.cs, use the generated type to create a DOM fragment:

    var button = new Monsajem_Incs.Resources.Base.Html.button_html();
    HTMLElement element = button.Main;

    parentElement.AppendChild(element);

The generated type and its exact DOM element members depend on the resource file. Inspect the generated Monsajem.cs declaration when a resource's wrapper shape is not obvious.

## Editing resources

Update the source HTML/CSS/JS file, then rerun the T4 generator. Do not edit Monsajem.cs by hand because it will be overwritten the next time resources are generated.

Avoid embedding secrets or untrusted user-controlled script in resources. Browser-side assets are visible to users.
