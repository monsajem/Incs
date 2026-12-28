using System;
using System.Collections.Generic;
using System.Linq;
using Monsajem_Incs.Collection.Array.Base;
using Monsajem_Incs.Collection.Array.TreeBased;
using Monsajem_Incs.Database.Base;
using Monsajem_Incs.Database.Register;

namespace QueryableTests
{
    public sealed class Product
    {
        public int Id;
        public string Name;
    }

    public sealed class PropertyProduct
    {
        private readonly int _Id;
        public static bool ThrowOnFirstRead;

        public PropertyProduct(int Id)
        {
            _Id = Id;
        }

        public int Id
        {
            get
            {
                if (ThrowOnFirstRead && _Id == 1)
                    throw new InvalidOperationException("Property getter was evaluated.");

                return _Id;
            }
        }
    }

    internal static class Program
    {
        private static int PredicateCalls;

        private static void Assert(bool Condition, string Message)
        {
            if (!Condition)
                throw new Exception(Message);
        }

        private static bool CountPredicateCall(int Value)
        {
            PredicateCalls++;
            return true;
        }

        private static void AssertThrows<ExceptionType>(Action Action, string Message)
            where ExceptionType : Exception
        {
            try
            {
                Action();
            }
            catch (ExceptionType)
            {
                return;
            }

            throw new Exception(Message);
        }

        private static void Main()
        {
            TestArrayQueryable();
            TestPointerArrayQueryable();
            TestTableQueryable();
            TestTableQuerySafety();
            TestPropertySelectorFallback();
            Console.WriteLine("All IQueryable tests passed.");
        }

        private static void TestArrayQueryable()
        {
            var Source = new Monsajem_Incs.Collection.Array.TreeBased.Array<int>(
                new[] { 1, 2, 3, 4, 5, 6, 7, 8 });

            var Result = Source.AsQueryable()
                .Where(Value => Value % 2 == 0)
                .Select(Value => Value * 10)
                .Skip(1)
                .Take(2)
                .ToArray();

            Assert(Result.SequenceEqual(new[] { 40, 60 }),
                "IArray IQueryable pipeline returned an incorrect result.");

            var Count = Source.AsQueryable().Count(Value => Value > 4);
            Assert(Count == 4, "IArray IQueryable Count returned an incorrect result.");

            var Ordered = Source.AsQueryable()
                .OrderBy(Value => Value % 3)
                .ThenByDescending(Value => Value)
                .ToArray();

            Assert(Ordered.SequenceEqual(new[] { 6, 3, 7, 4, 1, 8, 5, 2 }),
                "IArray IQueryable OrderBy/ThenBy returned an incorrect result.");

            var Grouped = Source.AsQueryable()
                .GroupBy(Value => Value % 2)
                .OrderBy(Group => Group.Key)
                .Select(Group => Group.Sum())
                .ToArray();
            Assert(Grouped.SequenceEqual(new[] { 20, 16 }),
                "IQueryable GroupBy/OrderBy/Select returned an incorrect result.");

            var SelectedMany = Source.AsQueryable()
                .SelectMany((Value, Index) => new[] { Value, Index })
                .Take(4)
                .ToArray();
            Assert(SelectedMany.SequenceEqual(new[] { 1, 0, 2, 1 }),
                "IQueryable SelectMany with an index selector returned an incorrect result.");

            Assert(Source.AsQueryable().Any(Value => Value == 8),
                "IQueryable Any returned an incorrect result.");
            Assert(Source.AsQueryable().All(Value => Value > 0),
                "IQueryable All returned an incorrect result.");
            Assert(Source.AsQueryable().Aggregate(0, (Sum, Value) => Sum + Value) == 36,
                "IQueryable Aggregate returned an incorrect result.");

            var OtherSource = new[] { 2, 4, 6, 8 }.AsQueryable();
            var CrossProviderJoin = Source.AsQueryable()
                .Join(OtherSource, Left => Left, Right => Right, (Left, Right) => Left)
                .ToArray();
            Assert(CrossProviderJoin.SequenceEqual(new[] { 2, 4, 6, 8 }),
                "IQueryable join across different providers returned an incorrect result.");

            // AsQueryable has no Enumerable equivalent. It must remain inside
            // the projection when the projected value itself is IQueryable.
            var NestedQuery = Source.AsQueryable()
                .Select(_ => new[] { 10, 20, 30 }.AsQueryable())
                .First();
            Assert(NestedQuery.SequenceEqual(new[] { 10, 20, 30 }),
                "Nested IQueryable projection failed.");
        }

