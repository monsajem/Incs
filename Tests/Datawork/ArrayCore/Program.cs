using System;
using System.Collections.Generic;
using System.Linq;
using Monsajem_Incs.Collection.Array.Base;
using Monsajem_Incs.Serialization;
using ArrayUtilities = Monsajem_Incs.Collection.Array.Extentions;

using CoreArray = Monsajem_Incs.Collection.Array.Base.IArray<int>;
using DelegateArray = Monsajem_Incs.Collection.Array.Base.DynamicArray<int>;
using TreeArray = Monsajem_Incs.Collection.Array.TreeBased.Array<int>;
using DynamicSizeArray = Monsajem_Incs.Collection.Array.ArrayBased.DynamicSize.Array<int>;
using FixedSizeArray = Monsajem_Incs.Collection.Array.ArrayBased.FixedSize.Array<int>;
using HugeArray = Monsajem_Incs.Collection.Array.ArrayBased.Hyper.Array<int>;
using HugeArrayDefault = Monsajem_Incs.Collection.Array.ArrayBased.Hyper.ArrayHuge<int>;

internal static class Program
{
    private static int _assertions;
    private static readonly List<string> _auditFailures = new();

    private static readonly (string Name, Func<CoreArray> Create)[] Implementations =
    {
        ("Base.DynamicArray<T>", CreateDelegateArray),
        ("TreeBased.Array<T>", () => new TreeArray()),
        ("ArrayBased.DynamicSize.Array<T>", () => new DynamicSizeArray(4)),
        ("ArrayBased.FixedSize.Array<T>", () => new FixedSizeArray(512)),
        ("ArrayBased.Hyper.Array<T>", () => new HugeArray(16, 4, 2)),
        ("ArrayBased.Hyper.ArrayHuge<T>", () => new HugeArrayDefault())
    };

    private static int Main(string[] args)
    {
        try
        {
            foreach (var implementation in Implementations)
            {
                Console.WriteLine($"[RUN] {implementation.Name}");

                RunCoreOperations(implementation.Create);
                RunCoreEdgeCases(implementation.Create);
                RunNoOpBoundaryContracts(implementation.Create);
                RunShiftOperations(implementation.Create);
                RunBinaryOperations(implementation.Create);
                RunPointerOperations(implementation.Create);
                RunQueryableOperations(implementation.Create);
                RunRandomizedOperations(implementation.Create);

                Console.WriteLine($"[PASS] {implementation.Name}");
            }

            RunFixedSizeCapacityGuard();
            RunArrayExtensionOperations();
            RunEnumerableHelperEdgeCases();
            RunKnownDefectAudit();

            if (_auditFailures.Count > 0)
            {
                var auditSummary =
                    $"Array audit found {_auditFailures.Count} pending issue(s): " +
                    string.Join(" | ", _auditFailures);

                throw new InvalidOperationException(auditSummary);
            }

            Console.WriteLine($"All array-core tests passed. Assertions: {_assertions}.");
            return 0;
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine("[FAIL] Array-core tests failed.");
            Console.Error.WriteLine(exception);
            return 1;
        }
    }

    private static CoreArray CreateDelegateArray()
    {
        var storage = new List<int>();
        var array = new DelegateArray();

        array._GetItem = position => storage[position];
        array._SetItem = (position, value) => storage[position] = value;
        array._insert = (value, position) =>
        {
            storage.Insert(position, value);
            array.Length = storage.Count;
        };
        array._DeleteByPosition = position =>
        {
            storage.RemoveAt(position);
            array.Length = storage.Count;
        };
        array.MakeSameNew = CreateDelegateArray;

        return array;
    }

    private static CoreArray CreateWithValues(Func<CoreArray> create, params int[] values)
    {
        var array = create();
        array.Insert(values);
        return array;
    }

    private static void RunCoreOperations(Func<CoreArray> create)
    {
        var array = create();
        Check(array.Length == 0, "A new array must be empty.");
        Check(array.ElementType == typeof(int), "ElementType must describe the array element type.");
        AssertSequence(array, Array.Empty<int>(), "Empty array");

        array.Insert(new[] { 1, 3, 5, 7, 9 });
        array.Insert(2, 1);
        array.Insert(11);
        array[3] = 4;

        var expected = new[] { 1, 2, 3, 4, 7, 9, 11 };
        AssertSequence(array, expected, "Insert, append and indexer");

        var copy = array.Copy();
        AssertSequence(copy, expected, "Copy");
        copy[0] = 100;
        Check(array[0] == 1, "Copy must not share mutable element storage with its source.");

        AssertSequence(array.From(2), new[] { 3, 4, 7, 9, 11 }, "From");
        AssertSequence(array.To(3), new[] { 1, 2, 3, 4 }, "To");
        AssertSequence(array.FromTo(2, 4), new[] { 3, 4, 7 }, "FromTo");
        AssertSequence(array.First(3), new[] { 1, 2, 3 }, "First range");
        AssertSequence(array.Last(2), new[] { 9, 11 }, "Last range");

        Check(array.First().Value == 1, "First() must return the first item.");
        Check(array.First(value => value > 4).Value == 7, "First(predicate) must return the first matching item.");
        Check(array.Last().Value == 11, "Last() must return the last item.");
        Check(array.Last(value => value < 11).Value == 9, "Last(predicate) must return the last matching item.");

        var mapped = array.Browse(value => value * 10);
        AssertSequence(mapped, new[] { 10, 20, 30, 40, 70, 90, 110 }, "Browse selector");

        var filtered = array.Browse((Func<int, bool>)(value => value % 2 == 1));
        AssertSequence(filtered, new[] { 1, 3, 7, 9, 11 }, "Browse predicate");
        Check(array.Count(value => value >= 7) == 3, "Count(predicate) must count matching values.");

        var sum = 0;
        array.Browse((Action<int>)(value => sum += value));
        Check(sum == 37, "Browse(visitor) must visit every value exactly once.");

        var copiedToClr = new int[7];
        array.CopyTo(1, copiedToClr, 2, 3);
        AssertSequence(copiedToClr, new[] { 0, 0, 2, 3, 4, 0, 0 }, "CopyTo CLR array");

        var copyDestination = create();
        copyDestination.Insert(Enumerable.Repeat(-1, 7).ToArray());
        array.CopyTo(1, copyDestination, 2, 3);
        AssertSequence(copyDestination, new[] { -1, -1, 2, 3, 4, -1, -1 }, "CopyTo another IArray");

        var copyFromTarget = CreateWithValues(create, 0, 0, 0, 0);
        copyFromTarget.CopyFrom(1, new[] { 10, 11, 12, 13 }, 1, 2);
        AssertSequence(copyFromTarget, new[] { 0, 11, 12, 0 }, "CopyFrom CLR array");

        var source = new DynamicSizeArray(4);
        source.Insert(new[] { 10, 20, 30, 40 });
        var insertionTarget = CreateWithValues(create, 1, 2, 3, 4);
        insertionTarget.Insert(2, source, 1, 2);
        AssertSequence(insertionTarget, new[] { 1, 2, 20, 30, 3, 4 }, "Insert IArray range");

        var enumerableTarget = CreateWithValues(create, 1, 4);
        enumerableTarget.Insert(1, (IEnumerable<int>)new List<int> { 2, 3 });
        AssertSequence(enumerableTarget, new[] { 1, 2, 3, 4 }, "Insert IEnumerable at position");

        var arrayRangeTarget = CreateWithValues(create, 1, 4);
        arrayRangeTarget.Insert(1, new[] { 2, 3 });
        AssertSequence(arrayRangeTarget, new[] { 1, 2, 3, 4 }, "Insert CLR array at position");

        var dropped = array.Copy();
        dropped.DropFromInsertTo(1, 4);
        AssertSequence(dropped, new[] { 1, 3, 4, 7, 2, 9, 11 }, "DropFromInsertTo");

        var popped = array.Copy();
        Check(popped.Pop(1) == 2, "Pop(position) must return the removed item.");
        AssertSequence(popped, new[] { 1, 3, 4, 7, 9, 11 }, "Pop(position)");
        Check(popped.Pop() == 11, "Pop() must return the last item.");
        AssertSequence(popped, new[] { 1, 3, 4, 7, 9 }, "Pop()");

        var poppedRange = array.Copy();
        var range = poppedRange.PopFromTo(1, 3);
        AssertSequence(range, new[] { 2, 3, 4 }, "PopFromTo returned range");
        AssertSequence(poppedRange, new[] { 1, 7, 9, 11 }, "PopFromTo remaining values");

        var poppedFrom = array.Copy();
        AssertSequence(poppedFrom.PopFrom(4), new[] { 7, 9, 11 }, "PopFrom returned range");
        AssertSequence(poppedFrom, new[] { 1, 2, 3, 4 }, "PopFrom remaining values");

        var poppedTo = array.Copy();
        AssertSequence(poppedTo.PopTo(2), new[] { 1, 2, 3 }, "PopTo returned range");
        AssertSequence(poppedTo, new[] { 4, 7, 9, 11 }, "PopTo remaining values");

        var deleted = array.Copy();
        deleted.DeleteByPosition(2);
        AssertSequence(deleted, new[] { 1, 2, 4, 7, 9, 11 }, "DeleteByPosition");
        deleted.DeleteFromTo(1, 2);
        AssertSequence(deleted, new[] { 1, 7, 9, 11 }, "DeleteFromTo");
        deleted.DeleteTo(0);
        AssertSequence(deleted, new[] { 7, 9, 11 }, "DeleteTo");
        deleted.DeleteFrom(1);
        AssertSequence(deleted, new[] { 7 }, "DeleteFrom");
        deleted.Clear();
        AssertSequence(deleted, Array.Empty<int>(), "Clear");
    }

