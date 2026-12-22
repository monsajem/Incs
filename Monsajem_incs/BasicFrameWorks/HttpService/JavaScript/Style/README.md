# JavaScript style helpers

## Purpose

The Style folder contains wrappers for styling values and display properties on browser elements. The parent JavaScript API exposes a Style factory and HtmlElement exposes a Style property for working with an element's style.

## Example

    using Monsajem_Incs.HttpService.JavaScript;

    var panel = js.Document.GetElementById("panel");

    // Use the Style wrapper for CSS-related values.
    panel.Style.Display.Set("block");

The exact available style members are defined in Style.cs and Dispaly_js.cs. Check those files for property names and supported value wrappers before depending on a particular CSS property.

## Guidance

Style operations generate JavaScript to run in the current browser request context. They do not update a server-side CSS object. Validate dynamic style values and avoid inserting untrusted strings into generated scripts.
