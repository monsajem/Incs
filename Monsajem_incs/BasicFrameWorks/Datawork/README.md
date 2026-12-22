# Datawork

## Overview

Datawork groups the framework's data structures and data persistence components. It includes array implementations, dictionaries, stream-backed collections, caches, database providers, type converters, and serialization.

## Modules

| Folder | Responsibility |
|---|---|
| Array | Common array API and dynamic, AVL-tree, stream, and segmented implementations |
| ArrayDb | In-memory table provider backed by the tree-based array |
| Cache | Key-based result caching and bulk cache lookup helpers |
| Convertors | Registry for explicit conversions between .NET types |
| DataBase | Database interfaces and providers, including file, key-value, stream, and CDN support |
| Dictionary | Ordered dictionary implementation backed by aligned key/value arrays |
| Serialization | Binary serialization and deserialization |
| Stream | Stream-backed arrays, collections, byte collections, and dictionaries |

## Example: use a tree-based array

    using Monsajem_Incs.Collection.Array.TreeBased;

    var values = new Array<int>();
    values.Insert(4, 0);
    values.Insert(8, 1);
    values.Insert(6, 1);

    Console.WriteLine(values[1]); // 6

## Example: serialize a value

    using Monsajem_Incs.Serialization;

    int[] samples = { 2, 4, 8 };
    byte[] payload = samples.Serialize();
    int[] restored = payload.Deserialize<int[]>();

## Choosing a component

- Use Array when you need a sequence with explicit control over indexing and insertion behavior.
- Use Dictionary when you need lookup by comparable key and aligned key/value storage.
- Use Stream components when the data should live in a stream-backed representation.
- Use Database components when records require keys, update metadata, and a storage provider.
- Use Serialization when values need to be persisted or transferred as bytes.
- Use Cache when repeated computations can be reused by key.

Each subfolder README covers a more specific code example and any implementation constraints. Do not assume that every implementation is thread-safe or interchangeable with a System.Collections collection.
