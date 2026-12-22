# StreamTable<TValue,TKey>

## Purpose

StreamTable is a table provider that stores record values and their update codes in a StreamCollection backed by a caller-supplied Stream. It implements the common Table<TValue,TKey> interface from DatabaseInterface.

Use it when the application wants the table API over a file, memory stream, or another seekable stream implementation.

## Create and use a stream table

    using Monsajem_Incs.Database.Stream;
    using System;
    using System.IO;

    public class LogEntry
    {
        public int Id;
        public string Message;
    }

    using var file = new FileStream(
        "log-table.bin",
        FileMode.OpenOrCreate,
        FileAccess.ReadWrite,
        FileShare.Read);

    var table = new StreamTable<LogEntry, int>(
        "LogEntries",
        file,
        entry => entry.Id,
        IsUpdateAble: true);

    table.Insert(new LogEntry
    {
        Id = 1,
        Message = "Started"
    });

    LogEntry loaded = table.GetItem(1).Value;

The constructor arguments are table name, backing stream, key selector, and whether update tracking is enabled. The key type must implement IComparable<TKey>.

## How it stores data

The provider serializes tuples containing the value and its update code into a generic StreamCollection. During construction it enumerates stored values to rebuild the table's key index.

The table name is used by runtime table lookup and synchronization code. Keep it stable when reopening the same logical table.

## Ownership and persistence

- The caller supplies and owns the Stream. Keep it open while the StreamTable is being used.
- Use a stream that supports the operations required by StreamCollection, including reading, writing, seeking, and length management.
- The provider does not give you a cross-table transaction mechanism.
- Add backup, truncation recovery, and file-format versioning if the stream will be used as long-term application storage.
- Do not let independent StreamTable instances write to the same stream concurrently without coordination.
