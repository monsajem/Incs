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
            string path = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Incs",
                "Customers");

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

The table implements IDisposable. Dispose stops and joins the periodic metadata saver, then writes the final key index synchronously. Dispose it deliberately when the application is finished with the table.

## Storage layout

The directory-backed Table stores its key-index metadata in a K file and record values under a V directory. New record filenames use a prefixed hexadecimal encoding of the serialized key. Hexadecimal names are safe on case-insensitive filesystems such as Windows. Existing unprefixed Base64 filenames remain readable for backward compatibility; newly inserted records use the hexadecimal format.

The in-memory key index is reconstructed in sorted order from the files. Metadata saves are coordinated with table mutations and are completed before Dispose returns.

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
