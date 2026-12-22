# Browser DOM bindings

## Purpose

This folder contains C# wrappers for browser DOM objects and common HTML element types. The subfolders separate enumerations, event objects, and file APIs.

The types are in WebAssembly.Browser.DOM. The wrappers represent JavaScript objects rather than independent server-side models.

## Main object groups

- DOM core: Document, Node, Element, EventTarget, Window, Location, History, and browser storage types.
- HTML elements: input, button, form, image, table, canvas, and other HTML element wrappers.
- Enums: browser input types, drawing options, visibility state, directions, and related values.
- Events: keyboard, mouse, pointer, drag, focus, clipboard, UI, and wheel events.
- File: Blob, File, FileList, and FileReader wrappers.

## Typical use

The DOM types are generally obtained from a browser document or another DOM object rather than constructed as ordinary C# data:

    using WebAssembly.Browser.DOM;

    // Obtain the current browser document through the initialized
    // MonsajemDomHelpers bridge, then query or create DOM elements.
    // See Browser/README.md for runtime initialization.

The bridge initialization is host-specific, so this README does not invent a standalone Document constructor or a desktop example.

## Usage guidance

- Initialize the runtime before accessing the bridge.
- Check browser support for APIs such as IndexedDB, FileReader, canvas, and particular HTML elements.
- Treat values received from DOM events and form fields as untrusted input.
- Avoid retaining DOM references after the underlying element has been removed or the page has navigated.
