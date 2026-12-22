# BasicFrameWorks

## Overview

BasicFrameWorks contains reusable .NET components that the main Monsajem_incs project groups by responsibility. It is the core library area for data structures, database storage, serialization, network communication, HTTP integration, dynamic code generation, and utility helpers.

## Modules

| Folder | What it provides |
|---|---|
| Calculator | Low-level lookup-table calculation helper |
| Common | Shared wrappers and common types |
| Datawork | Arrays, dictionaries, streams, caching, databases, conversion, and serialization |
| DynamicAssembly | Dynamic methods, type inspection, and runtime type construction |
| HttpService | HTTP listener routing and JavaScript/HTML response integration |
| Network | TCP, NetworkService, WebService, and WebSocket communication |
| Patterns | Composable Function<T> scanner/parser |
| SafeAccess | Locking and asynchronous task-queue helpers |
| States | Linked state navigation abstraction |
| Tester | Test/diagnostic utility |

## Typical use

Most modules can be used independently through their own namespace. For example, the array and serializer APIs can be combined in a small .NET application:

    using Monsajem_Incs.Collection.Array.TreeBased;
    using Monsajem_Incs.Serialization;

    var values = new Array<int>();
    values.Insert(5, 0);
    values.Insert(9, 1);

    byte[] data = values.Serialize();
    var restored = data.Deserialize<Array<int>>();

Use the README in each subfolder for the specific API and its limitations. The README at the repository root documents how to restore and build the main solution.

## Design guidance

- Prefer the higher-level module API over directly changing internal storage structures.
- Check whether a module is intended for desktop .NET, server-side .NET, or WebAssembly before using it.
- Treat low-level pointer, dynamic-code, and remote-delegate features as advanced APIs and validate all inputs and trust boundaries.
- Some folders contain experimental or incomplete implementations; the relevant module README should identify limitations visible in the current source.