    private static void RunCoreEdgeCases(Func<CoreArray> create)
    {
        var ranged = CreateWithValues(create, 1, 4);
        ranged.Insert(1, (IEnumerable<int>)new[] { 10, 20, 30, 40 }, 1, 2);
        AssertSequence(ranged, new[] { 1, 20, 30, 4 }, "Insert IEnumerable range uses zero-based source index");

        var enumerations = 0;
        IEnumerable<int> SingleUseValues()
        {
            enumerations++;
            if (enumerations > 1)
                throw new InvalidOperationException("This enumerable may only be enumerated once.");
            yield return 7;
            yield return 8;
        }

        var oneShot = CreateWithValues(create, 1, 4);
        oneShot.Insert(1, SingleUseValues());
        AssertSequence(oneShot, new[] { 1, 7, 8, 4 }, "Insert single-use IEnumerable");
        Check(enumerations == 1, "Insert(IEnumerable) must enumerate its source exactly once.");

        var selfInsert = CreateWithValues(create, 1, 2, 3);
        selfInsert.Insert(1, selfInsert, 0, 3);
        AssertSequence(selfInsert, new[] { 1, 1, 2, 3, 2, 3 }, "Insert an array into itself");

        var emptyRanges = CreateWithValues(create, 1, 2, 3);
        AssertSequence(emptyRanges.From(emptyRanges.Length), Array.Empty<int>(), "From(Length)");
        AssertSequence(emptyRanges.To(-1), Array.Empty<int>(), "To(-1)");
        AssertSequence(emptyRanges.FromTo(2, 1), Array.Empty<int>(), "FromTo empty range");
        AssertSequence(emptyRanges.First(0), Array.Empty<int>(), "First(0)");
        AssertSequence(emptyRanges.Last(0), Array.Empty<int>(), "Last(0)");
        emptyRanges.DeleteFrom(emptyRanges.Length);
        emptyRanges.DeleteTo(-1);
        emptyRanges.DeleteFromTo(1, 0);
        AssertSequence(emptyRanges, new[] { 1, 2, 3 }, "Empty deletion ranges are no-ops");
        AssertSequence(emptyRanges.PopFromTo(1, 0), Array.Empty<int>(), "PopFromTo empty range");
        AssertSequence(emptyRanges, new[] { 1, 2, 3 }, "PopFromTo empty range does not mutate");

        AssertSequence(emptyRanges.From(-1), new[] { 1, 2, 3 }, "From negative clamps to zero");
        AssertSequence(emptyRanges.To(3), new[] { 1, 2, 3 }, "To past end clamps to last item");
        AssertSequence(emptyRanges.FromTo(2, 0), Array.Empty<int>(), "Reversed FromTo is empty");
        AssertSequence(emptyRanges.First(4), new[] { 1, 2, 3 }, "First past end clamps to full array");
        AssertSequence(emptyRanges.Last(-1), Array.Empty<int>(), "Last negative count is empty");
        emptyRanges.DeleteFrom(-1);
        AssertSequence(emptyRanges, Array.Empty<int>(), "DeleteFrom negative clears from beginning");
        emptyRanges = CreateWithValues(create, 1, 2, 3);
        emptyRanges.DeleteFromTo(2, 0);
        AssertSequence(emptyRanges, new[] { 1, 2, 3 }, "Reversed DeleteFromTo is a no-op");
        CheckThrows<ArgumentOutOfRangeException>(() => emptyRanges.Insert(4, 9), "Insert past end");
        CheckThrows<ArgumentOutOfRangeException>(() => emptyRanges.CopyTo(0, new int[2], 0, 4), "CopyTo source range past end");

        var invalidShift = CreateWithValues(create, 0, 1, 2, 3, 4);
        CheckThrows<ArgumentOutOfRangeException>(() => invalidShift.shiftEnd(1, 3, 4), "Shift count greater than range");
        AssertSequence(invalidShift, new[] { 0, 1, 2, 3, 4 }, "Invalid shift leaves array unchanged");

        var segmented = create();
        var longValues = Enumerable.Range(0, 96).ToArray();
        segmented.Insert(longValues);
        segmented.DeleteFrom(37);
        AssertSequence(segmented, longValues.Take(37), "DeleteFrom removes every trailing segment");
        segmented.Clear();
        AssertSequence(segmented, Array.Empty<int>(), "Clear removes every segment");
        segmented.Insert(new[] { 100, 101 });
        AssertSequence(segmented, new[] { 100, 101 }, "Insert after Clear");
    }


