# MultiplierSize internal array

## Purpose

This folder contains the internal MultiplierSize array implementation. It inherits the OneArrayBase storage model and grows its backing CLR array when the logical length exceeds the current maximum.

The type is declared internal in the current source. It is an implementation component for the library and is not intended to be constructed directly by application code.

## Capacity policy

The implementation maintains MinLen and MaxLen thresholds. When additions take Length above MaxLen, it computes a new capacity based on the current length plus a growth margin and resizes the backing array. When DeleteFrom reduces the logical length below MinLen, it shrinks the backing array.

It also provides Browse overloads and an implicit conversion to T[] that copies only the logical elements.

## Application guidance

Use the public DynamicSize.Array<T> or another public array implementation for application code. Those types provide the supported constructors and public API.

The multiplier implementation is useful as a reference when changing capacity policy internally. Any changes should be benchmarked with append-heavy and delete-heavy workloads and tested for transitions around MinLen and MaxLen.
