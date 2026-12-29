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

The program exits with code 0 only when all assertions pass. The random seed is
fixed so a regression is reproducible on local machines and in CI.


## Additional defect-audit checks

The test executable also runs a separate audit pass after the established regression suite. These checks are deliberately diagnostic: they record each failure and continue to the next case, then return a failing exit code so CI can show multiple independent findings.

The audit currently probes:

- Consistent negative/upper index validation across active implementations.
- Preservation of custom comparers by `Copy`, `FromTo`, `ToPointer`, and the implicit array-to-pointer conversion.
- Consistent `BinaryDelete` behavior when a key is absent.
- Tree-array positional-cache initialization after its `ISerializable.SetData` restoration path.
- Clearing references from unused backing-array slots after `Clear` and `DeleteByPosition`.
- Multidimensional `Array.ForEach` behavior for arrays with non-zero lower bounds.
- Empty raw-array `Pop` behavior.

These tests do not alter production array code. Some findings are potential API-contract questions (notably missing-key `BinaryDelete` behavior and reference clearing); their expected behavior should be agreed before deciding whether to fix or revise those tests.
