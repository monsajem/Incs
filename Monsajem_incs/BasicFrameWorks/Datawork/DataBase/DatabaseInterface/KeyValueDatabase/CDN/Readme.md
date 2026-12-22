# KeyValueDatabase CDN synchronization

## Purpose

This module contains client-side synchronization helpers for a key-value Table<TValue,TKey>. It uses update codes to identify which records have changed and retrieves only the affected record data from a CDN-style HTTP endpoint.

The public convenience extension methods are defined in the Monsajem_Incs.Database.Base namespace. The implementation uses the same update protocol as the framework's network synchronization layer, but the record payloads are fetched using HTTP requests.

## Basic .NET client example

The local table must be a table provider that supports update tracking. The table name is used to form the CDN path, so choose a local directory whose final name matches the published table name.

    using Monsajem_Incs.Database.Base;
    using Monsajem_Incs.Database.DirectoryTable;
    using System;
    using System.IO;
    using System.Threading.Tasks;

    public class Product
    {
        public int Id;
        public string Name;
        public decimal Price;
    }

    public static class Example
    {
        public static async Task Run()
        {
            string localFolder = @"C:\Data\Incs\products";
            Directory.CreateDirectory(localFolder);

            var localProducts = new DirectoryTable<Product, int>(
                localFolder,
                product => product.Id,
                IsUpdateAble: true);

            var cdn = new Uri("https://cdn.example.com");
            bool result = await cdn.GetUpdate(
                localProducts,
                product => Console.WriteLine("Updated: " + product.Name));

            Console.WriteLine("Synchronization completed: " + result);
        }
    }

This example assumes the CDN serves the paths requested by the library for the table named products. The base URI should not include a trailing slash because the implementation appends path segments itself.

## Browser client with IndexedDB cache

For WebAssembly applications, the overload that accepts a tuple of database name and CDN URI uses IndexedDB to cache fetched byte payloads:

    using Monsajem_Incs.Database.Base;
    using System;

    var cdn = (
        DBName: "ProductCdnCache",
        CDN: new Uri("https://cdn.example.com"));

    await cdn.GetUpdate(localProducts);

This overload requires the browser/WebAssembly IndexedDB APIs available to this project. It is not a general desktop .NET overload.

## How synchronization works

1. The client requests the table's update metadata.
2. The protocol compares the local update codes with the server's update codes.
3. It determines the update range and which records need to be fetched.
4. The client downloads the required value payloads and applies the changes through the table update pipeline.
5. Removed records are removed from the local table and their cached payloads can be invalidated.

Only changed records need to be transferred, rather than downloading the whole table on every refresh.

## Related server-side files

- CDN.cs: server-side record registration and CDNTable<TValue,TKey>.
- WebDB.cs: browser-specific IndexedDB-backed client overload.
- Uri.cs: HTTP client overload using a Uri.
- Network: the internal update-code exchange protocol.

## Requirements and cautions

- Use a table with update tracking enabled.
- The table's GetKey function must be stable and consistent with the server.
- The table name used on the client must match the published server table name.
- Ensure the server publishes the endpoint/file layout expected by this module.
- Treat downloaded bytes as untrusted network input. Use HTTPS, validate records after synchronization, and handle transport or deserialization failures in the calling application.
- The Action<TValue> callback is a notification hook for records processed by the update operation; keep it short and avoid blocking network progress.