        private static void TestPointerArrayQueryable()
        {
            var Source = new Monsajem_Incs.Collection.Array.TreeBased.Array<int>(
                new[] { 1, 2, 3, 4, 5 });

            IPointerArray<int> Pointer = Source;
            var Joined = Pointer + ((IPointerArray<int>)new[] { 6, 7 });

            Assert(Joined.Length == 7,
                "IPointerArray concatenation did not report the combined length.");

            Assert(Joined.ToArray().SequenceEqual(new[] { 1, 2, 3, 4, 5, 6, 7 }),
                "IPointerArray concatenation returned incorrect values.");

            Assert(Pointer.FromTo(-1, 1).ToArray().SequenceEqual(new[] { 1, 2 }),
                "IPointerArray FromTo did not clamp a negative start.");
            Assert(Pointer.FromTo(4, 2).Length == 0,
                "IPointerArray FromTo did not return an empty view for a reversed range.");
            Assert(Pointer.TakeFirst(-1).Length == 0,
                "IPointerArray TakeFirst accepted a negative length.");
            Assert(Pointer.TakeLast(0).Length == 0,
                "IPointerArray TakeLast(0) did not return an empty view.");
            Assert(Pointer.SkipFrom(-1).Length == 0,
                "IPointerArray SkipFrom did not clamp a negative position.");
            Assert(Pointer.SkipFromTo(1, 2).ToArray().SequenceEqual(new[] { 1, 4, 5 }),
                "IPointerArray SkipFromTo removed an incorrect range.");
            Assert(Pointer.SkipFromTo(3, 1).ToArray().SequenceEqual(new[] { 1, 2, 3, 4, 5 }),
                "IPointerArray SkipFromTo changed the source for a reversed range.");
            Assert(Pointer.To(int.MaxValue).ToArray().SequenceEqual(new[] { 1, 2, 3, 4, 5 }),
                "IPointerArray To overflowed for a very large bound.");
            Assert(Pointer.TakeFirst(int.MinValue).Length == 0,
                "IPointerArray TakeFirst overflowed for a very negative length.");
            Assert(Pointer.TakeLast(int.MinValue).Length == 0,
                "IPointerArray TakeLast overflowed for a very negative length.");
            Assert(Pointer.SkipFirst(int.MinValue).ToArray().SequenceEqual(new[] { 1, 2, 3, 4, 5 }),
                "IPointerArray SkipFirst overflowed for a very negative count.");
            Assert(Pointer.SkipLast(int.MinValue).ToArray().SequenceEqual(new[] { 1, 2, 3, 4, 5 }),
                "IPointerArray SkipLast overflowed for a very negative count.");

            var Result = Pointer.AsQueryable()
                .Where(Value => Value >= 2)
                .Select(Value => Value + 1)
                .ToArray();

            Assert(Result.SequenceEqual(new[] { 3, 4, 5, 6 }),
                "IPointerArray IQueryable pipeline returned an incorrect result.");
        }

        private static Table<Product, int> CreateProductTable()
        {
            var StoredItems = new List<(Product Value, ulong UpdateCode)>();
            var Items = new Monsajem_Incs.Collection.Array.Base.DynamicArray<
                (Product Value, ulong UpdateCode)>();

            Items._GetItem = Position => StoredItems[Position];
            Items._SetItem = (Position, Value) => StoredItems[Position] = Value;
            Items._DeleteByPosition = Position =>
            {
                StoredItems.RemoveAt(Position);
                Items.Length--;
            };
            Items._insert = (Value, Position) =>
            {
                StoredItems.Insert(Position, Value);
                Items.Length++;
            };

            var Table = new Table<Product, int>(
                Items,
                new MemoryRegister<ulong>(),
                Value => Value.Id,
                false);

            for (int i = 1; i <= 8; i++)
                Table.Insert(new Product { Id = i, Name = "Product " + i });

            return Table;
        }

        private static void TestTableQueryable()
        {
            var Table = CreateProductTable();

            var RangeResult = Table.AsQueryable(Value => Value.Id)
                .Where(Value => Value.Id >= 3 && Value.Id < 7)
                .OrderByDescending(Value => Value.Id)
                .Select(Value => Value.Id)
                .ToArray();

            Assert(RangeResult.SequenceEqual(new[] { 6, 5, 4, 3 }),
                "Table IQueryable index-range query returned an incorrect result.");

            var EqualityResult = Table.AsQueryable(Value => Value.Id)
                .Where(Value => Value.Id == 5)
                .Select(Value => Value.Id)
                .Single();
            Assert(EqualityResult == 5,
                "Table IQueryable equality index seek returned an incorrect result.");

            var ReversedComparisonResult = Table.AsQueryable(Value => Value.Id)
                .Where(Value => 6 > Value.Id && 2 <= Value.Id)
                .Select(Value => Value.Id)
                .OrderBy(Value => Value)
                .ToArray();
            Assert(ReversedComparisonResult.SequenceEqual(new[] { 2, 3, 4, 5 }),
                "Table IQueryable reversed comparison index seek returned an incorrect result.");

            // The no-argument method keeps the type produced by the table's
            // pre-existing IEnumerable<ValueInfo> contract.
            var InfoResult = Table.AsQueryable()
                .Where(Info => Info.Value.Id > 6)
                .Select(Info => Info.Value.Id)
                .ToArray();

            Assert(InfoResult.SequenceEqual(new[] { 7, 8 }),
                "Table AsQueryable changed the existing ValueInfo element type.");

            var FullScanResult = Table.AsValueQueryable()
                .Where(Value => Value.Name.EndsWith("8"))
                .Select(Value => Value.Id)
                .Single();

            Assert(FullScanResult == 8,
                "Table AsValueQueryable full-scan query returned an incorrect result.");

            var Part = Table.GetItems(new[] { 2, 4, 6 });
            var PartResult = Part.AsValueQueryable()
                .Select(Value => Value.Id)
                .OrderBy(Value => Value)
                .ToArray();

            Assert(PartResult.SequenceEqual(new[] { 2, 4, 6 }),
                "PartOfTable IQueryable query returned an incorrect result.");

            var PartRangeResult = Part.AsQueryable(Value => Value.Id)
                .Where(Value => Value.Id >= 4)
                .Select(Value => Value.Id)
                .ToArray();
            Assert(PartRangeResult.SequenceEqual(new[] { 4, 6 }),
                "PartOfTable primary-key range query returned an incorrect result.");
        }

