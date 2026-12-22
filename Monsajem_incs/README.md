# Monsajem_incs library source

This folder contains the main C# library project. Its implementation is divided into two broad areas:

- BasicFrameWorks: reusable .NET components for data structures, databases, serialization, networking, HTTP services, dynamic assembly generation, and utility helpers.
- WASM: browser and WebAssembly integration, including DOM wrappers, client-side networking, views, and embedded UI resources.

The main project file is Monsajem_incs.csproj and currently targets .NET 8.

## Build

From the repository root:

    dotnet restore Monsajem_incs.sln
    dotnet build Monsajem_incs.sln --configuration Release

## Where to start

- For arrays, collections, caching, databases, converters, and serialization, start in BasicFrameWorks/Datawork.
- For TCP and higher-level typed communication, start in BasicFrameWorks/Network.
- For generated HTML/JavaScript through HttpListener, start in BasicFrameWorks/HttpService.
- For browser/WebAssembly applications, start in WASM.

Each module README documents the public usage patterns and calls out limitations where the current source is incomplete or experimental.
