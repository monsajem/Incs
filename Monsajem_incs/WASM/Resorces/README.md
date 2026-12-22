# WASM resource generation

## Purpose

This directory contains the TextTemplating template Monsajem.tt and its generated C# file Monsajem.cs. The template invokes ResourcesMaker to scan the sibling Resorces directory and generate strongly typed C# wrapper classes for its file and directory structure.

The generated namespace is Monsajem_Incs.Resources.

## How generation works

The T4 template calls:

    new Monsajem_ResourcesMaker.ResourcesMaker()
        .MakeCs(new DirectoryInfo(
            Host.ResolvePath("") + "\\Resorces"));

Each directory becomes a nested C# resource namespace/class group. Each file becomes a generated wrapper type. Dots and hyphens in file names are replaced with underscores when the generated class name is created.

Examples used by the application code include:

    var button = new Monsajem_Incs.Resources.Base.Html.button_html();
    var modal = new Monsajem_Incs.Resources.Base.Partials.Modal_html();

The generated wrappers expose parsed DOM elements or text/style/script content according to the resource file type. A generated HTML resource can be used to obtain its Main element and insert it into the browser DOM.

## Add a resource

1. Add an HTML, CSS, or JavaScript file under Resorces.
2. Keep the filename valid for a generated C# identifier after dots/hyphens become underscores.
3. Re-run the Monsajem.tt custom tool in Visual Studio (or run the ResourcesMaker test tool).
4. Build the project so the generated Monsajem.cs matches the resource tree.
5. Use the generated wrapper class in the WASM application.

## Important

- Resorces is the exact folder spelling used by the project.
- Monsajem.cs is generated output; edit the .tt template or source resource files rather than editing the generated file by hand.
- Generation uses the ResourcesMaker library and AngleSharp parsing for HTML. Some assets are embedded as text and others are parsed into DOM wrapper objects.
- Ensure generated code is committed when required by the build environment; not every CI environment automatically runs Visual Studio's T4 custom tool.