    private static void RunNoOpBoundaryContracts(Func<CoreArray> create)
    {
        var original = new[] { 11, 22, 33 };
        var array = CreateWithValues(create, original);

        AssertSequence(array.From(-100), original, "From below zero clamps to first element");
        AssertSequence(array.From(100), Array.Empty<int>(), "From beyond end is empty");
        AssertSequence(array.To(-100), Array.Empty<int>(), "To below zero is empty");
        AssertSequence(array.To(100), original, "To beyond end clamps to last element");
        AssertSequence(array.FromTo(-100, 1), new[] { 11, 22 }, "FromTo clamps lower boundary");
        AssertSequence(array.FromTo(1, 100), new[] { 22, 33 }, "FromTo clamps upper boundary");
        AssertSequence(array.FromTo(100, 200), Array.Empty<int>(), "FromTo entirely beyond end is empty");
        AssertSequence(array.FromTo(-200, -100), Array.Empty<int>(), "FromTo entirely before start is empty");
        AssertSequence(array.First(-1), Array.Empty<int>(), "First negative count is empty");
        AssertSequence(array.First(100), original, "First overlong count clamps to full array");
        AssertSequence(array.Last(-1), Array.Empty<int>(), "Last negative count is empty");
        AssertSequence(array.Last(100), original, "Last overlong count clamps to full array");

        var destination = CreateWithValues(create, 7);
        array.CopyTo(-100, new int[0], 100, 0);
        array.CopyTo(-100, destination, 100, 0);
        destination.CopyFrom(-100, Array.Empty<int>(), 100, 0);
        AssertSequence(destination, new[] { 7 }, "Zero-length copy operations do not validate or mutate ranges");

        array.Insert(int.MaxValue, array, int.MaxValue, 0);
        array.Insert(int.MaxValue, Array.Empty<int>(), int.MaxValue, 0);
        array.Insert(int.MaxValue, (IEnumerable<int>)Array.Empty<int>());
        array.Insert(int.MaxValue, (IEnumerable<int>)new[] { 1, 2 }, int.MaxValue, 0);
        AssertSequence(array, original, "Zero-length insert operations do not validate or mutate ranges");

        var shiftTarget = CreateWithValues(create, original);
        shiftTarget.shiftEnd(-1, int.MaxValue, 0);
        shiftTarget.shiftBegin(-1, int.MaxValue, 0);
        shiftTarget.shiftRollEnd(-1, int.MaxValue, 0);
        shiftTarget.shiftRollBegin(-1, int.MaxValue, 0);
        AssertSequence(shiftTarget.shiftExtraEnd(-1, int.MaxValue, 0), Array.Empty<int>(), "Zero shiftExtraEnd returns empty");
        AssertSequence(shiftTarget.shiftExtraBegin(-1, int.MaxValue, 0), Array.Empty<int>(), "Zero shiftExtraBegin returns empty");
        AssertSequence(shiftTarget, original, "Zero-count shifts do not mutate the array");

        var deleteFrom = CreateWithValues(create, original);
        deleteFrom.DeleteFrom(-100);
        AssertSequence(deleteFrom, Array.Empty<int>(), "DeleteFrom before start clears all");
        deleteFrom = CreateWithValues(create, original);
        deleteFrom.DeleteFrom(100);
        AssertSequence(deleteFrom, original, "DeleteFrom beyond end is a no-op");

        var deleteTo = CreateWithValues(create, original);
        deleteTo.DeleteTo(-100);
        AssertSequence(deleteTo, original, "DeleteTo before start is a no-op");
        deleteTo.DeleteTo(100);
        AssertSequence(deleteTo, Array.Empty<int>(), "DeleteTo beyond end clears all");

        var deleteRange = CreateWithValues(create, original);
        deleteRange.DeleteFromTo(-100, -1);
        AssertSequence(deleteRange, original, "DeleteFromTo before start is a no-op");
        deleteRange.DeleteFromTo(-100, 0);
        AssertSequence(deleteRange, new[] { 22, 33 }, "DeleteFromTo clamps lower boundary");
        deleteRange = CreateWithValues(create, original);
        deleteRange.DeleteFromTo(2, 100);
        AssertSequence(deleteRange, new[] { 11, 22 }, "DeleteFromTo clamps upper boundary");

        var popFrom = CreateWithValues(create, original);
        AssertSequence(popFrom.PopFrom(-100), original, "PopFrom before start returns full array");
        AssertSequence(popFrom, Array.Empty<int>(), "PopFrom before start removes full array");
        popFrom = CreateWithValues(create, original);
        AssertSequence(popFrom.PopFrom(100), Array.Empty<int>(), "PopFrom beyond end returns empty");
        AssertSequence(popFrom, original, "PopFrom beyond end does not mutate");

        var popTo = CreateWithValues(create, original);
        AssertSequence(popTo.PopTo(-100), Array.Empty<int>(), "PopTo before start returns empty");
        AssertSequence(popTo, original, "PopTo before start does not mutate");
        AssertSequence(popTo.PopTo(100), original, "PopTo beyond end returns full array");
        AssertSequence(popTo, Array.Empty<int>(), "PopTo beyond end removes full array");

        var popRange = CreateWithValues(create, original);
        AssertSequence(popRange.PopFromTo(-100, 1), new[] { 11, 22 }, "PopFromTo clamps lower boundary");
        AssertSequence(popRange, new[] { 33 }, "PopFromTo removes only intersecting range");
        popRange = CreateWithValues(create, original);
        AssertSequence(popRange.PopFromTo(100, 200), Array.Empty<int>(), "PopFromTo outside array returns empty");
        AssertSequence(popRange, original, "PopFromTo outside array does not mutate");

        var sorted = CreateWithValues(create, 1, 3, 5);
        var binaryDelete = sorted.BinaryDelete(4);
        Check(binaryDelete.Index == ~2 && binaryDelete.Value == default, "BinaryDelete missing key returns insertion position and default.");
        Check(sorted.BinaryPop(4) == default, "BinaryPop missing key returns default.");
        var binaryUpdate = sorted.BinaryUpdate(4, 6);
        Check(binaryUpdate.OldIndex == ~2 && binaryUpdate.NewIndex == -1, "BinaryUpdate missing key reports no new position.");
        AssertSequence(sorted, new[] { 1, 3, 5 }, "Missing binary operations leave array unchanged");

        var boundedArray = System.Array.CreateInstance(typeof(int), new[] { 2 }, new[] { 5 });
        CheckThrows<ArgumentOutOfRangeException>(
            () => Monsajem_Incs.Collection.Array.Extentions.ForEach(boundedArray, new[] { 8 }, _ => { }),
            "ForEach rejects an exclusive end beyond the array's actual upper bound");

        var pointer = original.ToPointer();
        AssertSequence(pointer.SkipPosition(-1), original, "SkipPosition negative is a no-op");
        AssertSequence(pointer.SkipPosition(pointer.Length), original, "SkipPosition at Length is a no-op");
        var missingPointerPop = pointer.BinaryPop(99);
        Check(missingPointerPop.Poped == default, "Pointer BinaryPop missing key returns default.");
        Check(ReferenceEquals(missingPointerPop.ArrayResult, pointer), "Pointer BinaryPop missing key returns the original view.");
    }

    private static void RunEnumerableHelperEdgeCases()
    {
        var projectedEnumerations = 0;
        IEnumerable<int> ProjectionSource()
        {
            projectedEnumerations++;
            if (projectedEnumerations > 1)
                throw new InvalidOperationException("Browse must only enumerate its source once.");
            yield return 2;
            yield return 4;
            yield return 6;
        }

        AssertSequence(ProjectionSource().Browse(value => value * 10), new[] { 20, 40, 60 }, "IEnumerable Browse projection");
        Check(projectedEnumerations == 1, "Browse projection must enumerate its source exactly once.");

        var filteredEnumerations = 0;
        IEnumerable<int> FilterSource()
        {
            filteredEnumerations++;
            if (filteredEnumerations > 1)
                throw new InvalidOperationException("Filtered Browse must only enumerate its source once.");
            yield return 1;
            yield return 2;
            yield return 3;
            yield return 4;
        }

        AssertSequence(FilterSource().Browse(value => value % 2 == 0), new[] { 2, 4 }, "IEnumerable Browse predicate");
        Check(filteredEnumerations == 1, "Browse predicate must enumerate its source exactly once.");

        var disposed = false;
        IEnumerable<int> DisposableSource()
        {
            try
            {
                yield return 3;
                yield return 5;
                yield return 7;
            }
            finally
            {
                disposed = true;
            }
        }

        var aggregate = DisposableSource().Result(
            value => value,
            pair => pair.Current + pair.Before);
        Check(aggregate.Value == 15, "Result aggregate must combine source values.");
        Check(disposed, "Result must dispose its enumerator.");
    }

