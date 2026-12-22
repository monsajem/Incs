# Edit partial templates

This folder contains partial HTML controls used by edit views, currently image and count-input fragments.

## How they are consumed

The resources are generated into nested Monsajem_Incs.Resources.Base.Partials.Edit wrapper classes. A view maker or page can create the wrapper, configure its DOM fields, and append its Main element to a form.

    var countInput =
        new Monsajem_Incs.Resources.Base.Partials.Edit.Input_Count_html();

    parentElement.AppendChild(countInput.Main);

The exact fields generated from each fragment depend on the IDs in its HTML. Inspect the generated Monsajem.cs class to find the available element references.

## Validation

These are presentation templates, not domain validators. Check numeric bounds, accepted image type/size, and permissions in application code before saving input.
