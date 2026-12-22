# Array base operations and pointer views

## Purpose

The _Base folder contains shared operations used by the array implementations, including copy, shift, action, and pointer-view helpers. One of the important types is IPointerArray<T>, a lightweight indexed view over an existing array or IArray<T>.

Despite its name, IPointerArray<T> is a managed view built from getter delegates. It is not an unmanaged pointer and does not pin memory.

## Create a view

    using Monsajem_Incs.Collection.Array.Base;

    int[] source = { 10, 20, 30, 40 };
    IPointerArray<int> view = source;

    Console.WriteLine(view.Length); // 4
    Console.WriteLine(view[2]);     // 30

A view can also be created from an IArray<T>:

    IPointerArray<int> view2 = myArray;

The view reads through to the underlying source. It does not copy all values at construction time.

## Browse and materialize

    IPointerArray<int> doubled = view.Browse(value => value * 2);
    int[] copy = doubled.ToArray();

Browse creates another view whose indexer applies the selector when an element is read. To materialize the result as a new CLR array, enumerate it or call ToArray.

## Range and composition helpers

IPointerArray includes helpers such as Reverse, SkipPosition, SkipFrom, SkipTo, SkipFirst, SkipLast, Pop, Insert, Browse, Count, and BinaryDelete. Some of these methods return views that describe a different logical range rather than mutating the source.

The semantics are important:
- SkipPosition removes one logical position from the view.
- SkipFrom(position) returns the prefix before that position.
- SkipTo(position) returns the suffix after that position.
- Pop returns the selected value together with a view that excludes it.
- BinaryDelete returns a new view excluding a matching item; it assumes the input is sorted.

## Current implementation caveat

The current operator+ implementation computes the combined length but does not assign that length to the returned IPointerArray object's GetLength field. As a result, concatenated views may report an incorrect Length (typically zero). Do not rely on view concatenation or Insert(IPointerArray) until this is corrected and covered by tests.

Some range helpers also have boundary-sensitive behavior. Validate their result lengths and indexes against test cases before using them in production algorithms.

## When to use it

Use IPointerArray when an API needs a read-only indexed view over an existing collection and avoids an immediate full copy. Use an ordinary array or the full IArray API when mutation, stable ownership, or predictable range operations are required.
