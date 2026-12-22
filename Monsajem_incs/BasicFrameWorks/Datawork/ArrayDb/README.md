# ArrayDb

## Purpose

ArrayDb provides ArrayTable<TValue,TKey>, an in-memory table implementation backed by the framework's tree-based array. It uses a MemoryRegister for update metadata and exposes the common Table<TValue,TKey> API.

Use it when an application needs keyed table operations in memory and does not need the table contents to persist automatically after the process exits.

## Create and use a table

    using Monsajem_Incs.Database;
    using System;

    public class Session
    {
        public Guid Id;
        public string UserName;
        public DateTime StartedAt;
    }

    public static class Example
    {
        public static void Run()
        {
            var sessions = new ArrayTable<Session, Guid>(
                session => session.Id,
                IsUpdateAble: true,
                Name: "Sessions");

            sessions.Insert(new Session
            {
                Id = Guid.NewGuid(),
                UserName = "alex",
                StartedAt = DateTime.UtcNow
            });

            var first = sessions[0];
            Console.WriteLine(first.Value.UserName);

            Guid key = first.Value.Id;
            Session loaded = sessions.GetItem(key).Value;

            sessions.Update(key, session =>
            {
                session.UserName = "alexander";
            });

            sessions.Delete(key);
        }
    }

## Constructor arguments

- GetKey: extracts the key from a value. The key type must implement IComparable<TKey>.
- IsUpdateAble: enables update-code tracking for synchronization-oriented workflows.
- Name: optional table name used by framework features that identify tables by name.

## Storage and lifecycle

ArrayTable uses a tree-based array for its records and MemoryRegister for update metadata. It is intentionally an in-memory provider. Creating a new ArrayTable does not reload the previous process's data from disk.

For persistent tables, use DirectoryTable, the KeyValueDB providers, or another storage provider in the DataBase folder.

## When to use it

- Temporary tables and session-scoped data.
- Tests that need realistic table operations without filesystem setup.
- Fast in-memory working sets whose lifetime is controlled by the process.

If multiple threads update the same table, use the table operations consistently and add application-level coordination for workflows that span multiple operations.
