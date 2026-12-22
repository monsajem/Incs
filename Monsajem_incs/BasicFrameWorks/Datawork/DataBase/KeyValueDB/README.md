# KeyValueDB storage backends

## Purpose

This folder contains storage adapters that implement the framework's generic key-value table model. The same Table<TValue,TKey> operations can be backed by different storage mechanisms.

The main implementations are:

- KeyValue.DirBased.Table<TValue,TKey>: stores each key/value record in a directory-backed dictionary and persists the key index separately.
- KeyValue.WebStorageBased.Table<TValue,TKey>: uses a browser Web Storage object as the backing store. This implementation belongs to the WebAssembly/browser environment.

## Directory-backed table

The directory-based table is useful for applications that want records stored separately on disk and indexed by a comparable key.

    using Monsajem_Incs.Database.KeyValue.DirBased;
    using System;
    using System.IO;

    public class Customer
    {
        public int Id;
        public string Name;
    }

    public static class Example
    {
        public static void Run()
        {
            string path = @"C:\Data\Incs\Customers";

            using var customers = new Table<Customer, int>(
                path,
                customer => customer.Id,
                IsUpdatAble: true);

            customers.Insert(new Customer
            {
                Id = 7,
                Name = "Morgan"
            });

            Customer customer = customers.GetItem(7).Value;
            Console.WriteLine(customer.Name);

            customers.Update(7, value =>
            {
                value.Name = "Morgan Lee";
            });
        }
    }

The table implements IDisposable. Dispose saves the table's key metadata before releasing the instance, so dispose it deliberately when the application is finished with the table. The current file provider constructs paths using backslashes; the example therefore uses a Windows path.

## Storage layout

The directory-backed Table stores its key-index metadata in a K file and record values under a V directory. Record filenames are derived from the serialized key, encoded as Base64. This keeps individual records separate rather than rewriting one large data file for every value change.

The table schedules metadata saves after changes and also saves when disposed. For long-running processes, keep the table instance alive while using it and dispose it during orderly shutdown.

## Browser Web Storage

The WebStorageBased implementation accepts a WebAssembly.Browser.DOM.Storage instance and a table name. It stores serialized records in browser storage under keys derived from the table name and serialized record key.

Use it only in a compatible browser/WebAssembly runtime. The current StorageDictionary implementation has unimplemented members for positional indexing, key enumeration, and general enumeration; do not treat it as a fully general-purpose IDictionary implementation without checking the exact operations your application needs.

## Choosing a backend

- Choose DirBased for file-per-record persistence on a filesystem.
- Choose WebStorageBased for browser-side storage where the browser Storage API is the intended persistence mechanism.
- Choose DirectoryTable in the FileDatabase folder when you specifically want the stream-collection-backed directory table provider.

## Operational notes

- Keys must implement IComparable<TKey>.
- The GetKey function must return a stable key for each record.
- Avoid modifying the same storage directory through multiple independent table instances at the same time unless your application adds coordination.
- Back up both the metadata and the record directory together; the key index and records form one logical store.
