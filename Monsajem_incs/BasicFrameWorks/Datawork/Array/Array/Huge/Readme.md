# Huge / Hyper segmented array

## Purpose

This folder contains ArrayHuge<T> and the segmented implementation in the Monsajem_Incs.Collection.Array.ArrayBased.Hyper namespace.

The data structure presents one logical indexed sequence while storing the values in multiple inner arrays. A top-level dynamic array records each segment's starting logical position. Indexed access locates the segment by binary search and then indexes within that segment.

This is an in-memory segmented array. It is not a disk-backed database or a memory-mapped file abstraction.

## Basic usage

    using Monsajem_Incs.Collection.Array.ArrayBased.Hyper;

    var values = new ArrayHuge<int>();

    values.Insert(10, 0);
    values.Insert(30, 1);
    values.Insert(20, 1);

    Console.WriteLine(values.Length); // 3
    Console.WriteLine(values[1]);     // 20

    values[1] = 25;
    values.DeleteByPosition(0);

    foreach (var value in values)
        Console.WriteLine(value);

ArrayHuge<T> is a convenience subclass with preconfigured segmentation values. When you need to tune the layout, construct the general Array<T> type:

    using Monsajem_Incs.Collection.Array.ArrayBased.Hyper;

    // MinCount: target inner-segment size.
    // Sub and MinSub: control whether deeper nested segments are used.
    var tuned = new Array<int>(500, 20, 10);

## Segmentation and maintenance

The implementation stores segment descriptors containing:

- FromPos: the first logical index covered by the segment.
- ar: the inner array that stores that segment's values.

The top-level index searches for the segment whose FromPos is at or immediately before the requested position. Inserting into a full segment can split it; deleting values can cause underfilled neighboring segments to merge or empty segments to be removed.

The inner-array factory (MakeInner) selects either fixed-size arrays or nested segmented arrays based on the constructor options.

## When to use it

Consider this implementation when a single large contiguous backing array is undesirable and the workload involves a very large number of indexed values. For smaller collections, a normal dynamic array is simpler. For frequent middle edits, benchmark it against the AVL tree implementation.

## Notes

- ArrayHuge<T> uses the library's default segmentation parameters; tune the general Array<T> only after benchmarking representative data.
- The current implementation keeps segment data in inner array implementations; it does not automatically persist data to disk.
- Use valid logical indices and synchronize shared instances externally if multiple threads may mutate them.
