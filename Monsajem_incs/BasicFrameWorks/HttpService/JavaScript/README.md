# HttpService JavaScript integration

## Purpose

The JavaScript folder provides C# wrappers that build JavaScript statements for execution in the browser as part of a Monsajem HttpService request. It includes variable declaration, values, DOM helpers, AJAX, browser storage, workers, and style wrappers.

The API is in the Monsajem_Incs.HttpService.JavaScript namespace. It generates script text; it does not execute JavaScript inside the .NET process.

## Access browser objects

    using Monsajem_Incs.HttpService.JavaScript;

    js.Alert("Hello from the server-generated page");

    var heading = js.Document.GetElementById("title");
    heading.textContent = js.Declare["Welcome"];

The JavaScript is written through the active HttpService response context. Use these wrappers while handling a request in the service's execution flow; they are not general browser APIs for a standalone console application.

## Declare variables and functions

Declare provides typed JavaScript wrapper values:

    var name = js.Declare.AsString;
    name.Set("Ada");

    var count = js.Declare.AsNumber;
    count.Set(3);

    var onClick = js.Declare[() =>
    {
        js.Alert("Button clicked");
    }];

A declared Runable_js can be attached to a DOM event:

    var button = js.Document.GetElementById("save");
    button.AddEventListener("click", onClick);

The wrapper constructs JavaScript statements and references. When the request is completed, HttpService sends the generated script to the browser.

## DOM and AJAX helpers

- js.Document exposes the current browser document.
- js.LocalStorage and js.SessionStorage expose browser storage wrappers.
- HtmlElement provides element properties, attributes, events, append/remove, and child navigation.
- js.Ajax provides request helpers.
- js.Alert emits a browser alert.
- js.If and js.While generate conditional and loop logic in the script stream.

Use these helpers to assemble page behavior without manually concatenating every JavaScript expression.

## Calling server-side actions

The library includes js.RunAtServer overloads that serialize delegates and post them to built-in HttpService endpoints.

These endpoints execute serialized delegates on the server. They are security-sensitive: do not expose them to arbitrary clients. Restrict access to trusted users and review the server-side Action routes described in the HttpService README before using this feature outside a private application.

## Limitations and guidance

- The wrappers emit JavaScript strings; type checking is limited to the C# wrapper API and cannot prove that the generated script is valid in every browser.
- Browser access requires the matching HttpService request context and response lifecycle.
- Validate values before embedding or evaluating dynamically supplied script content.
- Prefer the typed wrappers and DOM methods over raw Eval for normal application work.
