# B+ tree based array

## Purpose

`Monsajem_Incs.Collection.Array.BTreeBased.Array<T>` is an indexable sequence implemented as a B+ tree. Values are stored in leaf nodes only. Internal nodes contain child references and subtree element counts, so an index can be resolved by descending through the tree rather than scanning or shifting the entire collection.

The leaves are linked in both directions. This keeps enumeration in sequence order and avoids walking back through the internal tree between adjacent values.

## Basic usage

```csharp
using Monsajem_Incs.Collection.Array.BTreeBased;

var values = new Array<int>();

values.Insert(10, 0);
values.Insert(30, 1);
values.Insert(20, 1);

Console.WriteLine(values.Length); // 3
Console.WriteLine(values[0]);     // 10
Console.WriteLine(values[1]);     // 20
Console.WriteLine(values[2]);     // 30

values[1] = 21;
values.DeleteByPosition(0);

foreach (var value in values)
    Console.WriteLine(value);
```

The array can also be initialized from an existing sequence:

```csharp
var values = new Array<int>(new[] { 2, 4, 6, 8 });
Console.WriteLine(values[2]); // 6
```

## Node capacity

The default node capacity is 32. It is the maximum number of values in a leaf and the maximum number of children in an internal node.

A different capacity can be selected when constructing the array:

```csharp
var values = new Array<int>(nodeCapacity: 64);
```

The capacity must be at least 4. Nodes split when they exceed capacity; after deletion, under-filled nodes borrow from a sibling or merge with it. The root is contracted when it has only one child.

## Operations and complexity

- Indexer get/set: tree descent by subtree counts.
- Insert(value, position): locate the target leaf, insert locally, then split/rebalance as needed.
- DeleteByPosition(position): locate the target leaf, remove locally, then borrow/merge as needed.
- BinaryInsert/BinaryDelete/BinarySearch: comparer-based operations for arrays maintained in comparer-sorted order.
- Enumeration: traverse the linked leaves in sequence order.
- Copy, range operations, and pointer access: inherited from the common `Base.IArray<T, TArray>` abstraction.

For node capacity `B`, indexed access and positional insertion/deletion visit a tree of height `O(log_B(n))`. A node performs at most `B` local list operations, so the work per level is bounded by the configured capacity. Enumeration is `O(n)`.

A full-range BinarySearch descends using each child subtree's last value and then performs a lower-bound search in the selected leaf. As with the other array implementations, BinarySearch requires the logical sequence to be sorted according to `Comparer`.

## Design notes

- This implementation is independent of `Array/Tree`; it does not reuse or modify the AVL nodes or balancing code.
- All values are held in leaves. Branch nodes contain navigation metadata only.
- Subtree counts support positional indexing even when the values are not sorted.
- The linked leaf chain supports efficient sequential enumeration.
- The class uses the common array abstraction, so inherited range/copy/pointer APIs remain available.
- Like the other array implementations, it does not provide built-in synchronization for concurrent writers.
