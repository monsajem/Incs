# Base page prerequisites

This folder contains the shared Base.htm shell and CSS/JavaScript dependencies used when building browser UI pages. The current assets include w3.css, Bootstrap CSS, jQuery, bootstrap-notify, and custom text-input styles.

## Role in the UI

The resource-maker reads these assets as part of the resource tree and generates C# wrappers. The base page shell contains the MainElement host where application content is placed and a PreLoad section for style and script dependencies.

When a page uses Publish.ShowSuccessMessage / ShowDangerMessage, the relevant notification JavaScript must be loaded. Modal and view templates may rely on the shared CSS loaded by Base.htm.

## Maintenance

- Keep dependency versions aligned with the JS APIs used by the C# wrappers.
- Check browser console errors after updating jQuery or Bootstrap assets.
- Do not embed API keys or secrets in JavaScript/CSS files.
- If filenames or IDs change, regenerate Monsajem.cs and update the code that references them.
