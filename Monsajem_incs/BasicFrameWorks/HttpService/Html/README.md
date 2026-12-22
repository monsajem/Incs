# HTML helpers

The Html folder contains extension helpers for HTML-related objects used by HttpService. It is a supporting module rather than a standalone HTML templating engine.

Use it together with the HttpService response and JavaScript DOM wrappers. For example, a route can return an HTML response directly:

    using Monsajem_Incs.HttpService;

    var service = new Service("http://localhost:8080/", () =>
    {
        Request.Response("<!doctype html><html><body><h1>Home</h1></body></html>");
    });

    service.Start();

For JavaScript-driven DOM creation or updates, see the JavaScript folder. Review Extentions.cs for the exact extension methods available in the current revision; avoid assuming the helper set is equivalent to ASP.NET Razor or a full HTML renderer.
