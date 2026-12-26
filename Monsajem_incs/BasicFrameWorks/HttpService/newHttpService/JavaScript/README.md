# newHttpService JavaScript API

This folder contains an isolated copy of the JavaScript wrapper layer used by the
original HttpService. Its namespace is:

    Monsajem_Incs.HttpService.NewHttpService.JavaScript

It owns an independent `js` script generator and independent value/DOM wrappers.
The original `Monsajem_Incs.HttpService.JavaScript` types and implementation are not
modified or used by the new service request context.

## Familiar syntax

    using NewHttp = Monsajem_Incs.HttpService.NewHttpService;
    using js = Monsajem_Incs.HttpService.NewHttpService.JavaScript.js;

    NewHttp.Request.Response(
        "<!doctype html><html><head></head><body></body></html>");

    js.Document.Append(js.Ajax.Get("/Files/HTMLPage.html"));

The `Ajax.Get` return type remains the new namespace's `String_js`, so it composes
directly with `Document.Append`. The old callback chain represented by
`onreadystatechange` is preserved.

## Transport

`XMLHttpRequest_js` is retained as a compatibility wrapper for the old Ajax
implementation, but it does not construct a browser XMLHttpRequest. It creates a
promise through `window.__newHttpService.call` or `callFormData`, copies the response
into its compatibility state object, and then invokes `onreadystatechange`.
Consequently the existing `Ajax.Get`, `Ajax.Post`, `Get(path, data)` and generic
`Post<T>` methods travel over the persistent WebSocket.

The browser bootstrap is placed early in the HTML document so generated scripts can
call `js.Ajax` before the socket is fully connected. The browser client's outgoing
queue holds those calls until the WebSocket opens.

The copied API also includes typed JavaScript values, declaration helpers, event
callbacks, DOM traversal and mutation, styles, storage, generated functions, workers,
form data, file inputs, and the previous `js.RunAtServer` patterns. Within
newHttpService, `Request.Fetch`, the value wrappers' implicit conversions, and file
input helpers use the new service's WebSocket continuation protocol.

Do not import the old and new JavaScript namespaces as two unaliased `js` types in
the same file. Use the alias shown above to select the new service implementation.
