# HTML element view extensions

This folder contains small extensions that help build a value-type view using the library's lightweight Html, View, and Edit helper wrappers.

The current extension methods are AppendChild and ReplaceChilds. They pass three wrapper instances (Html, View, Edit) whose Main member points to the supplied parent HTMLElement.

## Example

    using Monsajem_Incs.Views.Extentions;

    container.AppendChild(parts =>
    {
        // parts.Html.Main, parts.View.Main, and parts.Edit.Main
        // all refer to the supplied container.
        // Add markup or compose the appropriate helper in this callback.
    });

ReplaceChilds uses the same callback shape, but its name currently does not imply that it clears existing children; inspect the helper implementations before relying on replacement behavior.

This is a low-level composition helper, not a full template engine. Use the higher-level Maker APIs when creating views for records or database tables.
