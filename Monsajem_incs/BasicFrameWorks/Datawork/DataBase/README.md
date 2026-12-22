# Database subsystem

## Overview

The DataBase folder contains the providers and supporting components that implement the generic Table<TValue,TKey> abstraction from DatabaseInterface.

It separates the logical table model from how values are stored and how updates are registered or distributed.

## Modules

| Folder | Responsibility |
|---|---|
| DatabaseInterface | Generic keyed table API, relations, and PartOfTable subsets |
| FileDatabase | DirectoryTable provider using stream-backed record storage |
| KeyValueDB | Directory-per-key and browser Web Storage table implementations |
| StreamDB | Table provider over an application-supplied Stream |
| Register | Typed register persistence: file, memory, stream, and browser storage |
| CDN | Server-side CDN table and update register |
| CDN under DatabaseInterface/KeyValueDatabase | Client-side CDN synchronization helpers |

## Choosing a provider

- ArrayTable: fast in-memory tables for temporary data and tests.
- DirectoryTable: directory-backed table storage for persistent server-side use.
- KeyValue.DirBased.Table: record-per-key storage under a directory.
- StreamTable: table storage on a seekable stream supplied by the caller.
- WebStorageBased: browser storage adapter for compatible WASM code.

## Example: create and update a persistent table

    using Monsajem_Incs.Database.DirectoryTable;
    using System;
    using System.IO;

    public class Customer
    {
        public int Id;
        public string Name;
    }

    string path = @"C:\Data\Incs\Customers";
    Directory.CreateDirectory(path);

    var customers = new DirectoryTable<Customer, int>(
        path,
        customer => customer.Id,
        IsUpdateAble: true);

    customers.Insert(new Customer { Id = 1, Name = "Alex" });
    customers.Update(1, customer => customer.Name = "Alex Morgan");

    Customer loaded = customers.GetItem(1).Value;

The directory must exist before the current DirectoryTable implementation is constructed. See the provider README for its path and lifecycle constraints.

## Common requirements

- KeyType must implement IComparable<TKey>.
- GetKey must return a stable record identity.
- Use the public Table APIs so key indexes, update codes, events, and relations remain consistent.
- Choose one provider and lifecycle owner for a storage directory/stream; do not let unrelated instances write the same backing data concurrently without coordination.
- Back up all files that make up a provider's store, not only its visible record payloads.