    private static void RunArrayExtensionOperations()
    {
        var inserted = new[] { 1, 2, 3, 4 };
        ArrayUtilities.Insert(ref inserted, new[] { 8, 9 }, 2);
        AssertSequence(inserted, new[] { 1, 2, 8, 9, 3, 4 }, "Ref array insert at arbitrary index");

        var returnedInsert = ArrayUtilities.Insert(new[] { 1, 2, 3, 4 }, new[] { 8, 9 }, 2);
        AssertSequence(returnedInsert, new[] { 1, 2, 8, 9, 3, 4 }, "Array extension insert at arbitrary index");

        var enumerableCount = 0;
        IEnumerable<int> SingleUseValues()
        {
            enumerableCount++;
            if (enumerableCount > 1)
                throw new InvalidOperationException("This enumerable may only be enumerated once.");
            yield return 7;
            yield return 8;
        }

        var enumerableInsert = new[] { 1, 4 };
        ArrayUtilities.Insert(ref enumerableInsert, SingleUseValues(), 1);
        AssertSequence(enumerableInsert, new[] { 1, 7, 8, 4 }, "Ref array insert single-use enumerable");
        Check(enumerableCount == 1, "Array extension Insert(IEnumerable) must enumerate once.");

        var popSource = new[] { 1, 2, 3, 4, 5, 6 };
        var popped = ArrayUtilities.PopFromTo(ref popSource, 2, 4);
        AssertSequence(popped, new[] { 3, 4, 5 }, "Ref array PopFromTo range");
        AssertSequence(popSource, new[] { 1, 2, 6 }, "Ref array PopFromTo remaining values");

        var shifted = new[] { 0, 1, 2, 3, 4, 5, 6 };
        var removed = ArrayUtilities.shiftExtraBegin(shifted, 1, 5, 2);
        AssertSequence(removed, new[] { 1, 2 }, "Array extension shiftExtraBegin removed values");
        AssertSequence(shifted, new[] { 0, 3, 4, 5, 4, 5, 6 }, "Array extension shiftExtraBegin respects subrange end");

        var raw = new[] { 1, 2, 3 };
        AssertSequence(ArrayUtilities.From(raw, -100), raw, "Raw array From clamps below zero");
        AssertSequence(ArrayUtilities.From(raw, 100), Array.Empty<int>(), "Raw array From beyond end is empty");
        AssertSequence(ArrayUtilities.To(raw, -100), Array.Empty<int>(), "Raw array To below zero is empty");
        AssertSequence(ArrayUtilities.To(raw, 100), raw, "Raw array To beyond end clamps");
        AssertSequence(ArrayUtilities.first(raw, -1), Array.Empty<int>(), "Raw array first negative count is empty");
        AssertSequence(ArrayUtilities.first(raw, 100), raw, "Raw array first overlong count clamps");
        AssertSequence(ArrayUtilities.Last(raw, -1), Array.Empty<int>(), "Raw array Last negative count is empty");
        AssertSequence(ArrayUtilities.Last(raw, 100), raw, "Raw array Last overlong count clamps");

        var rawDelete = new[] { 1, 2, 3 };
        ArrayUtilities.DeleteFrom(ref rawDelete, -100);
        AssertSequence(rawDelete, Array.Empty<int>(), "Raw array DeleteFrom clamps below zero");
        rawDelete = new[] { 1, 2, 3 };
        ArrayUtilities.DeleteTo(ref rawDelete, 100);
        AssertSequence(rawDelete, Array.Empty<int>(), "Raw array DeleteTo clamps beyond end");
        rawDelete = new[] { 1, 2, 3 };
        ArrayUtilities.DeleteFromTo(ref rawDelete, -100, 0);
        AssertSequence(rawDelete, new[] { 2, 3 }, "Raw array DeleteFromTo clamps lower boundary");
        AssertSequence(ArrayUtilities.DeleteFrom(new[] { 1, 2, 3 }, -100), Array.Empty<int>(), "Returned raw DeleteFrom clamps below zero");
        AssertSequence(ArrayUtilities.DeleteTo(new[] { 1, 2, 3 }, 100), Array.Empty<int>(), "Returned raw DeleteTo clamps beyond end");
        AssertSequence(ArrayUtilities.DeleteFromTo(new[] { 1, 2, 3 }, -100, 0), new[] { 2, 3 }, "Returned raw DeleteFromTo clamps lower boundary");

        var rawPop = new[] { 1, 2, 3 };
        AssertSequence(ArrayUtilities.PopFromTo(ref rawPop, -100, 1), new[] { 1, 2 }, "Raw array PopFromTo clamps lower boundary");
        AssertSequence(rawPop, new[] { 3 }, "Raw array PopFromTo removes only intersecting range");
        var rawPopFrom = ArrayUtilities.PopFrom(new[] { 1, 2, 3 }, -100);
        AssertSequence(rawPopFrom.Poped, new[] { 1, 2, 3 }, "Returned raw PopFrom clamps below zero");
        AssertSequence(rawPopFrom.Array, Array.Empty<int>(), "Returned raw PopFrom removes clamped range");
        var rawPopTo = ArrayUtilities.PopTo(new[] { 1, 2, 3 }, 100);
        AssertSequence(rawPopTo.Poped, new[] { 1, 2, 3 }, "Returned raw PopTo clamps beyond end");
        AssertSequence(rawPopTo.Array, Array.Empty<int>(), "Returned raw PopTo removes clamped range");
        rawPop = Array.Empty<int>();
        Check(ArrayUtilities.Pop(ref rawPop) == default && rawPop.Length == 0, "Empty raw Pop returns default without mutation.");
        var emptyTuplePop = ArrayUtilities.Pop(Array.Empty<int>());
        Check(emptyTuplePop.Poped == default && emptyTuplePop.Array.Length == 0, "Empty raw tuple Pop returns default without mutation.");

        var rawSorted = new[] { 1, 3, 5 };
        var missingRawUpdate = ArrayUtilities.BinaryUpdate(rawSorted, 4, 6);
        Check(missingRawUpdate.OldPlace == ~2 && missingRawUpdate.NewPlace == -1, "Raw BinaryUpdate missing key reports no new position.");
        AssertSequence(rawSorted, new[] { 1, 3, 5 }, "Raw BinaryUpdate missing key does not mutate");

        var zeroInsert = new[] { 1, 2 };
        ArrayUtilities.Insert(ref zeroInsert, Array.Empty<int>(), int.MaxValue);
        AssertSequence(zeroInsert, new[] { 1, 2 }, "Empty raw array insertion ignores out-of-range position");
        var returnedZeroInsert = ArrayUtilities.Insert(new[] { 1, 2 }, Array.Empty<int>(), int.MaxValue);
        AssertSequence(returnedZeroInsert, new[] { 1, 2 }, "Empty returned-array insertion ignores out-of-range position");
        ArrayUtilities.Insert(ref zeroInsert, Enumerable.Empty<int>(), int.MaxValue);
        AssertSequence(zeroInsert, new[] { 1, 2 }, "Empty raw enumerable insertion ignores out-of-range position");

        var shiftNoOp = new[] { 1, 2, 3 };
        ArrayUtilities.shiftEnd(shiftNoOp, -1, int.MaxValue, 0);
        ArrayUtilities.shiftBegin(shiftNoOp, -1, int.MaxValue, 0);
        ArrayUtilities.shiftRollEnd(shiftNoOp, -1, int.MaxValue, 0);
        ArrayUtilities.shiftRollBegin(shiftNoOp, -1, int.MaxValue, 0);
        AssertSequence(ArrayUtilities.shiftExtraEnd(shiftNoOp, -1, int.MaxValue, 0), Array.Empty<int>(), "Raw shiftExtraEnd zero count returns empty");
        AssertSequence(ArrayUtilities.shiftExtraBegin(shiftNoOp, -1, int.MaxValue, 0), Array.Empty<int>(), "Raw shiftExtraBegin zero count returns empty");
        AssertSequence(shiftNoOp, new[] { 1, 2, 3 }, "Raw zero-count shifts are no-ops");

        CheckThrows<ArgumentOutOfRangeException>(() => ArrayUtilities.Insert(ref inserted, new[] { 7 }, -1), "Ref array insert negative position");
        CheckThrows<ArgumentOutOfRangeException>(() => ArrayUtilities.Insert(ref inserted, new[] { 7 }, inserted.Length + 1), "Ref array insert past end");
    }

