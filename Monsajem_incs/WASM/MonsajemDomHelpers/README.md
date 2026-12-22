# Monsajem DOM Helpers

## Purpose

MonsajemDomHelpers provides the JavaScript interop bridge used by the typed DOM wrappers in the WASM project. Its main entry point is the static js class in the WebAssembly.Browser.MonsajemDomHelpers namespace.

It stores the in-process JavaScript runtime and creates the browser Document wrapper. Other DOM classes use that runtime to get/set properties, invoke JavaScript methods, and subscribe to browser events.

## Initialize the bridge

The WASM host must provide an in-process JS runtime. Pass it to js.Start once during application startup:

    using Microsoft.JSInterop;
    using WebAssembly.Browser.MonsajemDomHelpers;

    public static class BrowserBridge
    {
        public static void Initialize(JSInProcessRuntime runtime)
        {
            js.Start(runtime);
        }
    }

Call Initialize only after the WebAssembly host has initialized its JavaScript runtime. The helper is not usable in a normal desktop console process or before Start has been called.

## Access the browser document

After initialization, use the static Document wrapper:

    using WebAssembly.Browser.DOM;
    using WebAssembly.Browser.MonsajemDomHelpers;

    HTMLDivElement panel = js.Document.GetElementById<HTMLDivElement>("main-panel");
    panel.TextContent = "Loaded from C#";

The DOM wrapper objects represent live JavaScript objects. They do not create an independent .NET copy of the page.

## Invoke JavaScript

The js helper also exposes low-level JavaScript evaluation and browser history functions. Use these only when the typed DOM wrappers do not provide the required operation.

    js.JsEval("console.log('WASM bridge ready')");

Avoid concatenating user-provided strings into JavaScript source. Prefer typed properties and methods; validate or safely encode dynamic values before passing them to JavaScript.

## Runtime details and limitations

- The bridge relies on JSInProcessRuntime and in-process calls. It is intended for compatible WebAssembly/browser hosting.
- js.Start creates the Document wrapper and initializes the internal JsInfo interop helpers.
- Calls that use JSInfo marshal values through temporary JavaScript-side references. Avoid assuming every .NET type can cross this boundary without serialization or conversion.
- Do not expose secrets through browser-side script, DOM state, or local storage.
- Browser APIs and event behavior vary by runtime. Test the target browsers/WebViews supported by the application.
