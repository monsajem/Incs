# OneArrayBase internal foundation

## Purpose

OneArrayBase.Array<T,TOwner> is an abstract base for array implementations backed by one CLR array. It provides direct indexed access to the backing array and implements low-level operations for copying array ranges into the backing storage.

FixedSize and MultiplierSize derive from this base.

## What it provides

- A backing T[] field named ar.
- A constructor accepting an existing T[].
- An indexer that reads and writes directly by position.
- Internal methods for exposing the underlying array range and copying data into it.

This layer does not define the complete growth policy. Derived classes decide how Length changes, whether capacity is fixed, and how resizing is performed.

## Use from application code

This class is abstract and its generic owner constraint ties it to a derived implementation. Application code should choose a public concrete array type such as FixedSize.Array<T> or DynamicSize.Array<T> rather than deriving from this internal foundation unless it is extending the framework itself.

## Implementation notes

Because indexed access goes directly to the backing array, callers and derived classes must maintain the invariant that valid positions are within the live logical Length and the backing array capacity. Resizing or moving data is the responsibility of the concrete implementation.
