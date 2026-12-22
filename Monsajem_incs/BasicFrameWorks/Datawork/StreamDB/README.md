# StreamTable<TValue,TKey>

## Purpose

StreamTable is a Table<TValue,TKey> provider backed by a generic StreamCollection<(TValue, ulong)>. It stores records and update codes in the supplied stream and builds its ordered key index when the table is created.

Use it when the application wants the table abstraction over a stream that it owns, such as a file or a memory stream.

## Create a stream-backed table

    using Monsajem_Incs.Database.Stream;
    using System;
    using System.IO;

    public class LogEntry
    {
        public int Id;
        public string Message;
    }

    using var file = new FileStream(
        @"C:\Data\Incs\log-table.bin",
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

    LogEntry entry = table.GetItem(1).Value;

The StreamTable constructor requires a stable table name, a readable/writable/seekable stream, a key selector, and an update-tracking option.

## Lifecycle

The StreamTable does not own a file path; it receives a Stream instance. Keep the stream open while the table is active and dispose it from the code that created it. The table reconstructs its key index by enumerating the records in the stream during construction.

## Notes

- The backing stream must remain available for the lifetime of the table.
- The stream format uses the framework's serializer for values and update-code tuples.
- Use a stable key selector and table name.
- Add backup, truncation recovery, and format-versioning strategies before treating a raw stream file as a long-term database format.
- This is not a transactional database with cross-table atomic commits.
