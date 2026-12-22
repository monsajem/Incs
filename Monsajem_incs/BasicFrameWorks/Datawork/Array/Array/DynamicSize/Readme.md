# DynamicSize.Array<T>

## Purpose

Monsajem_Incs.Collection.Array.ArrayBased.DynamicSize.Array<T> is a resizable, in-memory array implementation. It keeps a logical Length separate from the size of its backing array and grows or contracts the buffer when the configured capacity margin is crossed.

Use it when you need normal indexed access and want the implementation to manage spare capacity for you.

## Construction

    using Monsajem_Incs.Collection.Array.ArrayBased.DynamicSize;

    var items = new Array<int>();       // default MinCount = 500
    var compact = new Array<int>(64);   // custom resize margin
    var seeded = new Array<int>(new[] { 4, 8, 12 }, MinCount: 64);

The constructor parameter MinCount controls the margin around the logical length used to decide when to resize. A larger margin reduces how often the backing array is resized, at the cost of potentially keeping more spare slots.

## Add, insert, access, and remove

    using Monsajem_Incs.Collection.Array.ArrayBased.DynamicSize;

    var scores = new Array<int>(32);

    scores.Insert(10, 0);
    scores.Insert(30, 1);
    scores.Insert(20, 1);

    Console.WriteLine(scores.Length); // 3
    Console.WriteLine(scores[1]);     // 20

    scores[1] = 25;
    scores.DeleteByPosition(0);

    foreach (var score in scores)
        Console.WriteLine(score);

The API follows the base array conventions: Insert(value, position), an integer indexer, Length, and DeleteByPosition(position).

## How resizing works

The implementation tracks:

- Length: the number of live items.
- MinCount: the configured margin.
- MaxLen: the upper capacity threshold.
- MinLen: the lower threshold used when deleting a tail range.

When Length grows beyond MaxLen, the backing array is resized to Length + MinCount. When a tail deletion makes Length smaller than MinLen, the buffer is resized again. This avoids resizing on every single add or remove.

## Filtering and conversion

The implementation provides typed Browse overloads that produce another dynamic array and preserve the current MinCount setting:

    var positive = scores.Browse(value => value > 0);
    var labels = scores.Browse(value => "score:" + value);

It also defines an implicit conversion to T[]. To make that conversion explicit in code:

    int[] snapshot = scores;

The resulting array contains only the logical elements, not the unused capacity.

## Complexity and trade-offs

- Index access and assignment use the backing array and are constant-time.
- Appending is usually constant-time; a resize makes an individual append more expensive, but resizing is amortized across many appends.
- Inserting or deleting in the middle requires shifting elements and is linear in the number of shifted elements.
- The collection is not documented as thread-safe. Use external synchronization for concurrent mutation.

Choose the tree-based implementation in the parent folder when middle insertions and deletions dominate your workload.
