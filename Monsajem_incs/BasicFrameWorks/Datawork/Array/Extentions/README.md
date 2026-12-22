# Array extension methods

## Purpose

Extentions contains helper methods for CLR arrays and framework array types. The methods cover multi-dimensional iteration, insertion/removal, slicing, stack-like pop operations, and binary insertion/deletion for already sorted arrays.

The namespace is Monsajem_Incs.Collection.Array.

## Insert into an array

    using Monsajem_Incs.Collection.Array;

    int[] values = { 10, 30 };
    values = Extentions.Insert(values, 20, 1);

    // values: 10, 20, 30

The positional overload inserts one value at the requested index. Other overloads append multiple values or insert an enumerable/range.

## Sorted arrays: binary insertion and deletion

BinaryInsert and BinaryDelete require the array to be sorted according to the default comparer or the comparer supplied to the overload:

    using Monsajem_Incs.Collection.Array;

    int[] sorted = { 10, 30, 50 };
    _ = Extentions.BinaryInsert(ref sorted, 40);
    _ = Extentions.BinaryDelete(ref sorted, 30);

    // sorted: 10, 40, 50

Binary search finds the insertion/removal position in logarithmic comparisons, but insertion and deletion still move elements in the CLR array. The total data movement is therefore linear in the number of following elements.

## Slice and stack helpers

    int[] values = { 1, 2, 3, 4, 5 };

    int[] tail = Extentions.From(values, 2); // 3, 4, 5
    int[] first = Extentions.To(values, 1);  // 1, 2

    int[] removed = Extentions.PopTo(ref values, 1); // removes first two

From and To return new arrays. Pop helpers return the removed values and modify the supplied array when called through their ref overloads.

## Multi-dimensional iteration

ForEach can visit every index in a System.Array, including multi-dimensional arrays:

    using Monsajem_Incs.Collection.Array;

    Array matrix = new int[2, 3];
    matrix.ForEach(index =>
    {
        Console.WriteLine(index[0] + "," + index[1]);
    });

The callback receives the index coordinates, not the element value. Use GetValue(index) when the value itself is needed.

## Important notes

- BinaryInsert/BinaryDelete assume sorted input. They do not sort the array first.
- From/To and the range helpers allocate copies; they are not zero-copy views.
- Insertion and deletion shift elements and can be costly for large arrays.
- Validate indexes and ranges before calling low-level helpers.
- The API includes both extension-style and ref-array overloads. Check the exact overload to understand whether the original array reference is updated.
