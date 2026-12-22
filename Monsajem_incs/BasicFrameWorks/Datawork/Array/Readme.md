# Monsajem IArray and array implementations

This module contains the framework's array abstractions and several implementations that trade off insertion cost, memory layout, and maximum collection size. The common API is based on the IArray<T> family: access by index, insert values at a position, delete by position, enumerate, and copy ranges.

## When to use each implementation

| Implementation | Namespace | Best fit |
|---|---|---|
| Tree-based | Monsajem_Incs.Collection.Array.TreeBased | Frequent insertion and deletion in the middle of a sequence |
| Dynamic-size | Monsajem_Incs.Collection.Array.ArrayBased.DynamicSize | General in-memory arrays with automatic capacity resizing |
| Huge / segmented | Monsajem_Incs.Collection.Array.ArrayBased.Hyper | Very large sequences split into smaller inner arrays |
| Stream-based | Monsajem_Incs.Collection.Array.ArrayBased.Stream | Arrays whose data is accessed through a stream-backed implementation |

The implementations are not interchangeable in performance characteristics. Pick based on the operation pattern, not only the number of items.

## Common operations

The position argument is the second argument to Insert:

    using Monsajem_Incs.Collection.Array.TreeBased;

    var values = new Array<int>();
    values.Insert(10, 0); // value 10 at index 0
    values.Insert(20, 1);
    values.Insert(15, 1); // insert between 10 and 20

    Console.WriteLine(values[1]); // 15

    values[1] = 17;
    values.DeleteByPosition(1);

    foreach (var value in values)
        Console.WriteLine(value);

The main members used in this example are:

- Length: number of stored elements.
- this[int index]: read or replace an element.
- Insert(value, index): insert an element at an index.
- DeleteByPosition(index): remove the element at an index.
- Enumeration: iterate through the values in sequence order.

## Choosing an implementation

### Tree-based array

Use TreeBased.Array<T> when insertions and deletions occur throughout a large collection. Its AVL tree stores subtree lengths and depths, which allows index-based lookup and balanced updates without shifting all subsequent elements. The expected operation cost is logarithmic in the number of elements.

    using Monsajem_Incs.Collection.Array.TreeBased;

    var timeline = new Array<string>();
    timeline.Insert("start", 0);
    timeline.Insert("finish", 1);
    timeline.Insert("middle", 1);

    Console.WriteLine(timeline[1]); // middle

### Dynamic-size array

Use ArrayBased.DynamicSize.Array<T> for a conventional in-memory sequence that grows and contracts its backing array automatically. See the DynamicSize subfolder for details.

    using Monsajem_Incs.Collection.Array.ArrayBased.DynamicSize;

    var numbers = new Array<int>(128);
    numbers.Insert(7, 0);
    numbers.Insert(11, 1);
    Console.WriteLine(numbers[0] + numbers[1]);

### Huge / segmented array

Use ArrayBased.Hyper.ArrayHuge<T> when one continuously resized backing array is not the desired layout. The implementation divides the logical sequence into inner arrays and locates the appropriate segment for indexed access. It is an in-memory segmented structure; it does not by itself mean disk-backed storage.

    using Monsajem_Incs.Collection.Array.ArrayBased.Hyper;

    var large = new ArrayHuge<long>();
    large.Insert(100, 0);
    large.Insert(300, 1);
    large.Insert(200, 1);

    Console.WriteLine(large[1]); // 200

## Important notes

- The array implementations in this module do not document a general thread-safety guarantee. Synchronize shared instances externally when multiple threads may modify them.
- Use valid indices. An insertion index is normally between 0 and Length; an element access or deletion index must identify an existing element.
- For bulk copies and range operations, prefer the provided array copy/insert methods instead of repeatedly copying individual elements.
- Benchmark with the real mix of reads, appends, middle inserts, and deletes before choosing an implementation.

The specialized implementations and their internal data structures are documented in the subdirectories below this folder.
