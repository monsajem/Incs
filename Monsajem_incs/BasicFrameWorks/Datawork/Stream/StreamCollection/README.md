# StreamCollection<T>

StreamCollection<T> provides the array-like API over a stream-backed collection. Values are serialized to bytes on insertion and deserialized when read.

## Example

    using Monsajem_Incs.Collection;
    using System.IO;

    var stream = new MemoryStream();
    var collection = new StreamCollection<string>(stream);

    collection.Insert("alpha", 0);
    collection.Insert("gamma", 1);
    collection.Insert("beta", 1);

    Console.WriteLine(collection[1]); // beta

    collection.DeleteByPosition(0);

    foreach (var value in collection)
        Console.WriteLine(value);

## How it works

The generic collection delegates its physical storage to an underlying byte-oriented StreamCollection. The indexer deserializes a value from the stored bytes; assignment and insertion serialize the supplied value before writing it to the backing collection.

## Practical notes

- Keep the supplied Stream open while the collection is in use.
- The value type must be supported by the Monsajem serializer.
- Use a MemoryStream for temporary/in-memory scenarios or another suitable stream implementation for your application.
- Add application-level versioning if the serialized stream is persisted and expected to be read by future application versions.