        private static Table<PropertyProduct, int> CreatePropertyProductTable()
        {
            var StoredItems = new List<(PropertyProduct Value, ulong UpdateCode)>();
            var Items = new Monsajem_Incs.Collection.Array.Base.DynamicArray<
                (PropertyProduct Value, ulong UpdateCode)>();

            Items._GetItem = Position => StoredItems[Position];
            Items._SetItem = (Position, Value) => StoredItems[Position] = Value;
            Items._DeleteByPosition = Position =>
            {
                StoredItems.RemoveAt(Position);
                Items.Length--;
            };
            Items._insert = (Value, Position) =>
            {
                StoredItems.Insert(Position, Value);
                Items.Length++;
            };

            var Table = new Table<PropertyProduct, int>(
                Items,
                new MemoryRegister<ulong>(),
                Value => Value.Id,
                false);

            for (int i = 1; i <= 3; i++)
                Table.Insert(new PropertyProduct(i));

            return Table;
        }

        private static void TestPropertySelectorFallback()
        {
            var Table = CreatePropertyProductTable();
            PropertyProduct.ThrowOnFirstRead = true;

            try
            {
                AssertThrows<InvalidOperationException>(
                    () => Table.AsQueryable(Value => Value.Id)
                        .Where(Value => Value.Id >= 2)
                        .ToArray(),
                    "A property getter exception was skipped by index pushdown.");
            }
            finally
            {
                PropertyProduct.ThrowOnFirstRead = false;
            }
        }

        private static void TestTableQuerySafety()
        {
            var Table = CreateProductTable();

            // The same IQueryable root is used twice. The outer range predicate
            // must not be applied to the inner side of this self-join.
            var Root = Table.AsQueryable(Value => Value.Id);
            var SelfJoin = Root
                .Where(Value => Value.Id >= 3 && Value.Id <= 4)
                .Join(
                    Root,
                    Outer => Outer.Id % 2,
                    Inner => Inner.Id % 2,
                    (Outer, Inner) => Inner.Id)
                .OrderBy(Value => Value)
                .ToArray();

            Assert(SelfJoin.SequenceEqual(new[] { 1, 2, 3, 4, 5, 6, 7, 8 }),
                "A range predicate was incorrectly applied to both sides of a self-join.");

            // A captured variable is deliberately changed after GetEnumerator.
            // Index planning must not freeze its old value and omit valid rows.
            var MinimumId = 10;
            var CapturedQuery = Table.AsQueryable(Value => Value.Id)
                .Where(Value => Value.Id >= MinimumId)
                .Select(Value => Value.Id);

            using (var Reader = CapturedQuery.GetEnumerator())
            {
                MinimumId = 3;
                Assert(Reader.MoveNext() && Reader.Current == 3,
                    "Index planning froze a captured variable before enumeration.");
            }

            // An unsupported side-effecting term must not be skipped by
            // extracting only the key comparison from an && predicate.
            PredicateCalls = 0;
            var SideEffectQuery = Table.AsQueryable(Value => Value.Id)
                .Where(Value => CountPredicateCall(Value.Id) && Value.Id >= 3)
                .Select(Value => Value.Id)
                .ToArray();

            Assert(SideEffectQuery.SequenceEqual(new[] { 3, 4, 5, 6, 7, 8 }),
                "Mixed-predicate query returned an incorrect result.");
            Assert(PredicateCalls == 8,
                "Index optimization skipped evaluations of a mixed predicate.");

            // MakeKey tables share the primary Items array but have their own
            // sorted key positions and no key-to-primary-position map.
            var Secondary = Table.MakeKey<int>(Value => Value.Id % 2);
            AssertThrows<NotSupportedException>(
                () => Secondary.AsQueryable(),
                "Secondary-index AsQueryable must reject an unsafe scan.");
            AssertThrows<NotSupportedException>(
                () => Secondary.AsValueQueryable(),
                "Secondary-index AsValueQueryable must reject an unsafe scan.");
            AssertThrows<NotSupportedException>(
                () => Secondary.AsQueryable(Value => Value.Id),
                "Secondary-index indexed AsQueryable must reject an unsafe scan.");

            var SecondaryPart = Secondary.GetItems(Array.Empty<int>());
            AssertThrows<NotSupportedException>(
                () => SecondaryPart.AsValueQueryable(),
                "A PartOfTable over a secondary index must reject an unsafe scan.");
        }
    }
}
