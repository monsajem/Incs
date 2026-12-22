# Stream-backed data structures

## Purpose

The Stream folder contains collection types whose values are serialized and stored through a System.IO.Stream. It includes a stream collection, a stream dictionary, a byte collection, and helper methods for exact-length reads.

Use these structures when the application wants the collection abstraction while keeping its serialized data in a stream-backed representation.

## StreamCollection<T>

StreamCollection<T> wraps a stream-backed byte collection and serializes each value when it is inserted or assigned.

    using Monsajem_Incs.Collection;
    using System.IO;

    var stream = new MemoryStream();
    var items = new StreamCollection<string>(stream);

    items.Insert("first", 0);
    items.Insert("second", 1);

    string value = items[1];
    items[0] = "updated";

Keep the underlying stream open for as long as the collection needs to access it. The collection serializes values using the framework serializer, so the values must be supported by that serializer.

## StreamDictionary<TKey,TValue>

StreamDictionary stores values through a stream-backed collection and uses a tree-based array for ordered keys:

    using Monsajem_Incs.Collection;
    using System.IO;

    var stream = new MemoryStream();
    var dictionary = new StreamDictionary<int, string>(stream);

    dictionary.Add(1, "one");
    dictionary.Add(2, "two");
    dictionary[1] = "first";

    Console.WriteLine(dictionary[1]);

The stream dictionary inherits the ordered dictionary behavior. Key types should be comparable.

## Exact-length stream reads

The StreamExtentions namespace contains Fill, which repeatedly reads until the requested number of bytes has been supplied or the stream ends:

    using Monsajem_Incs.Data.StreamExtentions;
    using System.IO;

    byte[] header = new byte[8];
    using var stream = new MemoryStream(new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 });
    stream.Fill(header);

Fill throws when the stream ends before all requested bytes are read. This is useful for parsing fixed-size headers and length-prefixed payloads.

## Notes

- The stream-backed structures serialize data using Monsajem_Incs.Serialization.
- Choose a stream that supports the operations required by the underlying implementation.
- The collection classes do not automatically define a universal persistence format/versioning policy. Add your own version markers if stored data must survive schema changes.
- Keep stream lifetime management in the owning application; do not close a stream while a collection still uses it.
