# StreamCollection byte storage

## Purpose

The non-generic StreamCollection stores byte[] records in a supplied System.IO.Stream. It maintains an index of record positions and free gaps so records can be inserted or deleted without rewriting the entire stream for every change.

The generic StreamCollection<T> in the parent Stream folder builds on this byte collection and serializes values before writing them.

## Create and use a byte collection

    using Monsajem_Incs.Collection;
    using System.IO;

    var backing = new MemoryStream();
    var bytes = new StreamCollection(backing);

    bytes.Insert(new byte[] { 1, 2, 3 }, 0);
    bytes.Insert(new byte[] { 4, 5 }, 1);

    byte[] second = bytes.GetItem(1);
    bytes[0] = new byte[] { 9, 8, 7 };

    bytes.DeleteByPosition(1);

The collection implements the array API over byte-array items. Index assignment replaces a record by deleting it and inserting a new record at the same logical position.

## Storage behavior

Each record has a header containing its data length and a link to the next record. The stream header identifies the first record. The implementation tracks unused gaps and can reuse a gap when a new record fits; deleting the last record can shrink the stream.

This design is useful for variable-length byte blocks where moving all later records on every insert would be expensive.

## Limitations

- DeleteFrom and MakeSameNew are not implemented in the current source.
- The supplied stream must support the read, write, seek, and length operations used by the collection.
- The collection does not own or automatically dispose the supplied stream. Keep it open while the collection is in use and dispose it from the owner.
- Back up the entire backing stream as one data file; the record index is reconstructed from the stream header and record links.
- Test recovery on truncated or corrupted streams before using it as the sole durable copy of important data.
