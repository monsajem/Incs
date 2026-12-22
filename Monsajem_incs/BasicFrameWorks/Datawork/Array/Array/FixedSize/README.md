# FixedSize.Array<T>

## Purpose

FixedSize.Array<T> is a fixed-capacity array implementation backed by one CLR array. The capacity is chosen when the array is created and cannot grow automatically.

Use it when the maximum number of items is known in advance and exceeding that limit should produce an explicit OverflowException rather than allocate a larger buffer.

## Create and use a fixed-size array

    using Monsajem_Incs.Collection.Array.ArrayBased.FixedSize;

    var values = new Array<int>(capacity: 3);

    values.Insert(10, 0);
    values.Insert(20, 1);
    values.Insert(30, 2);

    Console.WriteLine(values.IsFull); // true

    values.DeleteByPosition(1);
    values.Insert(25, 1);

The implementation also accepts an existing array:

    int[] buffer = new int[10];
    var items = new Array<int>(buffer, Length: 0);

The Length argument identifies how many slots in the supplied array are considered live elements. Pass a valid length no greater than the backing array capacity.

## Behavior

- IsFull indicates whether Length equals the maximum capacity.
- Insertions that exceed the capacity throw OverflowException.
- DeleteFrom adjusts the logical Length; the unused trailing memory remains allocated.
- MakeSameNew creates another fixed-size array with the same backing capacity.

## Trade-offs

Indexed access is direct array access. Insertions and deletions at a position still need to move elements, so middle edits are linear in the number of shifted elements. The main advantage is predictable allocation and no automatic growth.

Do not attempt to insert beyond the configured capacity. If capacity must change at runtime, use DynamicSize.Array<T>.
