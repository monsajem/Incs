# Browser integration

## Purpose

Browser contains the browser-facing entry point for the WebAssembly DOM bindings. The DOM subfolder provides C# representations of browser objects, HTML elements, events, storage, files, and related Web APIs.

The types are in the WebAssembly.Browser.DOM namespace. The helper runtime in MonsajemDomHelpers connects these wrappers to the JavaScript runtime.

## Initialize the JavaScript bridge

    using Microsoft.JSInterop;
    using WebAssembly.Browser.MonsajemDomHelpers;

    public static class BrowserStartup
    {
        public static void Start(JSInProcessRuntime runtime)
        {
            js.Start(runtime);
        }
    }

Call this after the WebAssembly host has provided its in-process JavaScript runtime. The helper stores the runtime and prepares browser document/window references.

## DOM wrappers

The DOM layer groups types for:

- Document, Window, Node, Element, and common HTML elements.
- DOM events such as keyboard, mouse, pointer, drag, clipboard, and focus.
- File APIs such as Blob, File, FileList, and FileReader.
- Enumerations for browser input, drawing, scrolling, and visibility options.

Use these wrappers when browser-side interop should be expressed through typed C# objects rather than string-based JavaScript calls.

## Important notes

- These APIs require a browser WebAssembly environment and a configured JS runtime.
- Browser DOM objects are live JavaScript objects; their lifetime and validity depend on the page and DOM.
- Do not assume APIs available in Chromium are also available in every browser or WebView.
- Keep JS interop calls on the intended browser thread and validate data crossing the JS boundary.
