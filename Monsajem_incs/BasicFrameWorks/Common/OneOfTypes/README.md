# OneOfTypes<T1,T2>

## Current status

The current source file declares an empty generic class named OneOfTypes<T1,T2> in the Monsajem_Incs namespace. It has no constructors, fields, properties, methods, discriminator, or conversion operators.

Because the type currently has no behavior, there is no meaningful example for choosing between T1 and T2, reading the selected value, or pattern-matching on its active type.

## Intended design space

A two-type union normally needs at least:

- A way to construct the instance from either T1 or T2.
- A discriminator indicating which alternative is active.
- A safe way to read the selected value.
- Defined behavior for equality, serialization, and default/uninitialized instances.

Those capabilities are not implemented in the current file. Use ordinary application types or an existing union implementation until this class is completed. This README intentionally does not present a fictitious API.
