# WASM browser and client framework

## Purpose

This folder contains the framework's browser/WebAssembly integration. It provides DOM bindings and JavaScript interop, client-side networking, resource templates, view/page infrastructure, and a WebService client.

The project is intended for compatible browser/WebAssembly applications. It is not a general-purpose replacement for server-side ASP.NET APIs.

## Main modules

| Folder | Responsibility |
|---|---|
| Browser | DOM bindings and browser object wrappers |
| Client | Client-side network, database, publishing, and control helpers |
| MonsajemDomHelpers | JavaScript interop helpers and browser-side object access |
| Monsajem_Views | Page, menu, view maker, and display helpers |
| Resorces | Embedded HTML/CSS/JavaScript resources and resource template |
| WebService | WebSocket-backed client using the framework NetworkService protocol |

## Initialize browser interop

The MonsajemDomHelpers.js helper expects the in-process JavaScript runtime. Initialize it from the browser application's startup code:

    using Microsoft.JSInterop;
    using WebAssembly.Browser.MonsajemDomHelpers;

    public static class BrowserInterop
    {
        public static void Initialize(JSInProcessRuntime runtime)
        {
            js.Start(runtime);
        }
    }

The runtime must be supplied by the actual WebAssembly host. Do not call this from an ordinary desktop or server process.

## Connect to a remote service

The WASM client Network helper uses the shared typed NetworkService protocol:

    using Monsajem_Incs.WasmClient;
    using System.Threading.Tasks;

    public static async Task LoadData()
    {
        Network.Service_IpAddress = "127.0.0.1";
        Network.Service_Port = 5050;

        await Network.Connect(async operations =>
        {
            await operations.SendData("get-version");
            string version = await operations.GetData<string>();
        });
    }

The current Network.Connect implementation checks and uses the static Service_IpAddress and Service_Port fields. The overload parameters named Port and Ip are currently not used to select the destination, so configure the static fields before connecting.

## Page and view layer

Monsajem_Views contains the Page and Menu abstractions. A page derives from Monsajem_Incs.Views.Page, supplies an Address, and implements Ready() to build its content. Register pages with Page.SubmitPage and navigate with Show().

The exact lifecycle and data-in-URL helpers are described in the Monsajem_Views README.

## Browser storage and DOM

Use the Browser/DOM and MonsajemDomHelpers modules for browser objects, event handling, DOM elements, file APIs, and JavaScript interop. Use the client-side database helpers only within a browser/WebAssembly runtime that exposes the required browser storage APIs.

## Environment and security notes

- Browser code runs under browser-origin, JavaScript, and WebAssembly restrictions; it does not have unrestricted filesystem access.
- Do not embed secrets in a WASM client. Any value sent to a browser can be inspected by the user.
- The WebService client currently builds a ws:// endpoint; it does not use wss:// in the current source.
- Keep the C# client and server NetworkService operation sequences in sync.
- Some folders are resource templates or generated assets rather than reusable C# APIs. Their README files explain their role.
