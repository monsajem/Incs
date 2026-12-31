using Monsajem_Incs.Serialization;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Monsajem_Incs.Collection.Array.BTreeBased
{
    /// <summary>
    /// An indexable sequence backed by a B+ tree.
    /// Values are stored only in linked leaf nodes; internal nodes store child
    /// subtree sizes so an item can be located by its logical array index.
    /// </summary>
    public partial class Array<ValueType> :
        Base.IArray<ValueType, Array<ValueType>>,
        Serialization.ISerializable<(ValueType[] Values, int NodeCapacity)>
    {
        private const int DefaultNodeCapacity = 32;

        private abstract class Node
        {
            public Branch Parent;
            public int SubtreeCount;
            public ValueType LastValue;
            public bool HasValue;

            public abstract void Recalculate();
        }

        private sealed class Leaf : Node
        {
            public readonly List<ValueType> Items;
            public Leaf Previous;
            public Leaf Next;

            public Leaf(int Capacity)
            {
                // Reserve one overflow slot so the leaf does not resize before splitting.
                Items = new List<ValueType>(Capacity + 1);
            }

            public override void Recalculate()
            {
                SubtreeCount = Items.Count;
                HasValue = Items.Count > 0;
                LastValue = HasValue ? Items[Items.Count - 1] : default;
            }
        }

        private sealed class Branch : Node
        {
            public readonly List<Node> Children;
            // PrefixCounts[i] is the number of values in Children[0..i].
            public readonly int[] PrefixCounts;

            public Branch(int Capacity)
            {
                Children = new List<Node>(Capacity + 1);
                PrefixCounts = new int[Capacity + 1];
            }

            public override void Recalculate()
            {
                var Total = 0;
                for (int i = 0; i < Children.Count; i++)
                {
                    Total += Children[i].SubtreeCount;
                    PrefixCounts[i] = Total;
                }

                SubtreeCount = Total;
                HasValue = Children.Count > 0;
                LastValue = HasValue ? Children[Children.Count - 1].LastValue : default;
            }
        }

        // A single array-owned cache maps logical indexes to their leaf and
        // the leaf's first logical index. Leaves and branches do not own caches.
        private struct CacheEntry
        {
            public Leaf Leaf;
            public int LeafStart;
            public int UpdateCode;
        }

        private Node _Root;
        private Leaf _FirstLeaf;
        private Leaf _LastLeaf;
        private int _MinimumOccupancy;

        // This is the only positional cache in the B+ tree. Each array slot
        // can point to a leaf, so repeated random reads avoid another tree descent.
        private List<CacheEntry> _CacheData = new List<CacheEntry>();
        private int _CacheUpdateCode;

        /// <summary>
        /// Maximum number of values in a leaf or children in a branch.
        /// The value is fixed for the lifetime of this array.
        /// </summary>
        public int NodeCapacity { get; private set; }

        public Array()
            : this(DefaultNodeCapacity)
        {
        }

        public Array(int NodeCapacity)
        {
            InitializeStorage(NodeCapacity);
        }

        public Array(ValueType[] Values)
            : this(Values, DefaultNodeCapacity)
        {
        }

        public Array(ValueType[] Values, int NodeCapacity)
            : this(NodeCapacity)
        {
            if (Values == null)
                throw new ArgumentNullException(nameof(Values));

            BuildFromArray(Values, 0, Values.Length);
        }

        private void InitializeStorage(int NodeCapacity)
        {
            if (NodeCapacity < 4)
                throw new ArgumentOutOfRangeException(
                    nameof(NodeCapacity),
                    "B+ tree node capacity must be at least 4.");

            this.NodeCapacity = NodeCapacity;
            _MinimumOccupancy = (NodeCapacity + 1) / 2;

            var EmptyRoot = new Leaf(NodeCapacity);
            _Root = EmptyRoot;
            _FirstLeaf = EmptyRoot;
            _LastLeaf = EmptyRoot;
            Length = 0;
            InvalidatePositionCache(Length);
        }

        public override object MyOptions
        {
            get => null;
            set { }
        }

        public override ValueType this[int Position]
        {
            [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
            get
            {
                if (Position < 0 || Position >= Length)
                    throw new ArgumentOutOfRangeException(nameof(Position));

                var (Leaf, LocalPosition) = FindLeaf(Position);
                return Leaf.Items[LocalPosition];
            }
            [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
            set
            {
                if (Position < 0 || Position >= Length)
                    throw new ArgumentOutOfRangeException(nameof(Position));

                var (Leaf, LocalPosition) = FindLeaf(Position);
                Leaf.Items[LocalPosition] = value;

                // Replacing a non-last item leaves all navigation metadata
                // untouched. A changed leaf maximum propagates only through
                // ancestors for which this child is the rightmost child.
                if (LocalPosition == Leaf.Items.Count - 1)
                {
                    Leaf.LastValue = value;
                    var Child = (Node)Leaf;
                    var Parent = Leaf.Parent;
                    while (Parent != null &&
                        ReferenceEquals(Parent.Children[Parent.Children.Count - 1], Child))
                    {
                        Parent.LastValue = Child.LastValue;
                        Parent.HasValue = Child.HasValue;
                        Child = Parent;
                        Parent = Parent.Parent;
                    }
                }
            }
        }

        public override void Insert(ValueType Value)
        {
            InsertAtEnd(Value);
        }

        public override void Insert(ValueType Value, int Position)
        {
            if (Position < 0 || Position > Length)
                throw new ArgumentOutOfRangeException(nameof(Position));

            if (Position == Length)
            {
                InsertAtEnd(Value);
                return;
            }

            var (Leaf, LocalPosition) = FindLeaf(Position);
            Leaf.Items.Insert(LocalPosition, Value);
            Length++;
            InvalidatePositionCache(Length);

            Leaf.Recalculate();
            if (Leaf.Items.Count > NodeCapacity)
                SplitLeaf(Leaf);
            else
                RefreshUpwards(Leaf.Parent);
        }

        private void InsertAtEnd(ValueType Value)
        {
            var Leaf = _LastLeaf;
            Leaf.Items.Add(Value);
            Length++;
            InvalidatePositionCache(Length);
            Leaf.Recalculate();

            if (Leaf.Items.Count > NodeCapacity)
                SplitLeaf(Leaf);
            else
                IncrementRightmostPath(Leaf);
        }

        private void IncrementRightmostPath(Node Child)
        {
            var Parent = Child.Parent;
            while (Parent != null)
            {
                var LastIndex = Parent.Children.Count - 1;
                Parent.SubtreeCount++;
                Parent.PrefixCounts[LastIndex]++;
                Parent.LastValue = Child.LastValue;
                Parent.HasValue = Child.HasValue;

                Child = Parent;
                Parent = Parent.Parent;
            }
        }

        public override void Insert(int From, IEnumerable<ValueType> Values)
        {
            if (Values == null)
                throw new ArgumentNullException(nameof(Values));

            if (From == 0 && Length == 0)
            {
                var Snapshot = Values as ValueType[] ?? new List<ValueType>(Values).ToArray();
                BuildFromArray(Snapshot, 0, Snapshot.Length);
                return;
            }

            base.Insert(From, Values);
        }

        public override void Insert(int From, ValueType[] Values)
        {
            if (Values == null)
                throw new ArgumentNullException(nameof(Values));
            if (From < 0 || From > Length)
                throw new ArgumentOutOfRangeException(nameof(From));

            if (From == 0 && Length == 0)
            {
                BuildFromArray(Values, 0, Values.Length);
                return;
            }

            base.Insert(From, Values);
        }

        public override void Insert(int From, ValueType[] Values, int Values_From, int ValuesLen)
        {
            if (Values == null)
                throw new ArgumentNullException(nameof(Values));
            if (ValuesLen < 0)
                throw new ArgumentOutOfRangeException(nameof(ValuesLen));
            if (From < 0 || From > Length)
                throw new ArgumentOutOfRangeException(nameof(From));
            if (Values_From < 0 || Values_From > Values.Length ||
                ValuesLen > Values.Length - Values_From)
                throw new ArgumentOutOfRangeException(nameof(Values_From));
            if (ValuesLen == 0)
                return;

            if (From == 0 && Length == 0)
            {
                BuildFromArray(Values, Values_From, ValuesLen);
                return;
            }

            base.Insert(From, Values, Values_From, ValuesLen);
        }

        public override void Insert(
            int From,
            Base.IArray<ValueType> SourceArray,
            int SourceIndex,
            int Count)
        {
            if (SourceArray == null)
                throw new ArgumentNullException(nameof(SourceArray));
            if (Count < 0)
                throw new ArgumentOutOfRangeException(nameof(Count));
            if (From < 0 || From > Length)
                throw new ArgumentOutOfRangeException(nameof(From));
            if (SourceIndex < 0 || SourceIndex > SourceArray.Length ||
                Count > SourceArray.Length - SourceIndex)
                throw new ArgumentOutOfRangeException(nameof(SourceIndex));
            if (Count == 0)
                return;

            // Materializing a new/empty B+ tree from a range is best done as a
            // bulk build; this also snapshots self-insertion safely.
            if (From == 0 && Length == 0)
            {
                var Snapshot = new ValueType[Count];
                SourceArray.CopyTo(SourceIndex, Snapshot, 0, Count);
                BuildFromArray(Snapshot, 0, Snapshot.Length);
                return;
            }

            base.Insert(From, SourceArray, SourceIndex, Count);
        }

        public override void DeleteByPosition(int Position)
        {
            if (Position < 0 || Position >= Length)
                throw new ArgumentOutOfRangeException(nameof(Position));

            var (Leaf, LocalPosition) = FindLeaf(Position);
            Leaf.Items.RemoveAt(LocalPosition);
            Length--;
            InvalidatePositionCache(Length);
            Leaf.Recalculate();

            if (ReferenceEquals(Leaf, _Root))
                return;

            if (Leaf.Items.Count >= _MinimumOccupancy)
            {
                RefreshUpwards(Leaf.Parent);
                return;
            }

            RebalanceLeaf(Leaf);
        }

        /// <summary>
        /// Performs lower-bound search for a comparer-sorted sequence.
        /// A full-range search descends through B+ tree metadata; a sub-range
        /// search uses the common IArray implementation.
        /// </summary>
        public override (int Index, ValueType Value) BinarySearch(
            ValueType Key,
            int minNum,
            int maxNum)
        {
            if (minNum < 0 || maxNum < 0 ||
                minNum > Length || maxNum > Length - minNum)
                throw new ArgumentOutOfRangeException(nameof(minNum));

            if (minNum != 0 || maxNum != Length)
                return base.BinarySearch(Key, minNum, maxNum);

            var Current = _Root;
            var Offset = 0;
            var ValueComparer = Comparer;

            while (Current is Branch Branch)
            {
                var Low = 0;
                var High = Branch.Children.Count;
                while (Low < High)
                {
                    var Mid = Low + ((High - Low) / 2);
                    var Child = Branch.Children[Mid];

                    if (Child.HasValue &&
                        ValueComparer.Compare(Child.LastValue, Key) >= 0)
                        High = Mid;
                    else
                        Low = Mid + 1;
                }

                if (Low == Branch.Children.Count)
                    return (~Length, default);

                Offset += Low == 0 ? 0 : Branch.PrefixCounts[Low - 1];
                Current = Branch.Children[Low];
            }

            var CurrentLeaf = (Leaf)Current;
            var Start = 0;
            var End = CurrentLeaf.Items.Count;

            while (Start < End)
            {
                var Mid = Start + ((End - Start) / 2);
                if (ValueComparer.Compare(CurrentLeaf.Items[Mid], Key) < 0)
                    Start = Mid + 1;
                else
                    End = Mid;
            }

            var Index = Offset + Start;
            if (Start < CurrentLeaf.Items.Count &&
                ValueComparer.Compare(CurrentLeaf.Items[Start], Key) == 0)
                return (Index, CurrentLeaf.Items[Start]);

            return (~Index, default);
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public override System.Collections.Generic.IEnumerator<ValueType> GetEnumerator()
        {
            var Current = _FirstLeaf;
            while (Current != null)
            {
                for (int i = 0; i < Current.Items.Count; i++)
                    yield return Current.Items[i];

                Current = Current.Next;
            }
        }

        protected override Array<ValueType> MakeSameNew()
        {
            return new Array<ValueType>(NodeCapacity);
        }

        private (Leaf Leaf, int LocalPosition) FindLeaf(int Position)
        {
            var CacheData = _CacheData;
            var Cached = CacheData[Position];

            if (Cached.Leaf != null && Cached.UpdateCode == _CacheUpdateCode)
                return (Cached.Leaf, Position - Cached.LeafStart);

            var Current = _Root;
            var Local = Position;
            while (Current is Branch Branch)
            {
                var Low = 0;
                var High = Branch.Children.Count;
                var Target = Local + 1;

                // Prefix-count lower bound finds the child in logarithmic time.
                while (Low < High)
                {
                    var Mid = Low + ((High - Low) / 2);
                    if (Branch.PrefixCounts[Mid] >= Target)
                        High = Mid;
                    else
                        Low = Mid + 1;
                }

                var ChildIndex = Low;
                var BeforeCount = ChildIndex == 0 ? 0 : Branch.PrefixCounts[ChildIndex - 1];
                Local -= BeforeCount;
                Current = Branch.Children[ChildIndex];
            }

            var Result = (Leaf)Current;
            var LeafStart = Position - Local;

            // A cache miss resolves the whole leaf once. All its array indexes
            // are then served by this one array-level cache, including sequential
            // and repeated random accesses within that leaf.
            var Entry = new CacheEntry
            {
                Leaf = Result,
                LeafStart = LeafStart,
                UpdateCode = _CacheUpdateCode
            };
            for (int i = 0; i < Result.Items.Count; i++)
                CacheData[LeafStart + i] = Entry;

            return (Result, Local);
        }

        private void InvalidatePositionCache(int NewLength)
        {
            unchecked
            {
                _CacheUpdateCode++;
                if (_CacheUpdateCode == 0)
                {
                    // Avoid a stale-entry collision after version wraparound.
                    for (int i = 0; i < _CacheData.Count; i++)
                        _CacheData[i] = default;
                    _CacheUpdateCode = 1;
                }
            }

            // Match the array length without clearing existing entries. Their
            // version is now stale, just as in TreeBased.Array's cache model.
            if (_CacheData.Count > NewLength)
                _CacheData.RemoveRange(NewLength, _CacheData.Count - NewLength);
            else
                while (_CacheData.Count < NewLength)
                    _CacheData.Add(default);
        }

        private void ResetPositionCache(int NewLength)
        {
            unchecked
            {
                _CacheUpdateCode++;
                if (_CacheUpdateCode == 0)
                    _CacheUpdateCode = 1;
            }

            _CacheData = new List<CacheEntry>(NewLength);
            for (int i = 0; i < NewLength; i++)
                _CacheData.Add(default);
        }

        public override void CopyTo(
            int sourceIndex,
            ValueType[] destination,
            int destinationIndex,
            int Count)
        {
            if (destination == null)
                throw new ArgumentNullException(nameof(destination));
            if (Count == 0)
                return;
            if (Count < 0 || sourceIndex < 0 || destinationIndex < 0 ||
                sourceIndex > Length || Count > Length - sourceIndex ||
                destinationIndex > destination.Length || Count > destination.Length - destinationIndex)
                throw new ArgumentOutOfRangeException(nameof(Count));

            var (CurrentLeaf, LocalPosition) = FindLeaf(sourceIndex);
            var Remaining = Count;
            while (Remaining > 0)
            {
                var InLeaf = Math.Min(Remaining, CurrentLeaf.Items.Count - LocalPosition);
                CurrentLeaf.Items.CopyTo(LocalPosition, destination, destinationIndex, InLeaf);

                Remaining -= InLeaf;
                destinationIndex += InLeaf;
                CurrentLeaf = CurrentLeaf.Next;
                LocalPosition = 0;
            }
        }

        private void BuildFromArray(ValueType[] Values, int Start, int Count)
        {
            if (Values == null)
                throw new ArgumentNullException(nameof(Values));
            if (Start < 0 || Count < 0 || Start > Values.Length ||
                Count > Values.Length - Start)
                throw new ArgumentOutOfRangeException(nameof(Start));

            ResetPositionCache(Count);

            if (Count <= NodeCapacity)
            {
                var RootLeaf = new Leaf(NodeCapacity);
                for (int i = 0; i < Count; i++)
                    RootLeaf.Items.Add(Values[Start + i]);

                RootLeaf.Recalculate();
                _Root = RootLeaf;
                _FirstLeaf = RootLeaf;
                _LastLeaf = RootLeaf;
                Length = Count;
                return;
            }

            // Build leaves at balanced occupancy, then build each internal
            // level bottom-up. No per-item tree descent or repeated split occurs.
            var LeafCount = (Count + NodeCapacity - 1) / NodeCapacity;
            var BaseLeafSize = Count / LeafCount;
            var ExtraLeaves = Count % LeafCount;
            var Level = new List<Node>(LeafCount);
            Leaf Previous = null;
            var Offset = Start;

            for (int i = 0; i < LeafCount; i++)
            {
                var ItemCount = BaseLeafSize + (i < ExtraLeaves ? 1 : 0);
                var CurrentLeaf = new Leaf(NodeCapacity);
                for (int j = 0; j < ItemCount; j++)
                    CurrentLeaf.Items.Add(Values[Offset + j]);

                CurrentLeaf.Recalculate();
                CurrentLeaf.Previous = Previous;
                if (Previous != null)
                    Previous.Next = CurrentLeaf;
                else
                    _FirstLeaf = CurrentLeaf;

                Previous = CurrentLeaf;
                Level.Add(CurrentLeaf);
                Offset += ItemCount;
            }

            _LastLeaf = Previous;

            while (Level.Count > 1)
            {
                var ParentCount = (Level.Count + NodeCapacity - 1) / NodeCapacity;
                var BaseChildCount = Level.Count / ParentCount;
                var ExtraChildren = Level.Count % ParentCount;
                var NextLevel = new List<Node>(ParentCount);
                var ChildOffset = 0;

                for (int i = 0; i < ParentCount; i++)
                {
                    var ChildCount = BaseChildCount + (i < ExtraChildren ? 1 : 0);
                    var Parent = new Branch(NodeCapacity);

                    for (int j = 0; j < ChildCount; j++)
                    {
                        var Child = Level[ChildOffset++];
                        Child.Parent = Parent;
                        Parent.Children.Add(Child);
                    }

                    Parent.Recalculate();
                    NextLevel.Add(Parent);
                }

                if (ParentCount == 1)
                {
                    _Root = NextLevel[0];
                    _Root.Parent = null;
                    break;
                }

                Level = NextLevel;
            }

            Length = Count;
        }

        private static void Recalculate(Node Node)
        {
            Node.Recalculate();
        }

        private void RefreshUpwards(Node Node)
        {
            while (Node != null)
            {
                Recalculate(Node);
                Node = Node.Parent;
            }
        }

        private void SplitLeaf(Leaf Leaf)
        {
            var SplitPosition = Leaf.Items.Count / 2;
            var Right = new Leaf(NodeCapacity);

            for (int i = SplitPosition; i < Leaf.Items.Count; i++)
                Right.Items.Add(Leaf.Items[i]);
            Leaf.Items.RemoveRange(
                SplitPosition,
                Leaf.Items.Count - SplitPosition);

            Leaf.Recalculate();
            Right.Recalculate();

            Right.Next = Leaf.Next;
            Right.Previous = Leaf;
            if (Leaf.Next != null)
                Leaf.Next.Previous = Right;
            else
                _LastLeaf = Right;

            Leaf.Next = Right;

            var Parent = Leaf.Parent;
            if (Parent == null)
            {
                var NewRoot = new Branch(NodeCapacity);
                NewRoot.Children.Add(Leaf);
                NewRoot.Children.Add(Right);
                Leaf.Parent = NewRoot;
                Right.Parent = NewRoot;
                NewRoot.Recalculate();
                _Root = NewRoot;
                return;
            }

            var ChildIndex = Parent.Children.IndexOf(Leaf);
            Parent.Children.Insert(ChildIndex + 1, Right);
            Right.Parent = Parent;

            RefreshUpwards(Parent);
            if (Parent.Children.Count > NodeCapacity)
                SplitBranch(Parent);
        }

        private void SplitBranch(Branch Branch)
        {
            var SplitPosition = Branch.Children.Count / 2;
            var Right = new Branch(NodeCapacity);

            for (int i = SplitPosition; i < Branch.Children.Count; i++)
                Right.Children.Add(Branch.Children[i]);
            Branch.Children.RemoveRange(
                SplitPosition,
                Branch.Children.Count - SplitPosition);

            for (int i = 0; i < Right.Children.Count; i++)
                Right.Children[i].Parent = Right;

            Branch.Recalculate();
            Right.Recalculate();

            var Parent = Branch.Parent;
            if (Parent == null)
            {
                var NewRoot = new Branch(NodeCapacity);
                NewRoot.Children.Add(Branch);
                NewRoot.Children.Add(Right);
                Branch.Parent = NewRoot;
                Right.Parent = NewRoot;
                NewRoot.Recalculate();
                _Root = NewRoot;
                return;
            }

            var ChildIndex = Parent.Children.IndexOf(Branch);
            Parent.Children.Insert(ChildIndex + 1, Right);
            Right.Parent = Parent;

            RefreshUpwards(Parent);
            if (Parent.Children.Count > NodeCapacity)
                SplitBranch(Parent);
        }

        private void RebalanceLeaf(Leaf Leaf)
        {
            var Parent = Leaf.Parent;
            var ChildIndex = Parent.Children.IndexOf(Leaf);

            var Left = ChildIndex > 0
                ? Parent.Children[ChildIndex - 1] as Leaf
                : null;
            var Right = ChildIndex + 1 < Parent.Children.Count
                ? Parent.Children[ChildIndex + 1] as Leaf
                : null;

            if (Left != null && Left.Items.Count > _MinimumOccupancy)
            {
                var LastIndex = Left.Items.Count - 1;
                Leaf.Items.Insert(0, Left.Items[LastIndex]);
                Left.Items.RemoveAt(LastIndex);

                Left.Recalculate();
                Leaf.Recalculate();
                RefreshUpwards(Parent);
                return;
            }

            if (Right != null && Right.Items.Count > _MinimumOccupancy)
            {
                Leaf.Items.Add(Right.Items[0]);
                Right.Items.RemoveAt(0);

                Leaf.Recalculate();
                Right.Recalculate();
                RefreshUpwards(Parent);
                return;
            }

            if (Left != null)
            {
                Left.Items.AddRange(Leaf.Items);
                Left.Next = Leaf.Next;
                if (Leaf.Next != null)
                    Leaf.Next.Previous = Left;
                else
                    _LastLeaf = Left;

                Parent.Children.RemoveAt(ChildIndex);
                Leaf.Parent = null;
                Leaf.Previous = null;
                Leaf.Next = null;

                Left.Recalculate();
                RebalanceBranchAfterDelete(Parent);
                return;
            }

            if (Right != null)
            {
                Leaf.Items.AddRange(Right.Items);
                Leaf.Next = Right.Next;
                if (Right.Next != null)
                    Right.Next.Previous = Leaf;
                else
                    _LastLeaf = Leaf;

                Parent.Children.RemoveAt(ChildIndex + 1);
                Right.Parent = null;
                Right.Previous = null;
                Right.Next = null;

                Leaf.Recalculate();
                RebalanceBranchAfterDelete(Parent);
            }
        }

        private void RebalanceBranchAfterDelete(Branch Branch)
        {
            Branch.Recalculate();

            var Parent = Branch.Parent;
            if (Parent == null)
            {
                if (Branch.Children.Count == 1)
                {
                    _Root = Branch.Children[0];
                    _Root.Parent = null;
                    Branch.Children.Clear();
                }
                else if (Branch.Children.Count == 0)
                {
                    InitializeEmptyRoot();
                }
                else
                    Branch.Recalculate();

                return;
            }

            if (Branch.Children.Count >= _MinimumOccupancy)
            {
                RefreshUpwards(Parent);
                return;
            }

            var ChildIndex = Parent.Children.IndexOf(Branch);
            var Left = ChildIndex > 0
                ? Parent.Children[ChildIndex - 1] as Branch
                : null;
            var Right = ChildIndex + 1 < Parent.Children.Count
                ? Parent.Children[ChildIndex + 1] as Branch
                : null;

            if (Left != null && Left.Children.Count > _MinimumOccupancy)
            {
                var LastIndex = Left.Children.Count - 1;
                var Moved = Left.Children[LastIndex];
                Left.Children.RemoveAt(LastIndex);
                Branch.Children.Insert(0, Moved);
                Moved.Parent = Branch;

                Left.Recalculate();
                Branch.Recalculate();
                RefreshUpwards(Parent);
                return;
            }

            if (Right != null && Right.Children.Count > _MinimumOccupancy)
            {
                var Moved = Right.Children[0];
                Right.Children.RemoveAt(0);
                Branch.Children.Add(Moved);
                Moved.Parent = Branch;

                Right.Recalculate();
                Branch.Recalculate();
                RefreshUpwards(Parent);
                return;
            }

            if (Left != null)
            {
                Left.Children.AddRange(Branch.Children);
                for (int i = 0; i < Branch.Children.Count; i++)
                    Branch.Children[i].Parent = Left;

                Parent.Children.RemoveAt(ChildIndex);
                Branch.Children.Clear();
                Branch.Parent = null;

                Left.Recalculate();
                RebalanceBranchAfterDelete(Parent);
                return;
            }

            if (Right != null)
            {
                Branch.Children.AddRange(Right.Children);
                for (int i = 0; i < Right.Children.Count; i++)
                    Right.Children[i].Parent = Branch;

                Parent.Children.RemoveAt(ChildIndex + 1);
                Right.Children.Clear();
                Right.Parent = null;

                Branch.Recalculate();
                RebalanceBranchAfterDelete(Parent);
            }
        }

        private void InitializeEmptyRoot()
        {
            var EmptyRoot = new Leaf(NodeCapacity);
            _Root = EmptyRoot;
            _FirstLeaf = EmptyRoot;
            _LastLeaf = EmptyRoot;
            Length = 0;
            InvalidatePositionCache(Length);
        }

        (ValueType[] Values, int NodeCapacity)
            Serialization.ISerializable<(ValueType[] Values, int NodeCapacity)>.GetData()
        {
            return (ToArray(), NodeCapacity);
        }

        void Serialization.ISerializable<(ValueType[] Values, int NodeCapacity)>.SetData(
            (ValueType[] Values, int NodeCapacity) Data)
        {
            Comparer = System.Collections.Generic.Comparer<ValueType>.Default;
            InitializeStorage(Data.NodeCapacity);
            if (Data.Values != null)
                BuildFromArray(Data.Values, 0, Data.Values.Length);
        }
    }
}