    private static void RunShiftOperations(Func<CoreArray> create)
    {
        var shiftedEnd = CreateWithValues(create, 0, 1, 2, 3, 4, 5);
        shiftedEnd.shiftEnd(1, 5, 2);
        AssertSequence(shiftedEnd, new[] { 0, 1, 2, 1, 2, 3 }, "shiftEnd");

        var shiftedBegin = CreateWithValues(create, 0, 1, 2, 3, 4, 5);
        shiftedBegin.shiftBegin(1, 5, 2);
        AssertSequence(shiftedBegin, new[] { 0, 3, 4, 5, 4, 5 }, "shiftBegin");

        var extraEnd = CreateWithValues(create, 0, 1, 2, 3, 4, 5);
        AssertSequence(extraEnd.shiftExtraEnd(1, 5, 2), new[] { 4, 5 }, "shiftExtraEnd returned values");
        AssertSequence(extraEnd, new[] { 0, 1, 2, 1, 2, 3 }, "shiftExtraEnd array");

        var extraBegin = CreateWithValues(create, 0, 1, 2, 3, 4, 5);
        AssertSequence(extraBegin.shiftExtraBegin(1, 5, 2), new[] { 1, 2 }, "shiftExtraBegin returned values");
        AssertSequence(extraBegin, new[] { 0, 3, 4, 5, 4, 5 }, "shiftExtraBegin array");

        var rolledEnd = CreateWithValues(create, 0, 1, 2, 3, 4, 5);
        rolledEnd.shiftRollEnd(1, 5, 2);
        AssertSequence(rolledEnd, new[] { 0, 4, 5, 1, 2, 3 }, "shiftRollEnd");

        var rolledBegin = CreateWithValues(create, 0, 1, 2, 3, 4, 5);
        rolledBegin.shiftRollBegin(1, 5, 2);
        AssertSequence(rolledBegin, new[] { 0, 3, 4, 5, 1, 2 }, "shiftRollBegin");
    }

    private static void RunBinaryOperations(Func<CoreArray> create)
    {
        var sorted = CreateWithValues(create, 1, 3, 5, 7, 9);

        var found = sorted.BinarySearch(5);
        Check(found.Index == 2 && found.Value == 5, "BinarySearch must find an existing item.");

        var missing = sorted.BinarySearch(4);
        Check(missing.Index == ~2, "BinarySearch must return the bitwise-complement insertion position for a missing item.");

        Check(sorted.BinaryInsert(4) == 2, "BinaryInsert must return the insertion index.");
        AssertSequence(sorted, new[] { 1, 3, 4, 5, 7, 9 }, "BinaryInsert");

        var deleted = sorted.BinaryDelete(7);
        Check(deleted.Index == 4 && deleted.Value == 7, "BinaryDelete must return the removed item and index.");
        AssertSequence(sorted, new[] { 1, 3, 4, 5, 9 }, "BinaryDelete");

        var updated = sorted.BinaryUpdate(3, 8);
        Check(updated.OldIndex == 1 && updated.NewIndex == 3, "BinaryUpdate must report old and new positions.");
        AssertSequence(sorted, new[] { 1, 4, 5, 8, 9 }, "BinaryUpdate");

        Check(sorted.BinaryPop(8) == 8, "BinaryPop must return the removed item.");
        AssertSequence(sorted, new[] { 1, 4, 5, 9 }, "BinaryPop");

        sorted.BinaryDelete(new[] { 1, 9 });
        AssertSequence(sorted, new[] { 4, 5 }, "BinaryDelete(IEnumerable)");

        sorted.BinaryInsert(new[] { 2, 3 });
        AssertSequence(sorted, new[] { 2, 3, 4, 5 }, "BinaryInsert(IEnumerable)");

        var bounded = CreateWithValues(create, 10, 20, 30, 40, 50);
        var outsideRange = bounded.BinarySearch(20, 2, 2);
        Check(outsideRange.Index == ~2, "BinarySearch must not find values outside its requested range.");
        var insideRange = bounded.BinarySearch(30, 2, 2);
        Check(insideRange.Index == 2 && insideRange.Value == 30, "BinarySearch must find a value inside its requested range.");

        Check(bounded.BinaryPop(99) == default, "BinaryPop missing key returns default.");
        var missingUpdate = bounded.BinaryUpdate(99, 100);
        Check(missingUpdate.OldIndex < 0 && missingUpdate.NewIndex == -1, "BinaryUpdate missing old value reports a missing index and does not insert.");
        AssertSequence(bounded, new[] { 10, 20, 30, 40, 50 }, "Missing binary operations must not mutate the array.");
    }

