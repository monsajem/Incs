# Array core regression tests

This is a non-interactive regression harness for the shared array API under
`Monsajem_incs/BasicFrameWorks/Datawork/Array/_Base`.

The same scenarios run against every public, active array implementation:

- `Array.Base.DynamicArray<T>` (delegate-backed adapter).
- `Array.TreeBased.Array<T>`.
- `Array.ArrayBased.DynamicSize.Array<T>`.
- `Array.ArrayBased.FixedSize.Array<T>`.
- `Array.ArrayBased.Hyper.Array<T>` with small segment sizes to exercise segment boundaries.
- `Array.ArrayBased.Hyper.ArrayHuge<T>`.

The suite covers common insert/delete/indexer behavior, range creation and
extraction, copy operations, shifts and rotations, sorted-array operations,
`IPointerArray<T>` views, `AsQueryable()`, and deterministic randomized
comparison against `List<int>`.

`ArrayBased.MultiplierSize` and `ArrayBased.OneArrayBase` are internal or
abstract implementation infrastructure rather than independent public array
types. `Array.StreamBased.Array<T>` is currently commented out in the source
and is not an active implementation, so neither is instantiated as a public
array in this harness.

## Run

```bash
dotnet run --project Tests/Datawork/ArrayCore/ArrayCore.csproj --configuration Debug
dotnet run --project Tests/Datawork/ArrayCore/ArrayCore.csproj --configuration Release
```

The program exits with code 0 only when both the regression suite and the
extended contract audit pass. Audit cases run independently so multiple defects
are reported in one execution, but any finding fails the process. The random
seed is fixed so a regression is reproducible on local machines and in CI.

## No-op and clamped boundary contract

The harness verifies these API rules against all six active implementations and
the raw-array extension methods:

- Range reads clamp to the available range: negative starts become zero,
  ends beyond the array become the last element, and non-overlapping/reversed
  ranges produce an empty result.
- `First(count)` and `Last(count)` clamp the count to `[0, Length]`.
- Range deletion and extraction mutate or return only the intersection with
  the array. A range with no intersection is a no-op.
- Zero-length copy, insertion, and shift operations do not validate otherwise
  unused positions and do not mutate the source or destination.
- Skipping a position outside an `IPointerArray<T>` leaves the view unchanged.
- Missing-key `BinaryDelete` returns the negative insertion index; missing-key
  `BinaryPop` returns `default`; missing-key `BinaryUpdate` returns the
  negative old index and `NewIndex == -1`. All leave the data unchanged.
- Empty raw-array `Pop` returns `default` without mutation.
- Multidimensional `Array.ForEach` uses each dimension's actual lower bound and rejects exclusive ends beyond the array's upper bound.

Null collections and negative operation lengths remain invalid arguments. A
single-element indexer access or item deletion still requires an existing
position. Ref-returning `first()` and `Last()` cannot provide a valid reference
for an empty array, so they retain their empty-array failure behavior.



## Extended contract audit

After the shared regression suite, the test executable verifies additional
correctness and resource-lifetime contracts. Every case is reported separately;
any failed case makes the process exit non-zero, including in CI.

The audit currently probes:

- Consistent negative/upper index validation across active implementations.
- Preservation of custom comparers by `Copy`, `FromTo`, `ToPointer`, and the implicit array-to-pointer conversion.
- Consistent `BinaryDelete` behavior when a key is absent.
- Tree-array positional-cache initialization after its `ISerializable.SetData` restoration path.
- Clearing references from unused backing-array slots after `Clear` and `DeleteByPosition`.
- Multidimensional `Array.ForEach` behavior for arrays with non-zero lower bounds.
- Empty raw-array `Pop` behavior.

The audit is intentionally part of the blocking regression contract. It guards
comparer propagation, serialization-cache restoration, release of references
from unused storage, and consistent indexer bounds behavior so these defects
cannot silently return.
