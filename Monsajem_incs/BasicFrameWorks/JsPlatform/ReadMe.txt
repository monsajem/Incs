JavaScript Platform Bridge
==========================

Purpose
-------
This folder contains a small low-level bridge for dispatching JavaScript code from .NET code through two host-provided delegates.

Namespace: Monsajem_Incs.JsPlatform

The API
-------
JsRumtime.RunJs:
    Action<string>

The host assigns this callback to execute a JavaScript source string.

JsRumtime.ResultJs:
    Func<string, string>

The host assigns this callback to execute a JavaScript expression and return its result as a string.

RefJs:
    Represents a JavaScript reference identifier used to build a method invocation.
    InvokeMethod(method, args...) dispatches the generated call through RunJs.
    InvokeMethodResult(method, args...) dispatches through ResultJs and returns the host result.

Example host wiring
-------------------

    using Monsajem_Incs.JsPlatform;

    JsRumtime.RunJs = script =>
    {
        // Connect this to the application's JavaScript runtime.
        // For example, forward the script to the browser host.
    };

    JsRumtime.ResultJs = script =>
    {
        // Execute the expression through the host and return its result.
        return "";
    };

Example reference call
----------------------

    RefJs element = 5;
    RefJs argument = 10;

    element.InvokeMethod("setAttribute", argument);

The RefJs implicit conversions from int and byte place the numeric text into the generated JavaScript expression. In a real host, the values used as identifiers must correspond to valid JavaScript object/reference expressions.

Important limitations
---------------------
- This bridge does not initialize a JavaScript runtime by itself. The application must assign both delegates before using RefJs.
- The current RefJs class does not expose a public factory for acquiring arbitrary browser object references; integrate it with the application's own identifier convention.
- Method and argument strings are concatenated into JavaScript source. Never insert untrusted text into generated calls.
- This module is a low-level bridge. The richer WASM Browser DOM wrappers or HttpService JavaScript wrappers may be more appropriate for new applications.
