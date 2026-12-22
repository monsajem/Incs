# Ordered Dictionary

## Purpose

The Collection.Dictionary<TKey,TValue> class is an ordered dictionary backed by two aligned array instances: one stores keys and the other stores values. Keys are kept in comparer order, and a key's position in the key array is also the position of its value in the values array.

Use this implementation when you need key lookup together with ordered traversal and want to choose the underlying array types.

## Construct a dictionary

    using Monsajem_Incs.Collection;
    using Monsajem_Incs.Collection.Array.TreeBased;

    var keys = new Array<int>();
    var values = new Array<string>();

    var dictionary = new Dictionary<int, string>(keys, values);

    dictionary.Add(10, "ten");
    dictionary.Add(30, "thirty");
    dictionary.Add(20, "twenty");

    Console.WriteLine(dictionary[20]); // twenty

    dictionary[20] = "twenty updated";
    dictionary.Remove(10);

    if (dictionary.TryGetValue(30, out var value))
        Console.WriteLine(value);

## Enumeration

The generic enumerator yields KeyValuePair<TKey,TValue> entries in key order:

    foreach (var item in dictionary)
        Console.WriteLine(item.Key + ": " + item.Value);

The implementation's non-generic IEnumerable.GetEnumerator currently throws NotImplementedException. Use generic enumeration through the concrete generic dictionary type.

## Important behavior

- Keys must be supported by the comparer used by the underlying key array. Comparable primitive and string keys are common choices.
- Add throws if the key already exists.
- AddIfNotExist returns false for an existing key and true when a new key/value pair was inserted.
- The indexer by key throws when the key is not present; use TryGetValue for optional lookup.
- The indexer by integer position accesses the key/value pair at that ordered position.
- Keys and Values are public array properties. Keep their lengths and ordering aligned if they are replaced or modified.

## Current limitations

The internal Clear method is not implemented. Do not rely on Clear until the implementation is completed. This concrete type is not a drop-in replacement for every member of System.Collections.Generic.Dictionary<TKey,TValue>.
