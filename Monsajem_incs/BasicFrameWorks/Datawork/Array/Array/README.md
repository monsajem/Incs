# Array implementation variants

This folder groups array implementations based on their storage and capacity strategy. The shared abstraction lives in the parent Array module; this directory contains the concrete backing-array variants.

## Available variants

- DynamicSize: public resizable in-memory array with automatic capacity changes.
- FixedSize: public array with a fixed maximum capacity.
- Huge: public segmented array implementation that uses multiple inner arrays.
- MultiplierSize: internal capacity-growth implementation used by the library.
- OneArrayBase: abstract base that stores data in one CLR array and supplies indexed access/copy operations.

## Choosing a variant

Choose DynamicSize when the collection must grow and shrink without an externally fixed capacity. Choose FixedSize when the capacity is known and predictable and overflow should be explicit. Choose Huge when one backing array is not the desired layout for a large logical sequence.

The MultiplierSize and OneArrayBase classes are implementation infrastructure, not public application-facing types in the current source.

For public examples see the individual DynamicSize, FixedSize, and Huge README files. All examples use the common Insert(value, position), Length, indexer, and DeleteByPosition APIs.
