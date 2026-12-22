# CDN-backed database distribution

## Purpose

This folder contains the server-side CDN table integration. It connects a key-value table to a persistent update-code register and exposes the data structures used to publish record data for clients.

The main entry point is CDNTable<TValue,TKey> in the Monsajem_Incs.Database.CDN namespace. It derives from the common table implementation and stores its records and update metadata through DataRegister.

## Configure the register

The server must configure DataRegister.Register before constructing a CDN table. The register persists the CDN table data between application runs.

    using Monsajem_Incs.Database.CDN;
    using Monsajem_Incs.Database.Register;
    using System;
    using System.IO;

    public class Product
    {
        public int Id;
        public string Name;
        public decimal Price;
    }

    public static class Example
    {
        public static void Run()
        {
            string folder = @"C:\Data\Incs\Cdn";
            Directory.CreateDirectory(folder);

            DataRegister.Register =
                new FileRegister<object>(
                    Path.Combine(folder, "cdn-register.bin"));

            var products = new CDNTable<Product, int>(
                "products",
                product => product.Id);

            products.Insert(new Product
            {
                Id = 101,
                Name = "Keyboard",
                Price = 49.90m
            });
        }
    }

The sample uses FileRegister<object> so the registration data can be loaded and saved as a serialized file. Ensure the parent directory exists before the first save.

## Table naming and keys

The first CDNTable constructor parameter is the table name. By default SubmitTableName is true, so the table records its name for use by synchronization code.

The key type must implement IComparable<TKey>. The GetKey function must return the same key that clients use when applying updates.

## Automatic saving

DataRegister.AutoSave defaults to true. The register is saved when the CDN data structures are modified. For a controlled batch update, an application can temporarily disable AutoSave and explicitly call DataRegister.Register.Save() after the batch is complete:

    DataRegister.AutoSave = false;
    try
    {
        products.Insert(new Product { Id = 102, Name = "Mouse", Price = 19.90m });
        products.Insert(new Product { Id = 103, Name = "Monitor", Price = 199.00m });
    }
    finally
    {
        DataRegister.Register.Save();
        DataRegister.AutoSave = true;
    }

Do not disable AutoSave and then exit without saving; the in-memory changes would not be persisted.

## Relationship to client synchronization

The server-side CDN table and the client-side GetUpdate extensions work together:

- This folder maintains the server-side records and update metadata.
- DatabaseInterface/KeyValueDatabase/CDN contains the client update logic.
- DatabaseInterface/KeyValueDatabase/Network contains the underlying update-code exchange implementation.

The server's table name, key function, and published CDN paths must agree with the client configuration.

## Operational considerations

- Use a stable table name and stable key function.
- Persist the register in a durable location and include it in backups.
- Publish only the files and endpoints expected by the client protocol.
- Protect administrative write access; the CDN delivery endpoint should not expose an unauthenticated way to modify the source table.
- Validate record data in the application after it has been synchronized.
