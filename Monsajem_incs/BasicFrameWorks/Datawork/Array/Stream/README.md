# StreamBased array status

## Current source status

The Array_.cs file in this folder currently contains only commented-out code. The proposed Monsajem_Incs.Collection.Array.StreamBased.Array<T> implementation is therefore not an active, buildable public type in the current revision.

The commented design sketches two storage modes:
- Fixed-size unmanaged-style values stored at a fixed byte offset in a data stream.
- Variable-size serialized values stored in a data stream with a separate address/length stream.

However, the implementation's insert, delete, and MakeSameNew members are marked NotImplementedException in the commented source, and the entire class is commented out.

## What to use today

For stream-backed generic values, use the implemented StreamCollection<T> in the sibling Stream folder:

    using Monsajem_Incs.Collection;
    using System.IO;

    var data = new MemoryStream();
    var items = new StreamCollection<string>(data);

    items.Insert("first", 0);
    items.Insert("second", 1);

    string value = items[0];

StreamCollection serializes values through the library serializer and delegates physical storage to its stream-backed collection implementation.

Do not reference Array.StreamBased.Array<T> in application code until an active implementation is added and tested.
