# Browser File APIs

## Purpose

This folder contains C# wrappers for the browser File API: Blob, File, FileList, and FileReader. These APIs let a WebAssembly application read files selected by the user without direct access to the user's filesystem.

## Read a selected file as text

The FileReader wrapper exposes events such as OnLoad, OnError, OnProgress, OnAbort, and OnLoadEnd. A typical browser workflow is:

    using WebAssembly.Browser.DOM;
    using WebAssembly.Browser.MonsajemDomHelpers;

    var input = js.Document.GetElementById<HTMLInputElement>("upload");
    input.OnChange += (sender, args) =>
    {
        if (input.Files.Length == 0)
            return;

        var reader = new FileReader();
        reader.OnLoad += (s, e) =>
        {
            // The browser has completed the read.
            // Read the result through the FileReader result wrapper.
        };
        reader.OnError += (s, e) =>
        {
            // Report the browser read failure.
        };

        reader.ReadAsText(input.Files[0]);
    };

The exact type returned by the browser for Result depends on the selected read method. ReadAsText returns text, ReadAsDataURL returns a data URL, and ReadAsArrayBuffer returns binary data.

## Read as a data URL or binary data

    var reader = new FileReader();
    reader.OnLoad += (sender, args) =>
    {
        // Access reader.Result after the load event.
    };

    reader.ReadAsDataURL(file);
    // Or:
    // reader.ReadAsArrayBuffer(file);

Use ReadAsDataURL when an image preview needs a data URL. Use ReadAsArrayBuffer when the application needs raw file bytes. Call Abort() to cancel an active read.

## File and Blob model

- Blob represents immutable raw binary data.
- File extends Blob with name and last-modified metadata.
- FileList is the collection of files selected by an input element.
- FileReader reads a Blob/File asynchronously and reports progress through events.

## Security and practical considerations

- A browser can only read files explicitly provided by the user through supported browser APIs; this library does not grant arbitrary local filesystem access.
- Validate file name, size, MIME type, and actual content on the server. Client-provided file metadata can be forged.
- Set application-specific size limits before reading large files into memory.
- Do not trust a file extension or MIME type as proof that the content is safe.
- The helper requires an initialized WASM DOM bridge and a browser that implements the relevant File APIs.
