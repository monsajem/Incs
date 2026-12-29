# Serializer, Database and Network integration tests

This .NET 8 executable is the CI-safe integration suite for serialization paths used by the database and network roots.

It covers:

- Legacy `Monsajem_Incs.Serialization` and the runtime-compiled `RuntimeSerializer` with nested objects, strings, arrays, lists, numeric values, dates and GUIDs.
- `MemoryRegister` and `FileRegister`, including a file save/load round trip.
- `StreamTable` over a memory stream.
- `CDNTable` persisted through the configured `FileRegister<object>`.
- `DirectoryTable` and `KeyValue.DirBased.Table` on Windows. These implementations currently compose filesystem paths using backslashes, so their runtime tests are skipped on non-Windows agents rather than silently testing a different path layout.
- Real TCP `NetworkService` send/receive in both directions and the `DatabaseInterface/KeyValueDatabase/Network` `SendUpdate` / `GetUpdate` protocol over that TCP channel.

The existing `Tests/Datawork/totalDB_Test` executable continues to cover the in-memory `DatabaseInterface` contracts and the virtual full-duplex synchronization transport.

Browser `WebStorageBased` providers require a browser `Storage` instance and are compile-checked by the library build; they cannot be exercised by this headless .NET test process. `Register/StreamRegister.cs` is currently commented-out source, not an active provider.
