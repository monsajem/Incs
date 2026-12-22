# FileDatabase: DirectoryTable

## Purpose

This folder contains DirectoryTable<TValue,TKey>, a persistent table provider built on the framework's stream collection and file register components.

The table exposes the common Table<TValue,TKey> API while storing its data and update metadata beneath a directory. It is suitable when the application needs table-style insert, lookup, update, and delete operations backed by local files.

## Create a table

    using Monsajem_Incs.Database.DirectoryTable;
    using System;
    using System.IO;

    public class Order
    {
        public int Id;
        public DateTime CreatedAt;
        public decimal Total;
    }

    public static class Example
    {
        public static void Run()
        {
            string folder = @"C:\Data\Incs\Orders";
            Directory.CreateDirectory(folder);

            var orders = new DirectoryTable<Order, int>(
                folder,
                order => order.Id,
                IsUpdateAble: true);

            orders.Insert(new Order
            {
                Id = 5001,
                CreatedAt = DateTime.UtcNow,
                Total = 125.75m
            });

            Order order = orders.GetItem(5001).Value;
            Console.WriteLine(order.Total);

            orders.Update(5001, current =>
            {
                current.Total = 119.50m;
            });

            orders.Delete(5001);
        }
    }

Create the directory before constructing the table. The current implementation opens a Data file below the supplied directory during base construction and currently concatenates file paths with a backslash; use an appropriate Windows directory path with this implementation.

## Constructor arguments

- DirectoryAddress: directory where the table's files are stored.
- GetKey: function that extracts the comparable key from a stored value.
- IsUpdateAble: enables update-code tracking used by synchronization features.

The table name is derived from the final directory name. This name is later used by framework features that identify tables by name.

## How persistence is organized

The provider uses a StreamCollection for the stored (value, update-code) records and a FileRegister for the update-code register. The common table abstraction maintains the ordered key index and exposes the database operations.

## Recommended lifecycle

Keep the DirectoryTable instance as the owner of the storage while the application uses it. Do not have separate instances independently writing to the same directory without coordinating access.

For applications that need CDN/network update synchronization, enable update tracking and consult the KeyValueDatabase/CDN documentation. For simpler file-per-key persistence, compare the KeyValue.DirBased provider in the sibling KeyValueDB folder.

## Limitations and maintenance

- The key type must implement IComparable<TKey>.
- GetKey should return a stable key and should not depend on mutable data unrelated to the record identity.
- The current path construction uses a backslash, so cross-platform path behavior should be reviewed before using this provider on Linux or macOS.
- The sample shows the public table operations; it does not replace the need for application-specific backup, validation, and error recovery.
