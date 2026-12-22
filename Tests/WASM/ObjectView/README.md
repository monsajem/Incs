# ObjectView sample

ObjectView is a Blazor WebAssembly sample focused on displaying object/database data through the Monsajem Views infrastructure. The folder contains a browser client, a server project, resource templates, and server-side data.

## Run

Client:

    dotnet run --project Tests/WASM/ObjectView/BlazorApp_NetCore/BlazorApp_NetCore.csproj

Server:

    dotnet run --project Tests/WASM/ObjectView/Server/Server.csproj

Check target frameworks in both project files before building; this sample belongs to an older generation of the WASM projects.

## Explore

Start with Program.cs and App.cs in the client to see how the DOM bridge and pages are initialized. The DataBase and Resources folders show how data is supplied and how generated HTML templates are used.

Use the sample to understand object-view composition, not as a ready-made authorization or data-validation layer.