    private static void RunPointerOperations(Func<CoreArray> create)
    {
        var array = CreateWithValues(create, 1, 2, 3, 4, 5);
        var pointer = array.ToPointer();

        AssertSequence(pointer, new[] { 1, 2, 3, 4, 5 }, "ToPointer");
        AssertSequence(pointer.Reverse(), new[] { 5, 4, 3, 2, 1 }, "Pointer Reverse");
        AssertSequence(pointer.SkipPosition(2), new[] { 1, 2, 4, 5 }, "Pointer SkipPosition");
        AssertSequence(pointer.SkipFrom(2), new[] { 1, 2 }, "Pointer SkipFrom");
        AssertSequence(pointer.SkipTo(1), new[] { 3, 4, 5 }, "Pointer SkipTo");
        AssertSequence(pointer.SkipFromTo(1, 3), new[] { 1, 5 }, "Pointer SkipFromTo");
        AssertSequence(pointer.SkipFirst(2), new[] { 3, 4, 5 }, "Pointer SkipFirst");
        AssertSequence(pointer.SkipLast(2), new[] { 1, 2, 3 }, "Pointer SkipLast");
        AssertSequence(pointer.From(2), new[] { 3, 4, 5 }, "Pointer From");
        AssertSequence(pointer.To(2), new[] { 1, 2, 3 }, "Pointer To");
        AssertSequence(pointer.FromTo(1, 3), new[] { 2, 3, 4 }, "Pointer FromTo");
        AssertSequence(pointer.TakeFirst(3), new[] { 1, 2, 3 }, "Pointer TakeFirst");
        AssertSequence(pointer.TakeLast(2), new[] { 4, 5 }, "Pointer TakeLast");

        Check(pointer.FirstItem() == 1 && pointer.LastItem() == 5, "Pointer first and last item access must work.");
        Check(pointer.Count(value => value % 2 == 1) == 3, "Pointer Count(predicate) must work.");
        Check(pointer.CountFirstWhile(value => value < 3) == 2, "Pointer CountFirstWhile must work.");
        Check(pointer.CountLastWhile(value => value > 3) == 2, "Pointer CountLastWhile must work.");

        AssertSequence(pointer.TakeFirstWhile(value => value < 3), new[] { 1, 2 }, "Pointer TakeFirstWhile");
        AssertSequence(pointer.TakeLastWhile(value => value > 3), new[] { 4, 5 }, "Pointer TakeLastWhile");
        AssertSequence(pointer.Browse(value => value * 10), new[] { 10, 20, 30, 40, 50 }, "Pointer Browse");

        var inserted = pointer.Insert(2, new[] { 8, 9 }.ToPointer());
        AssertSequence(inserted, new[] { 1, 2, 8, 9, 3, 4, 5 }, "Pointer Insert at position");

        var appended = pointer.Insert(new[] { 6, 7 }.ToPointer());
        AssertSequence(appended, new[] { 1, 2, 3, 4, 5, 6, 7 }, "Pointer Insert at end");

        // Insert/delete on Pointer create lazy views; they must never mutate the source.
        var insertedScalar = pointer.Insert(8, 2);
        AssertSequence(insertedScalar, new[] { 1, 2, 8, 3, 4, 5 }, "Pointer scalar Insert");
        var insertedAtStart = pointer.Insert(0, new[] { 8, 9 }.ToPointer());
        AssertSequence(insertedAtStart, new[] { 8, 9, 1, 2, 3, 4, 5 }, "Pointer Insert at start");
        var insertedAtEnd = pointer.Insert(6, 5);
        AssertSequence(insertedAtEnd, new[] { 1, 2, 3, 4, 5, 6 }, "Pointer scalar Insert at end");
        var insertedRange = pointer.Insert(2, new[] { 7, 8, 9, 10 }.ToPointer(), 1, 2);
        AssertSequence(insertedRange, new[] { 1, 2, 8, 9, 3, 4, 5 }, "Pointer Insert Pointer range");
        var insertedEnumerable = pointer.Insert(2, (IEnumerable<int>)new List<int> { 7, 8, 9 });
        AssertSequence(insertedEnumerable, new[] { 1, 2, 7, 8, 9, 3, 4, 5 }, "Pointer Insert enumerable");
        var insertedEnumerableRange = pointer.Insert(2, (IEnumerable<int>)new[] { 7, 8, 9, 10 }, 1, 2);
        AssertSequence(insertedEnumerableRange, new[] { 1, 2, 8, 9, 3, 4, 5 }, "Pointer Insert enumerable range");
        AssertSequence(pointer.Insert(6), new[] { 1, 2, 3, 4, 5, 6 }, "Pointer scalar append");
        AssertSequence(pointer.Insert(pointer.Length + 4, Array.Empty<int>().ToPointer()),
            new[] { 1, 2, 3, 4, 5 }, "Pointer empty insertion is a no-op");
        AssertSequence(pointer.Insert(pointer.Length + 4, Array.Empty<int>(), 0, 0),
            new[] { 1, 2, 3, 4, 5 }, "Pointer empty range insertion is a no-op");
        AssertSequence(pointer, new[] { 1, 2, 3, 4, 5 }, "Pointer insert must not mutate its source");

        AssertSequence(pointer.DeleteByPosition(2), new[] { 1, 2, 4, 5 }, "Pointer DeleteByPosition");
        AssertSequence(pointer.DeleteFrom(2), new[] { 1, 2 }, "Pointer DeleteFrom");
        AssertSequence(pointer.DeleteTo(1), new[] { 3, 4, 5 }, "Pointer DeleteTo");
        AssertSequence(pointer.DeleteFromTo(1, 3), new[] { 1, 5 }, "Pointer DeleteFromTo");
        AssertSequence(pointer.DeleteFromTo(3, 2), new[] { 1, 2, 3, 4, 5 }, "Pointer empty DeleteFromTo");
        AssertSequence(pointer.DeleteFrom(-5), Array.Empty<int>(), "Pointer DeleteFrom clamps before start");
        AssertSequence(pointer.DeleteFrom(pointer.Length + 4), new[] { 1, 2, 3, 4, 5 },
            "Pointer DeleteFrom clamps past end");
        AssertSequence(pointer.DeleteTo(pointer.Length + 4), Array.Empty<int>(),
            "Pointer DeleteTo clamps past end");
        AssertSequence(pointer.DeleteByPosition(-1), new[] { 1, 2, 3, 4, 5 },
            "Pointer DeleteByPosition invalid position is a no-op");
        AssertSequence(pointer.Clear(), Array.Empty<int>(), "Pointer Clear returns an empty view");
        AssertSequence(pointer, new[] { 1, 2, 3, 4, 5 }, "Pointer Clear must not mutate its source");

        var (poppedFrom, afterPopFrom) = pointer.PopFrom(2);
        AssertSequence(poppedFrom, new[] { 3, 4, 5 }, "Pointer PopFrom extracted segment");
        AssertSequence(afterPopFrom, new[] { 1, 2 }, "Pointer PopFrom result");
        var (poppedTo, afterPopTo) = pointer.PopTo(1);
        AssertSequence(poppedTo, new[] { 1, 2 }, "Pointer PopTo extracted segment");
        AssertSequence(afterPopTo, new[] { 3, 4, 5 }, "Pointer PopTo result");
        var (poppedRange, afterPopRange) = pointer.PopFromTo(1, 3);
        AssertSequence(poppedRange, new[] { 2, 3, 4 }, "Pointer PopFromTo extracted segment");
        AssertSequence(afterPopRange, new[] { 1, 5 }, "Pointer PopFromTo result");

        AssertSequence(pointer.BinaryDelete(new[] { 2, 4 }), new[] { 1, 3, 5 }, "Pointer BinaryDelete enumerable");
        var missingDelete = pointer.BinaryDelete(99);
        Check(missingDelete.Index < 0 && missingDelete.Value == default &&
            ReferenceEquals(missingDelete.ArrayResult, pointer),
            "Pointer BinaryDelete missing key must preserve its source and return default.");

        var binaryInserted = pointer.BinaryInsert(6);
        Check(binaryInserted.Index == 5, "Pointer BinaryInsert must return the insertion index.");
        AssertSequence(binaryInserted.ArrayResult, new[] { 1, 2, 3, 4, 5, 6 }, "Pointer BinaryInsert result");
        AssertSequence(pointer.BinaryInsert(new[] { 7, 0 }), new[] { 0, 1, 2, 3, 4, 5, 7 },
            "Pointer BinaryInsert multiple values");
        var existingValue = 3;
        var existingRefInsert = pointer.BinaryInsert(ref existingValue);
        Check(existingRefInsert.Index == 2 && existingValue == 3 &&
            ReferenceEquals(existingRefInsert.ArrayResult, pointer),
            "Pointer BinaryInsert(ref) must return the existing value without changing the source.");
        var missingValue = 0;
        var missingRefInsert = pointer.BinaryInsert(ref missingValue);
        Check(missingRefInsert.Index == -1, "Pointer BinaryInsert(ref) must return the complemented insertion index.");
        AssertSequence(missingRefInsert.ArrayResult, new[] { 0, 1, 2, 3, 4, 5 },
            "Pointer BinaryInsert(ref) result");

        var binaryUpdated = pointer.BinaryUpdate(2, 6);
        Check(binaryUpdated.OldIndex == 1 && binaryUpdated.NewIndex == 4,
            "Pointer BinaryUpdate must report the original and new sorted indices.");
        AssertSequence(binaryUpdated.ArrayResult, new[] { 1, 3, 4, 5, 6 }, "Pointer BinaryUpdate result");
        var missingUpdate = pointer.BinaryUpdate(99, 6);
        Check(missingUpdate.OldIndex < 0 && missingUpdate.NewIndex == -1 &&
            ReferenceEquals(missingUpdate.ArrayResult, pointer),
            "Pointer BinaryUpdate missing old value must preserve the source.");
        AssertSequence(pointer, new[] { 1, 2, 3, 4, 5 },
            "Pointer delete and update operations must not mutate their source");

        AssertSequence(pointer.DropFromInsertTo(1, 3), new[] { 1, 3, 4, 2, 5 },
            "Pointer DropFromInsertTo existing value");
        AssertSequence(pointer.DropFromInsertTo(1, 3, 99), new[] { 1, 3, 4, 99, 5 },
            "Pointer DropFromInsertTo replacement value");
        AssertSequence(pointer.First(3), new[] { 1, 2, 3 }, "Pointer First range alias");
        AssertSequence(pointer.Last(2), new[] { 4, 5 }, "Pointer Last range alias");

        var comparerArray = CreateWithValues(create, 9, 7, 5);
        comparerArray.Comparer = Comparer<int>.Create((left, right) => right.CompareTo(left));
        var comparerPointer = comparerArray.ToPointer();
        Check(comparerPointer.BinarySearch(7).Index == 1,
            "IArray.ToPointer must preserve the source comparer.");
        IPointerArray<int> implicitComparerPointer = comparerArray;
        Check(implicitComparerPointer.BinarySearch(7).Index == 1,
            "Implicit IArray-to-Pointer conversion must preserve the source comparer.");
        var comparerInsert = comparerPointer.Insert(11, 0);
        AssertSequence(comparerInsert, new[] { 11, 9, 7, 5 }, "Pointer insert at zero preserves sequence");
        Check(comparerInsert.BinarySearch(7).Index == 2,
            "Pointer Insert at zero must preserve the original comparer.");
        var comparerBinaryInsert = comparerPointer.BinaryInsert(8);
        Check(comparerBinaryInsert.Index == 1 &&
            comparerBinaryInsert.ArrayResult.BinarySearch(8).Index == 1,
            "Pointer BinaryInsert must preserve a custom comparer.");

        var (poppedValue, remaining) = pointer.Pop(2);
        Check(poppedValue == 3, "Pointer Pop(position) must return the selected item.");
        AssertSequence(remaining, new[] { 1, 2, 4, 5 }, "Pointer Pop(position) result");

        var (lastValue, withoutLast) = pointer.Pop();
        Check(lastValue == 5, "Pointer Pop() must return the last item.");
        AssertSequence(withoutLast, new[] { 1, 2, 3, 4 }, "Pointer Pop() result");

        var binarySearch = pointer.BinarySearch(3);
        Check(binarySearch.Index == 2 && binarySearch.Value == 3, "Pointer BinarySearch must find an item.");

        var binaryDelete = pointer.BinaryDelete(3);
        Check(binaryDelete.Index == 2 && binaryDelete.Value == 3, "Pointer BinaryDelete must return the removed item.");
        AssertSequence(binaryDelete.ArrayResult, new[] { 1, 2, 4, 5 }, "Pointer BinaryDelete result");

        var binaryPop = pointer.BinaryPop(4);
        Check(binaryPop.Poped == 4, "Pointer BinaryPop must return the removed item.");
        AssertSequence(binaryPop.ArrayResult, new[] { 1, 2, 3, 5 }, "Pointer BinaryPop result");

        CheckThrows<ArgumentOutOfRangeException>(() => _ = pointer[-1], "Pointer negative index");
        CheckThrows<ArgumentOutOfRangeException>(() => _ = pointer[pointer.Length], "Pointer index past end");
        CheckThrows<ArgumentOutOfRangeException>(() => pointer.Insert(-1, new[] { 8 }.ToPointer()), "Pointer insert negative position");
        CheckThrows<ArgumentOutOfRangeException>(() => pointer.Insert(pointer.Length + 1, new[] { 8 }.ToPointer()), "Pointer insert past end");
        var missingPointerPop = pointer.BinaryPop(99);
        Check(missingPointerPop.Poped == default, "Pointer BinaryPop missing key returns default.");
        Check(ReferenceEquals(missingPointerPop.ArrayResult, pointer), "Pointer BinaryPop missing key returns the unchanged pointer.");

        var descending = new[] { 5, 4, 3, 2, 1 }.ToPointer();
        descending.Comparer = Comparer<int>.Create((left, right) => right.CompareTo(left));
        Check(descending.Reverse().BinarySearch(3).Index == 2, "Pointer Reverse must reverse its comparer as well as its values.");
        Check(descending.SkipFirst(2).BinarySearch(3).Index == 0, "Pointer slices must preserve their comparer.");
    }

