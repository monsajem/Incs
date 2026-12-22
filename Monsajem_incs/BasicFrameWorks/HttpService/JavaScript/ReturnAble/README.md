# JavaScript returnable values

## Purpose

ReturnAble contains wrappers for values and expressions that are represented in generated JavaScript. These types let the C# API describe JavaScript strings, numbers, booleans, arrays, references, and callable expressions without executing them in the .NET runtime.

The wrappers are in Monsajem_Incs.HttpService.JavaScript.

## Example

    using Monsajem_Incs.HttpService.JavaScript;

    String_js message = js.Declare["Hello"];
    Number_js total = js.Declare[40];

    // Compose a JavaScript-side expression.
    Number_js answer = total + js.Declare[2];

    js.Alert(message);

The result is a JavaScript expression/reference, not a C# string or number returned from a browser evaluation. The generated script is sent through the active HttpService response.

## When to use these wrappers

Use String_js, Number_js, Bool_js, Array_js<T>, Ref_js, and Runable_js when composing JavaScript code through the library's typed C# surface.

Use a normal C# primitive when the value should be calculated on the server. Use a JavaScript wrapper when the expression should be evaluated by the browser.

## Notes

- These types represent script expressions; do not treat them as immediate browser values.
- Validate data before interpolating or evaluating script text.
- The actual generated JavaScript should be tested in the browsers your application supports.
