# StreamDictionary<TKey,TValue>

StreamDictionary combines the ordered key index from the framework's Dictionary implementation with a stream-backed collection for values.

## Example

    using Monsajem_Incs.Collection;
    using System.IO;

    var stream = new MemoryStream();
    var dictionary = new StreamDictionary<int, string>(stream);

    dictionary.Add(10, "ten");
    dictionary.Add(20, "twenty");
    dictionary[10] = "TEN";

    Console.WriteLine(dictionary[10]); // TEN

    if (dictionary.TryGetValue(20, out var value))
        Console.WriteLine(value);

## Storage model

Keys are kept in a tree-based array. Values are serialized into the supplied stream-backed collection. The key index and serialized values must remain aligned, so use the dictionary's Add, Remove, and indexer methods rather than mutating its internal arrays independently.

## Notes

- Keys should be comparable because the inherited dictionary keeps them ordered.
- Values must be supported by the framework serializer.
- Keep the backing Stream open for the lifetime of the dictionary.
- This is a stream-backed dictionary implementation, not a direct replacement for every API member of System.Collections.Generic.Dictionary<TKey,TValue>.