    private static void RunQueryableOperations(Func<CoreArray> create)
    {
        var array = CreateWithValues(create, 1, 2, 3, 4, 7, 9, 11);

        var queryResult = array.AsQueryable()
            .Where(value => value > 2 && value < 10)
            .Select(value => value * 2)
            .OrderByDescending(value => value)
            .Take(3)
            .ToArray();

        AssertSequence(queryResult, new[] { 18, 14, 8 }, "IArray AsQueryable pipeline");

        var pointerResult = array.ToPointer()
            .AsQueryable()
            .Where(value => value > 5)
            .ToArray();

        AssertSequence(pointerResult, new[] { 7, 9, 11 }, "IPointerArray AsQueryable pipeline");
    }

    private static void RunRandomizedOperations(Func<CoreArray> create)
    {
        var array = create();
        var expected = new List<int>();
        var random = new Random(0x5EED);

        for (var operation = 0; operation < 600; operation++)
        {
            var action = random.Next(100);

            if (expected.Count == 0 || action < 45)
            {
                var value = random.Next(-10000, 10001);
                var position = random.Next(expected.Count + 1);
                try
                {
                    array.Insert(value, position);
                }
                catch (Exception exception)
                {
                    throw new InvalidOperationException(
                        $"Randomized insert failed at operation {operation}, length {expected.Count}, position {position}, value {value}.",
                        exception);
                }
                expected.Insert(position, value);
            }
            else if (action < 72)
            {
                var position = random.Next(expected.Count);
                array.DeleteByPosition(position);
                expected.RemoveAt(position);
            }
            else if (action < 91)
            {
                var position = random.Next(expected.Count);
                var value = random.Next(-10000, 10001);
                array[position] = value;
                expected[position] = value;
            }
            else
            {
                var position = random.Next(expected.Count);
                Check(array[position] == expected[position], "Randomized indexed read differs from the reference list.");
            }

            Check(array.Length == expected.Count, "Randomized operation produced an incorrect Length.");

            if (operation % 13 == 0)
                AssertSequence(array, expected, $"Randomized state after operation {operation}");
        }

        AssertSequence(array, expected, "Final randomized state");
    }

    private static void RunFixedSizeCapacityGuard()
    {
        var array = new FixedSizeArray(2);
        array.Insert(new[] { 1, 2 });

        var overflowThrown = false;
        try
        {
            array.Insert(3);
        }
        catch (OverflowException)
        {
            overflowThrown = true;
        }

        Check(overflowThrown, "FixedSize.Array must reject an insertion beyond its capacity.");
        AssertSequence(array, new[] { 1, 2 }, "FixedSize capacity guard");

        var multiInsert = new FixedSizeArray(4);
        CheckThrows<OverflowException>(() => multiInsert.Insert(new[] { 1, 2, 3, 4, 5 }), "FixedSize multi-item overflow");
        AssertSequence(multiInsert, Array.Empty<int>(), "FixedSize overflow must leave Length unchanged");

        var preallocated = new FixedSizeArray(new[] { 7, 8, 0, 0, 0 }, 2);
        preallocated.Insert(new[] { 1, 2, 3 });
        AssertSequence(preallocated, new[] { 7, 8, 1, 2, 3 }, "FixedSize constructor preserves backing capacity");
        Check(preallocated.IsFull, "FixedSize IsFull must reflect backing capacity");
    }


