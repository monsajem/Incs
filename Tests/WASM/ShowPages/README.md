# ShowPages sample

ShowPages is a Blazor WebAssembly sample for testing page creation, route navigation, and the Monsajem Page abstraction. It includes a client application, a server project, and generated HTML resources.

## Run

Client:

    dotnet run --project Tests/WASM/ShowPages/BlazorApp_NetCore/BlazorApp_NetCore.csproj

Server:

    dotnet run --project Tests/WASM/ShowPages/Server/Server.csproj

Review both csproj target frameworks before building. Many of the earlier WASM examples target net5.0.

## Explore

Start with the App and Pages source files to see page registration and navigation. The Resorces tree supplies the HTML templates used by the application.

When adding a page, provide a unique Address, implement Ready(), and register the page with Page.SubmitPage as described in the library WASM/Monsajem_Views guide.
