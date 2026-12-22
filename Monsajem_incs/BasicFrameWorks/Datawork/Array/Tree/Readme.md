# Tree-based array

## Purpose

The Monsajem_Incs.Collection.Array.TreeBased.Array<T> class implements an indexable sequence using an AVL-balanced binary search tree. The in-order traversal of the tree is the logical array order.

Unlike a conventional contiguous array, inserting or deleting an element does not require shifting every later item. Each node stores subtree lengths for index navigation and subtree depths for balancing.

## Basic usage

    using Monsajem_Incs.Collection.Array.TreeBased;

    var values = new Array<int>();

    // Insert(value, position)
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

You can also initialize the array from an existing sequence:

    var ordered = new Array<int>(new[] { 2, 4, 6, 8 });
    Console.WriteLine(ordered[2]); // 6

## How indexed access works

Each node records the number of values in its left and right subtrees (BeforeLen and NextLen). To find an index, the implementation compares the requested position with the left subtree length and descends into the relevant child. This makes indexed lookup logarithmic while the tree remains balanced.

The public operations include:

- this[int position]: get or set by logical index.
- Insert(value, position): insert at a logical index.
- DeleteByPosition(position): remove by logical index.
- BinaryInsert(value): find the sorted insertion position using the configured comparer and insert.
- BinaryDelete(value): find and remove a value by comparison.
- Enumeration: traverse the values in sequence order.

## AVL balancing

After an insertion or deletion, the implementation updates subtree lengths and depths on the path back to the root. When a node's balance factor is outside the AVL range, it performs the required single or double rotation.

The source-level fields such as Holder, Next, Before, NextLen, BeforeLen, NextDeep, and BeforeDeep support parent/child navigation, index calculation, and balancing.

## Complexity

For a balanced tree, indexed access, insertion, and deletion are logarithmic in the number of elements. Enumeration is linear in the number of elements. This is especially useful when a collection is frequently edited in the middle.

A dynamic contiguous array is usually a better choice when appends and indexed reads dominate and middle edits are rare.

## Practical guidance

- The constructor from an array preserves the supplied sequence order; it does not sort the values automatically.
- Use BinaryInsert and BinaryDelete only when the sequence is maintained in comparer order.
- Use Insert(value, position) for positional editing regardless of value ordering.
- Do not assume thread safety for concurrent readers and writers; synchronize access externally.
- Debug builds include internal consistency checks intended to help detect broken parent links, incorrect subtree sizes, and AVL-balance errors.