    // Each contract is checked independently so one defect does not hide later
    // findings. Every collected failure makes the test executable fail.
    private static void RunKnownDefectAudit()
    {
        Console.WriteLine("[RUN] Additional array defect audit");

        foreach (var implementation in Implementations)
        {
            Audit($"{implementation.Name}: indexer lower-bound validation", () =>
            {
                var array = CreateWithValues(implementation.Create, 10);
                CheckThrows<ArgumentOutOfRangeException>(
                    () => _ = array[-1],
                    "Indexer must reject a negative index with ArgumentOutOfRangeException.");
                CheckThrows<ArgumentOutOfRangeException>(
                    () => array[-1] = 20,
                    "Indexer setter must reject a negative index with ArgumentOutOfRangeException.");
            });

            Audit($"{implementation.Name}: indexer upper-bound validation", () =>
            {
                var array = CreateWithValues(implementation.Create, 10);
                CheckThrows<ArgumentOutOfRangeException>(
                    () => _ = array[array.Length],
                    "Indexer must reject Length with ArgumentOutOfRangeException.");
                CheckThrows<ArgumentOutOfRangeException>(
                    () => array[array.Length] = 20,
                    "Indexer setter must reject Length with ArgumentOutOfRangeException.");
            });

            Audit($"{implementation.Name}: Copy preserves comparer", () =>
            {
                var source = CreateDescendingArray(implementation.Create);
                var copy = source.Copy();
                Check(
                    copy.Comparer.Compare(9, 1) < 0,
                    "Copy must preserve the source comparer.");
                Check(
                    copy.BinarySearch(5).Index == 2,
                    "BinarySearch on a copied descending array must still work.");
            });

            Audit($"{implementation.Name}: FromTo preserves comparer", () =>
            {
                var source = CreateDescendingArray(implementation.Create);
                var slice = source.FromTo(1, 3);
                Check(
                    slice.Comparer.Compare(7, 3) < 0,
                    "FromTo must preserve the source comparer.");
                Check(
                    slice.BinarySearch(5).Index == 1,
                    "BinarySearch on a descending slice must still work.");
            });

            Audit($"{implementation.Name}: ToPointer preserves comparer", () =>
            {
                var source = CreateDescendingArray(implementation.Create);
                var pointer = source.ToPointer();
                Check(
                    pointer.Comparer.Compare(9, 1) < 0,
                    "ToPointer must preserve the source comparer.");
                Check(
                    pointer.BinarySearch(5).Index == 2,
                    "BinarySearch on a pointer to a descending array must work.");
            });

            Audit($"{implementation.Name}: implicit IArray-to-pointer conversion preserves comparer", () =>
            {
                var source = CreateDescendingArray(implementation.Create);
                IPointerArray<int> pointer = source;
                Check(
                    pointer.Comparer.Compare(9, 1) < 0,
                    "Implicit pointer conversion must preserve the source comparer.");
                Check(
                    pointer.BinarySearch(5).Index == 2,
                    "BinarySearch on an implicitly converted pointer must work.");
            });

            Audit($"{implementation.Name}: BinaryDelete missing-key contract", () =>
            {
                var array = CreateWithValues(implementation.Create, 1, 3, 5);
                var result = array.BinaryDelete(4);
                Check(
                    result.Index == ~2,
                    "BinaryDelete should return the same negative insertion index as the base implementation when the key is absent.");
                AssertSequence(array, new[] { 1, 3, 5 }, "Missing BinaryDelete must not mutate the array");
            });
        }

        Audit("TreeBased.Array<T>: restored serialization cache is initialized", RunTreeSerializationCacheAudit);

        Audit("DynamicSize.Array<T>: Clear releases references in unused storage", () =>
        {
            var array = new Monsajem_Incs.Collection.Array.ArrayBased.DynamicSize.Array<object>(4);
            array.Insert(new object());
            array.Clear();
            Check(array.Length == 0, "Clear must set Length to zero.");
            Check(
                array.ar.All(value => value == null),
                "Clear leaves object references in the backing array beyond Length.");
        });

        Audit("FixedSize.Array<T>: Clear releases references in unused storage", () =>
        {
            var array = new Monsajem_Incs.Collection.Array.ArrayBased.FixedSize.Array<object>(4);
            array.Insert(new object());
            array.Clear();
            Check(array.Length == 0, "Clear must set Length to zero.");
            Check(
                array.ar.All(value => value == null),
                "Clear leaves object references in the backing array beyond Length.");
        });

        Audit("DynamicSize.Array<T>: DeleteByPosition clears the vacated tail slot", () =>
        {
            var array = new Monsajem_Incs.Collection.Array.ArrayBased.DynamicSize.Array<object>(4);
            array.Insert(new object[] { new object(), new object() });
            array.DeleteByPosition(0);
            Check(
                array.ar[array.Length] == null,
                "DeleteByPosition leaves a duplicate reference in the slot just beyond Length.");
        });

        Audit("FixedSize.Array<T>: DeleteByPosition clears the vacated tail slot", () =>
        {
            var array = new Monsajem_Incs.Collection.Array.ArrayBased.FixedSize.Array<object>(4);
            array.Insert(new object[] { new object(), new object() });
            array.DeleteByPosition(0);
            Check(
                array.ar[array.Length] == null,
                "DeleteByPosition leaves a duplicate reference in the slot just beyond Length.");
        });

        Audit("Array.ForEach supports non-zero lower bounds", () =>
        {
            var values = System.Array.CreateInstance(
                typeof(int),
                new[] { 2, 2 },
                new[] { 1, 1 });
            values.SetValue(11, new[] { 1, 1 });
            values.SetValue(12, new[] { 1, 2 });
            values.SetValue(21, new[] { 2, 1 });
            values.SetValue(22, new[] { 2, 2 });

            var observed = new List<string>();
            ArrayUtilities.ForEach(values, indices =>
            {
                _ = values.GetValue(indices);
                observed.Add($"{indices[0]},{indices[1]}");
            });

            Check(
                observed.SequenceEqual(new[] { "1,1", "2,1", "1,2", "2,2" }),
                "ForEach must visit every valid non-zero-based array index exactly once.");
        });

        Audit("Array.Pop on an empty raw array is a no-op", () =>
        {
            var empty = System.Array.Empty<int>();
            Check(
                ArrayUtilities.Pop(ref empty) == default && empty.Length == 0,
                "Pop on an empty raw array must return default and leave the array empty.");
        });
    }

    private static CoreArray CreateDescendingArray(Func<CoreArray> create)
    {
        var array = create();
        array.Comparer = Comparer<int>.Create((left, right) => right.CompareTo(left));
        array.Insert(new[] { 9, 7, 5, 3, 1 });
        Check(array.BinarySearch(5).Index == 2, "Audit fixture must be sorted according to its custom comparer.");
        return array;
    }

    private static void RunTreeSerializationCacheAudit()
    {
        var source = new TreeArray(new[] { 1, 2, 3 });

#if DEBUG
        var serializer = (ISerializable<(TreeArray.Node, int, DynamicSizeArray)>)source;
        var data = serializer.GetData();
        var restored = new TreeArray();
        ((ISerializable<(TreeArray.Node, int, DynamicSizeArray)>)restored).SetData(data);
#else
        var serializer = (ISerializable<(TreeArray.Node, int)>)source;
        var data = serializer.GetData();
        var restored = new TreeArray();
        ((ISerializable<(TreeArray.Node, int)>)restored).SetData(data);
#endif

        Check(
            restored[0] == 1,
            "The first indexed read after SetData should work; the positional cache must be initialized.");
    }

    private static void Audit(string name, Action test)
    {
        try
        {
            test();
            Console.WriteLine("[AUDIT PASS] " + name);
        }
        catch (Exception exception)
        {
            var failure = $"{name}: {exception.GetType().Name}: {exception.Message}";
            _auditFailures.Add(failure);
            Console.Error.WriteLine("[AUDIT FAIL] " + failure);
        }
    }

    private static void AssertSequence(IEnumerable<int> actual, IEnumerable<int> expected, string scenario)
    {
        var actualValues = actual.ToArray();
        var expectedValues = expected.ToArray();

        Check(
            actualValues.SequenceEqual(expectedValues),
            $"{scenario}: expected [{string.Join(", ", expectedValues)}], actual [{string.Join(", ", actualValues)}].");
    }

    private static void CheckThrows<TException>(Action action, string scenario)
        where TException : Exception
    {
        var thrown = false;
        try
        {
            action();
        }
        catch (TException)
        {
            thrown = true;
        }

        Check(thrown, scenario + ": expected " + typeof(TException).Name + ".");
    }

    private static void Check(bool condition, string message)
    {
        _assertions++;
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
