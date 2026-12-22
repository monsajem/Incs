# HttpService

## Purpose

HttpService is a lightweight HTTP listener and route-dispatch layer built on System.Net.HttpListener. It lets an application register named route segments and write responses or generated JavaScript through the current request context.

The main types are Service, Responsor, and Request in the Monsajem_Incs.HttpService namespace.

## Create an HTTP service

    using Monsajem_Incs.HttpService;

    var service = new Service(
        "http://localhost:8080/",
        () => Request.Response("Hello from Monsajem"));

    service.AddService("health", () =>
    {
        Request.Response("ok");
    });

    service.Start();

The service prefix must be a valid HttpListener prefix. Depending on the operating system and binding, the process may need permission to listen on the selected URL/port.

The route path /health is dispatched to the Action passed to AddService. The root handler supplied to the constructor handles the root route.

## Return a response

Request provides helpers for string, byte-array, and stream responses:

    Request.Response("plain text response");
    Request.Response(new byte[] { 1, 2, 3 });

The current Request is stored in thread-static context while the service handles a request. Call Request.Response from inside a route handler or another operation running in that request's execution context.

## Route hierarchy

AddService returns the child Responsor, so routes can be nested:

    var api = service.AddService("api", () => { });

    api.AddService("version", () =>
    {
        Request.Response("1.0");
    });

This registers /api/version. Way and Service callbacks support work before and after route dispatch, respectively; consult Responsor in Service.cs when you need nested route lifecycle hooks.

## Stop the listener

    service.Stop();

Call Stop during application shutdown. The current implementation creates a thread for the listener loop and a separate thread for each accepted request; it is a minimal service host, not a fully managed ASP.NET Core server.

## Security warning: remote delegate endpoints

The Service constructor automatically registers built-in Action, ActionWithJDData, ActionWithJMData, Continue, and ContinueWithData routes. The Action routes deserialize delegate payloads and invoke them on the server.

Do not expose these built-in delegate-execution endpoints to untrusted clients or the public internet. The current module does not provide a complete authentication/authorization layer around them. Place the service behind an authenticated boundary, restrict network access, validate requests, and review the built-in routes before deployment.

## When to use it

This component may suit small internal tools, prototypes, or applications that already rely on the library's JavaScript request helpers. For public production APIs, prefer a maintained server framework with explicit routing, authentication, authorization, request limits, cancellation, and structured error handling.
