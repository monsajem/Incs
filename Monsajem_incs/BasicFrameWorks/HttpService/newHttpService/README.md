# newHttpService

newHttpService is a new transport implementation beside the original HttpService.
It keeps the route hierarchy and server-side request helpers, but uses one persistent
WebSocket connection per browser page for application traffic.

The first page/document request is still ordinary HTTP. After the page loads, the
automatically injected browser client opens the WebSocket endpoint. Calls, responses,
server-generated JavaScript, continuations and file uploads then use that connection.
The original HttpService folder is not modified.

## Main improvements

- A page keeps one WebSocket connection instead of creating a new HTTP connection for
  every browser-to-server operation.
- Requests are multiplexed by unique IDs, so several browser calls can be active at once.
- Responses and generated JavaScript are returned over the same connection.
- Fetch, BeginFetch and EndFetch wait for continuation messages on the WebSocket;
  they no longer post to /Continue or /ContinueWithData.
- File uploads use binary WebSocket messages instead of multipart HTTP requests and
  base64-encoded file contents.
- The server uses .NET 8 HttpListener WebSocket support, asynchronous accept/receive
  loops, serialized WebSocket sends, message-size limits and request timeouts.
- Browser reconnect uses exponential backoff. Messages not yet sent are queued; requests
  already sent when a connection is lost fail rather than being replayed automatically.
  This avoids silently executing non-idempotent operations twice.

## Basic service

Use an alias to avoid ambiguity with the original service and request types:

    using NewHttp = Monsajem_Incs.HttpService.NewHttpService;

    var service = new NewHttp.Service(
        "http://localhost:8080/",
        () => NewHttp.Request.Response("Hello from newHttpService"));

    service.AddService("health", () =>
    {
        NewHttp.Request.Response("ok");
    });

    service.Start();

The route /health is handled by the health route. AddService returns the child
route, so routes can be nested:

    var api = service.AddService("api", () => { });

    api.AddService("version", () =>
    {
        NewHttp.Request.Response("1.0");
    });

The Way callback runs before the selected route's Service callback. For a nested
route, each entered route's Way callback runs once.

## HTML and browser connection

For HTML responses, the service injects a small browser client. It connects to
ServiceOptions.WebSocketPath and exposes window.__newHttpService.

The default WebSocket path is /_newHttpService/ws. Set
ServiceOptions.InjectBrowserClient = false when the service is not serving browser
HTML or when the application supplies its own compatible client. Request.Fetch
requires the injected browser client.

Use the new Client helpers instead of the original JavaScript.js.Ajax and
JavaScript.js.RunAtServer helpers when generating browser-to-server calls:

    using Monsajem_Incs.HttpService.JavaScript;
    using NewHttp = Monsajem_Incs.HttpService.NewHttpService;

    var button = js.Document.GetElementById("save");
    button.AddEventListener("click", js.Declare[() =>
    {
        NewHttp.Client.RunAtServer((Action)(() =>
        {
            // This delegate runs in a separate WebSocket request context.
        }));
    }]);

Client.Call(path, data) returns a String_js expression representing a JavaScript
Promise. Its resolved value has status, contentType and body properties.
Client.Notify sends a call and logs a rejected Promise to the browser console.

The helpers for the previous server action patterns are available as:

- Client.RunAtServer(Action)
- Client.RunAtServer(Action<string>, String_js)
- Client.RunAtServer(Action<WebData[]>, Ref_js)
- Client.RunAtServer(Action<MultyPartData[]>, Ref_js)

For WebData[], the browser expression should return a FormData object containing
text fields, URLSearchParams, or an URL-encoded string. For MultyPartData[], it should
return a FormData object; file contents are sent as binary WebSocket data.

## Continue a server-side operation

Fetch() pauses the current server-side handler and waits for a browser continuation.
The browser returns null unless a value or file input is supplied.

    NewHttp.Request.Fetch();

Fetch(Ref_js) evaluates a browser-side JavaScript expression and makes its JSON
result available through LastFetchData:

    var selectedValue = js.Declare.AsString;
    NewHttp.Request.Fetch(selectedValue);
    var value = NewHttp.Request.LastFetchData.ToString();

LastFetchData.FromJson<T>() reads JSON values. LastFetchData.To<T>() also accepts
the library's base64-serialized values for compatibility with the older API.

The paired form is also supported:

    NewHttp.Request.BeginFetch();
    // Work that can continue while the browser processes the emitted script.
    NewHttp.Request.EndFetch();

Fetch(HtmlElement) asks a file input element for its selected files and returns
Monsajem_Incs.HttpService.FileData[]. File content is transported as binary WebSocket
data, not base64.

## Request and response helpers

The new Request class provides:

- Request.Data, Request.LastFetchData and Request.Files
- Request.Response(string), Request.Response(byte[]) and Request.Response(Stream)
- Request.Redirect(path) and Request.CloseService()
- Request.SetContentType(type), Request.SetStatusCode(code) and Request.SetHeader(name, value)
- Request.Path, Request.Method, Request.Steps, Request.QueryString and Request.Header(name)
- Request.RemoteAddress, Request.IdentityName and Request.SessionId
- Request.GetDataFrom(path) for an outgoing HTTP GET using a shared HttpClient

Request.Response buffers the response until the route finishes. For the initial HTTP
page, output is streamed when Fetch needs the browser to connect before the handler
can continue. WebSocket responses are completed as one response message.

## Configuration

    var options = new NewHttp.ServiceOptions
    {
        WebSocketPath = "/_newHttpService/ws",
        InjectBrowserClient = true,
        MaxMessageBytes = 32 * 1024 * 1024,
        RequestTimeout = TimeSpan.FromMinutes(2),
        KeepAliveInterval = TimeSpan.FromSeconds(25),
        BrowserTicketLifetime = TimeSpan.FromMinutes(5),
        AuthenticationSchemes = System.Net.AuthenticationSchemes.Anonymous
    };

    var service = new NewHttp.Service(
        "http://localhost:8080/",
        () => NewHttp.Request.Response("ready"),
        options);

HttpListener prefix registration and operating-system URL permissions still apply.
Use an HTTPS listener prefix in deployments that require transport encryption; the
browser automatically chooses wss:// for HTTPS pages.

## Remote delegate security

Serialized delegate execution is powerful. The original implementation registered
Action, ActionWithJDData, ActionWithJMData and continuation routes automatically
and allowed delegate execution without an authorization layer.

The new implementation keeps compatible action routes, but remote delegate execution
is disabled by default. It requires both EnableRemoteDelegates = true and an explicit
authorization callback:

    var options = new NewHttp.ServiceOptions
    {
        EnableRemoteDelegates = true,
        AuthorizeRemoteDelegate = request =>
            request.RemoteAddress == "127.0.0.1"
    };

The example is suitable only for a local-only listener (allow both 127.0.0.1 and ::1
when the host can resolve localhost to IPv6). For a network service, require
authentication, use HTTPS/WSS, validate request.IdentityName as well as the remote
address in the authorization callback, and restrict network access. Do not deserialize or invoke delegates from
untrusted clients. Prefer explicit command routes for public APIs.

## Build and compatibility

The source is part of the existing Monsajem_incs .NET 8 project and uses framework
types only; it does not add a package dependency.

The old Monsajem_Incs.HttpService namespace and its files remain unchanged. The new
types are under Monsajem_Incs.HttpService.NewHttpService; use a namespace alias when
both implementations are referenced by the same source file.

This implementation is a separate service host. It does not transparently redirect
calls made through the old JavaScript.js.Ajax helpers. Use NewHttpService.Client for
calls that should travel over the persistent WebSocket.
