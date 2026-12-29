# KeyValueDatabase table API

## Purpose

KeyValueDatabase contains the generic table model used by the database providers. A Table<TValue,TKey> stores values, extracts an ordered key from each value, and provides insert, lookup, update, delete, secondary-key, relation, and synchronization features.

The primary namespace is Monsajem_Incs.Database.Base. The table base is constructed by concrete providers such as DirectoryTable, ArrayTable, StreamTable, or the KeyValueDB backends.

## Define a record and create a table

    using Monsajem_Incs.Database.DirectoryTable;
    using System;
    using System.IO;

    public class Customer
    {
        public int Id;
        public string Name;
        public string City;
    }

    string folder = @"C:\Data\Incs\Customers";
    Directory.CreateDirectory(folder);

    var customers = new DirectoryTable<Customer, int>(
        folder,
        customer => customer.Id,
        IsUpdateAble: true);

The key type must implement IComparable<TKey>. The GetKey function must return a stable identity key for every record.

## CRUD operations

    customers.Insert(new Customer
    {
        Id = 101,
        Name = "Nora",
        City = "Hamburg"
    });

    Customer customer = customers.GetItem(101).Value;

    customers.Update(101, current =>
    {
        current.City = "Berlin";
    });

    if (customers.GetItemOrDefaultItem(101) is { } current)
        Console.WriteLine(current.Value.City);

    customers.Delete(101);

GetItem returns ValueInfo, not the raw value. The record is available through .Value; the metadata also includes its key, position, update code, and parent table.

## Create secondary indexes

A table can create additional key views over the same underlying records:

    var customersByCity = customers.MakeKey(
        customer => customer.City);

    var customersByEmail = customers.MakeUniqueKey(
        customer => customer.Name);

MakeKey creates a non-unique key view. MakeUniqueKey enforces uniqueness for that secondary key. Both reuse the same underlying records. Existing rows are indexed immediately, and later inserts, updates, key changes, and deletes in the primary table keep the secondary index synchronized. Reading a secondary index resolves its key to the underlying record; duplicate keys enumerate each matching record.

Secondary indexes are read-only views. Insert, update, and delete records through the primary table so all indexes and update tracking are changed together. A secondary index cannot be used to create another secondary index.

Choose a key selector whose value is stable and whose comparer provides the desired order. A non-unique key view is appropriate when several records may share the same secondary value.

## Update or insert

Use UpdateOrInsert when an application wants to create a record if the key does not exist, or update the matching record otherwise:

    customers.UpdateOrInsert(
        old => old.Id = 101,
        current => current.City = "Munich");

The first callback creates the lookup value; the second callback modifies the existing record. The current extension requires TValue to have a public parameterless constructor.

## Select a subset

GetItems and GetElseItems create PartOfTable views over the parent table:

    var selected = customers.GetItems(new[] { 101, 105, 110 });
    var remaining = customers.GetElseItems(selected);

The keys supplied to GetItems should be valid and unique, and should be ordered consistently with the table's key index.

## Update tracking and synchronization

When a provider is constructed with IsUpdateAble: true, the table tracks update codes for changed keys. The Network subfolder contains SendUpdate/GetUpdate extensions that exchange those changes through an active IAsyncOprations channel. The CDN subfolder provides an HTTP-oriented client synchronization route.

## Events and application rules

Table exposes Events and SecurityEvents for lifecycle and validation hooks. Use these to validate records, audit changes, enforce domain rules, or maintain related data. Keep event handlers fast and deterministic.

Do not modify KeysInfo, BasicActions, or the internal arrays directly. Use the public table methods so the ordered key index, value storage, update codes, and relation hooks remain consistent.
