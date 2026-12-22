# Monsajem.Incs

Monsajem.Incs is a .NET library containing reusable data structures, database providers, serialization, networking, and browser/WebAssembly helpers.

The primary library project is in Monsajem_incs and currently targets .NET 8. This repository also contains test applications, benchmarks, and a resource-maker project.

## Main features

- Array abstractions with dynamic-size, AVL tree-based, stream-oriented, and segmented implementations.
- Database abstractions and storage providers for file/directory, key-value, stream, and browser-backed scenarios.
- Binary serialization and deserialization helpers for .NET values.
- Type conversion registration through a shared converter registry.
- TCP and generic NetworkService communication helpers.
- Browser DOM bindings and WebAssembly UI/resource components.

This README describes the repository layout and links to the module-level guides. Each module guide contains usage examples and implementation notes.

## Repository layout

| Path | Contents |
|---|---|
| Monsajem_incs/BasicFrameWorks/Datawork | Arrays, dictionaries, streams, caching, databases, converters, and serialization |
| Monsajem_incs/BasicFrameWorks/Network | TCP, NetworkService, WebService, and WebSocket components |
| Monsajem_incs/BasicFrameWorks/HttpService | HTTP listener and JavaScript/HTML integration helpers |
| Monsajem_incs/BasicFrameWorks/DynamicAssembly | Reflection and dynamic assembly/type-building helpers |
| Monsajem_incs/WASM | Browser DOM bindings, client helpers, views, and embedded UI resources |
| Tests | Test projects and application samples |
| Benchmarks | Performance benchmark projects |
| ResourcesMaker_WASM | Resource-maker application and tests |

## Requirements

- .NET 8 SDK to build the main library project.
- Visual Studio or another .NET-compatible editor is optional; the project can also be built with the dotnet CLI.

## Build the main library

Clone this repository and build the main solution:

    git clone https://github.com/rootflood/Incs.git
    cd Incs
    dotnet restore Monsajem_incs.sln
    dotnet build Monsajem_incs.sln --configuration Release

The solution contains the main library project. Test and benchmark folders also contain individual solutions and projects; build or run those separately when working on a specific subsystem.

## Quick example: array

    using Monsajem_Incs.Collection.Array.TreeBased;

    var values = new Array<int>();
    values.Insert(10, 0);
    values.Insert(20, 1);
    values.Insert(15, 1);

    Console.WriteLine(values[1]); // 15

See the [Array guide](./Monsajem_incs/BasicFrameWorks/Datawork/Array/Readme.md) for implementation choices and complexity notes.

## Quick example: serialization

    using Monsajem_Incs.Serialization;

    public class User
    {
        public int Id;
        public string Name;
    }

    var user = new User { Id = 7, Name = "Alex" };
    byte[] bytes = user.Serialize();
    User restored = bytes.Deserialize<User>();

See the [Serialization guide](./Monsajem_incs/BasicFrameWorks/Datawork/Serialization/Readme.md) for supported patterns, custom serialization, and security considerations.

## NuGet package

The repository includes a GitHub Actions workflow that builds a NuGet package for the main library project. The package ID configured in the workflow is Monsajem.Incs. Once the package has been published, install it in a .NET project with:

    dotnet add package Monsajem.Incs

Publishing a versioned package requires a NuGet API key stored in the repository's Actions secrets as NUGET_API_KEY. Pushing a version tag such as v1.0.0 triggers the publishing workflow.

## Tests and benchmarks

Test projects are grouped under Tests and performance benchmarks under Benchmarks. Each subfolder may contain its own solution or project file. Run the relevant project for the module being changed; do not assume that building the main solution executes every sample or test in the repository.

## Documentation

Start with the README in the module you intend to use. Some modules contain low-level or experimental implementations; their guides identify relevant constraints and any limitations visible in the current source.
