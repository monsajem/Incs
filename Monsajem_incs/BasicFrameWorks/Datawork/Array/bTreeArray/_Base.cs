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

        // One array-owned interval cache. Each node represents one warmed leaf;
        // lazy offsets move a suffix of cached leaf ranges without visiting it.
        private sealed class CacheNode
        {
            public Leaf Leaf;
            public int Start;
            public int Length;
            public uint Priority;
            public int LazyOffset;
            public CacheNode Left;
            public CacheNode Right;
        }

        private Node _Root;
        private Leaf _FirstLeaf;
        private Leaf _LastLeaf;
        private int _MinimumOccupancy;

        // The only positional cache in the B+ tree; no cache state lives in nodes.
        private CacheNode _CacheRoot;
        private uint _CachePrioritySeed = 0xA341316Cu;
        private bool _CacheEnabled;

        /// <summary>
        /// Notifies when insertion or deletion changes an adjacent sequence.
        /// Before and Next are zero-based logical indexes after the operation.
        /// A null index represents a missing node, matching the Tree array contract.
        /// </summary>
        public Action<(int? Before, int? Next)> ChangedNextSequence;

        private void NotifyInsertedSequence(int Position)
        {
            ChangedNextSequence?.Invoke((
                Position > 0 ? Position - 1 : (int?)null,
                Position));
        }

        private void NotifyInsertedSequenceRange(int Start, int Count)
        {
            var Changed = ChangedNextSequence;
            if (Changed == null)
                return;

            for (int i = 0; i < Count; i++)
            {
                var Position = Start + i;
                Changed((
                    Position > 0 ? Position - 1 : (int?)null,
                    Position));
            }
        }

        /// <summary>
        /// Enables or disables the array-wide positional cache.
        /// The cache is disabled by default. Disabling it releases all cached ranges.
        /// </summary>
        public bool CacheEnabled
        {
            get => _CacheEnabled;
            set
            {
                if (_CacheEnabled == value)
                    return;

                _CacheEnabled = value;
                if (!value)
                    _CacheRoot = null;
            }
        }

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
            ResetPositionCache();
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
            var LeafStart = Position - LocalPosition;
            var OldLeafCount = Leaf.Items.Count;
            var HasFollowingLeaf = Leaf.Next != null;

            Leaf.Items.Insert(LocalPosition, Value);
            Length++;

            Leaf.Recalculate();
            if (Leaf.Items.Count > NodeCapacity)
                SplitLeaf(Leaf);
            else
                RefreshUpwards(Leaf.Parent);

            // Only cached leaves after the edited leaf move. The edited leaf
            // keeps its start; if it was already warm, update its new length.
            if (HasFollowingLeaf)
                ShiftCachedStarts(LeafStart + OldLeafCount, 1);
            UpdateCachedLeaf(LeafStart, Leaf, Leaf.Items.Count);
            NotifyInsertedSequence(Position);
        }

        private void InsertAtEnd(ValueType Value)
        {
            var Leaf = _LastLeaf;
            var OldLeafCount = Leaf.Items.Count;
            var LeafStart = Length - OldLeafCount;

            Leaf.Items.Add(Value);
            Length++;
            Leaf.Recalculate();

            if (Leaf.Items.Count > NodeCapacity)
                SplitLeaf(Leaf);
            else
                IncrementRightmostPath(Leaf);

            // Append has no cached suffix; only a previously warmed last leaf changes.
            UpdateCachedLeaf(LeafStart, Leaf, Leaf.Items.Count);
            NotifyInsertedSequence(Length - 1);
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
                NotifyInsertedSequenceRange(0, Snapshot.Length);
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
                NotifyInsertedSequenceRange(0, Values.Length);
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
                NotifyInsertedSequenceRange(0, ValuesLen);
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
                NotifyInsertedSequenceRange(0, Snapshot.Length);
                return;
            }

            base.Insert(From, SourceArray, SourceIndex, Count);
        }

        public override void DeleteByPosition(int Position)
        {
            if (Position < 0 || Position >= Length)
                throw new ArgumentOutOfRangeException(nameof(Position));

            var ChangedNextSequence = this.ChangedNextSequence;
            var (Leaf, LocalPosition) = FindLeaf(Position);
            var LeafStart = Position - LocalPosition;
            var OldLeafCount = Leaf.Items.Count;
            var HasFollowingLeaf = Leaf.Next != null;

            Leaf.Items.RemoveAt(LocalPosition);
            Length--;
            Leaf.Recalculate();

            if (ReferenceEquals(Leaf, _Root))
            {
                UpdateCachedLeaf(LeafStart, Leaf, Leaf.Items.Count);
            }
            else if (Leaf.Items.Count >= _MinimumOccupancy)
            {
                if (HasFollowingLeaf)
                    ShiftCachedStarts(LeafStart + OldLeafCount, -1);
                UpdateCachedLeaf(LeafStart, Leaf, Leaf.Items.Count);
                RefreshUpwards(Leaf.Parent);
            }
            else
                RebalanceLeaf(Leaf, LeafStart, OldLeafCount);

            if (ChangedNextSequence != null)
            {
                var Before = Position > 0 ? Position - 1 : (int?)null;
                var Next = Before.HasValue && Position < Length
                    ? Position
                    : (int?)null;
                ChangedNextSequence((Before, Next));
            }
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
            if (_CacheEnabled &&
                TryGetCachedLeaf(Position, out var CachedLeaf, out var CachedLocalPosition))
                return (CachedLeaf, CachedLocalPosition);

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

            // One interval warms the whole leaf only when the optional cache is enabled.
            if (_CacheEnabled)
                SetCachedLeaf(LeafStart, Result, Result.Items.Count);
            return (Result, Local);
        }

        private bool TryGetCachedLeaf(
            int Position,
            out Leaf Leaf,
            out int LocalPosition)
        {
            var Current = _CacheRoot;
            CacheNode Candidate = null;

            while (Current != null)
            {
                PushCacheOffset(Current);
                if (Current.Start <= Position)
                {
                    Candidate = Current;
                    Current = Current.Right;
                }
                else
                    Current = Current.Left;
            }

            if (Candidate != null &&
                Position - Candidate.Start >= 0 &&
                Position - Candidate.Start < Candidate.Length)
            {
                Leaf = Candidate.Leaf;
                LocalPosition = Position - Candidate.Start;
                return true;
            }

            Leaf = null;
            LocalPosition = 0;
            return false;
        }

        private CacheNode FindCacheNode(int Start)
        {
            var Current = _CacheRoot;
            while (Current != null)
            {
                PushCacheOffset(Current);
                if (Start < Current.Start)
                    Current = Current.Left;
                else if (Start > Current.Start)
                    Current = Current.Right;
                else
                    return Current;
            }

            return null;
        }

        private bool HasCachedLeaf(int Start, Leaf Leaf)
        {
            if (!_CacheEnabled)
                return false;

            var Cached = FindCacheNode(Start);
            return Cached != null && ReferenceEquals(Cached.Leaf, Leaf);
        }

        private void SetCachedLeaf(int Start, Leaf Leaf, int Count)
        {
            if (!_CacheEnabled)
                return;

            var Existing = FindCacheNode(Start);
            if (Existing != null)
            {
                if (ReferenceEquals(Existing.Leaf, Leaf))
                {
                    if (Count > 0)
                        Existing.Length = Count;
                    else
                        RemoveCachedLeaf(Start, Leaf);
                    return;
                }

                // A leaf replacement may reuse the same logical start after a merge.
                _CacheRoot = RemoveCacheNode(_CacheRoot, Start, out _);
            }

            if (Count <= 0)
                return;

            var Added = new CacheNode
            {
                Leaf = Leaf,
                Start = Start,
                Length = Count,
                Priority = NextCachePriority()
            };
            _CacheRoot = InsertCacheNode(_CacheRoot, Added);
        }

        private void UpdateCachedLeaf(int Start, Leaf Leaf, int Count)
        {
            if (!_CacheEnabled)
                return;

            var Cached = FindCacheNode(Start);
            if (Cached == null || !ReferenceEquals(Cached.Leaf, Leaf))
                return;

            if (Count > 0)
                Cached.Length = Count;
            else
                RemoveCachedLeaf(Start, Leaf);
        }

        private void RemoveCachedLeaf(int Start, Leaf Leaf)
        {
            if (!_CacheEnabled)
                return;

            var Cached = FindCacheNode(Start);
            if (Cached != null && ReferenceEquals(Cached.Leaf, Leaf))
                _CacheRoot = RemoveCacheNode(_CacheRoot, Start, out _);
        }

        private void ShiftCachedStarts(int Start, int Offset)
        {
            if (!_CacheEnabled || Offset == 0 || _CacheRoot == null)
                return;

            SplitCache(_CacheRoot, Start, out var Before, out var After);
            ApplyCacheOffset(After, Offset);
            _CacheRoot = MergeCache(Before, After);
        }

        private uint NextCachePriority()
        {
            unchecked
            {
                var Value = _CachePrioritySeed;
                Value ^= Value << 13;
                Value ^= Value >> 17;
                Value ^= Value << 5;
                _CachePrioritySeed = Value;
                return Value;
            }
        }

        private static void ApplyCacheOffset(CacheNode Node, int Offset)
        {
            if (Node == null || Offset == 0)
                return;

            unchecked
            {
                Node.Start += Offset;
                Node.LazyOffset += Offset;
            }
        }

        private static void PushCacheOffset(CacheNode Node)
        {
            if (Node == null || Node.LazyOffset == 0)
                return;

            var Offset = Node.LazyOffset;
            ApplyCacheOffset(Node.Left, Offset);
            ApplyCacheOffset(Node.Right, Offset);
            Node.LazyOffset = 0;
        }

        // Splits by logical start: Before contains starts < Start.
        private static void SplitCache(
            CacheNode Root,
            int Start,
            out CacheNode Before,
            out CacheNode After)
        {
            if (Root == null)
            {
                Before = null;
                After = null;
                return;
            }

            PushCacheOffset(Root);
            if (Root.Start < Start)
            {
                SplitCache(Root.Right, Start, out var Middle, out After);
                Root.Right = Middle;
                Before = Root;
            }
            else
            {
                SplitCache(Root.Left, Start, out Before, out var Middle);
                Root.Left = Middle;
                After = Root;
            }
        }

        private static CacheNode MergeCache(CacheNode Before, CacheNode After)
        {
            if (Before == null)
                return After;
            if (After == null)
                return Before;

            if (Before.Priority >= After.Priority)
            {
                PushCacheOffset(Before);
                Before.Right = MergeCache(Before.Right, After);
                return Before;
            }

            PushCacheOffset(After);
            After.Left = MergeCache(Before, After.Left);
            return After;
        }

        private static CacheNode InsertCacheNode(CacheNode Root, CacheNode Added)
        {
            if (Root == null)
                return Added;

            PushCacheOffset(Root);
            if (Added.Priority > Root.Priority)
            {
                SplitCache(Root, Added.Start, out Added.Left, out Added.Right);
                return Added;
            }

            if (Added.Start < Root.Start)
                Root.Left = InsertCacheNode(Root.Left, Added);
            else
                Root.Right = InsertCacheNode(Root.Right, Added);

            return Root;
        }

        private static CacheNode RemoveCacheNode(
            CacheNode Root,
            int Start,
            out CacheNode Removed)
        {
            if (Root == null)
            {
                Removed = null;
                return null;
            }

            PushCacheOffset(Root);
            if (Start < Root.Start)
                Root.Left = RemoveCacheNode(Root.Left, Start, out Removed);
            else if (Start > Root.Start)
                Root.Right = RemoveCacheNode(Root.Right, Start, out Removed);
            else
            {
                Removed = Root;
                return MergeCache(Root.Left, Root.Right);
            }

            return Root;
        }

        private void ResetPositionCache()
        {
            _CacheRoot = null;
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

            ResetPositionCache();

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

        private void RebalanceLeaf(Leaf Leaf, int LeafStart, int OriginalLeafCount)
        {
            var Parent = Leaf.Parent;
            var ChildIndex = Parent.Children.IndexOf(Leaf);

            var Left = ChildIndex > 0
                ? Parent.Children[ChildIndex - 1] as Leaf
                : null;
            var Right = ChildIndex + 1 < Parent.Children.Count
                ? Parent.Children[ChildIndex + 1] as Leaf
                : null;

            var LeftCount = Left == null ? 0 : Left.Items.Count;
            var RightCount = Right == null ? 0 : Right.Items.Count;
            var LeftStart = LeafStart - LeftCount;
            var RightStart = LeafStart + OriginalLeafCount;

            var WasLeafCached = HasCachedLeaf(LeafStart, Leaf);
            var WasLeftCached = Left != null && HasCachedLeaf(LeftStart, Left);
            var WasRightCached = Right != null && HasCachedLeaf(RightStart, Right);

            if (Left != null && LeftCount > _MinimumOccupancy)
            {
                RemoveCachedLeaf(LeftStart, Left);
                RemoveCachedLeaf(LeafStart, Leaf);
                ShiftCachedStarts(LeafStart + OriginalLeafCount, -1);

                var LastIndex = Left.Items.Count - 1;
                Leaf.Items.Insert(0, Left.Items[LastIndex]);
                Left.Items.RemoveAt(LastIndex);

                Left.Recalculate();
                Leaf.Recalculate();

                if (WasLeftCached)
                    SetCachedLeaf(LeftStart, Left, Left.Items.Count);
                if (WasLeafCached)
                    SetCachedLeaf(LeafStart - 1, Leaf, Leaf.Items.Count);

                RefreshUpwards(Parent);
                return;
            }

            if (Right != null && RightCount > _MinimumOccupancy)
            {
                RemoveCachedLeaf(LeafStart, Leaf);
                RemoveCachedLeaf(RightStart, Right);
                ShiftCachedStarts(RightStart + RightCount, -1);

                Leaf.Items.Add(Right.Items[0]);
                Right.Items.RemoveAt(0);

                Leaf.Recalculate();
                Right.Recalculate();

                if (WasLeafCached)
                    SetCachedLeaf(LeafStart, Leaf, Leaf.Items.Count);
                if (WasRightCached)
                    SetCachedLeaf(RightStart, Right, Right.Items.Count);

                RefreshUpwards(Parent);
                return;
            }

            if (Left != null)
            {
                RemoveCachedLeaf(LeftStart, Left);
                RemoveCachedLeaf(LeafStart, Leaf);
                ShiftCachedStarts(LeafStart + OriginalLeafCount, -1);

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
                if (WasLeftCached || WasLeafCached)
                    SetCachedLeaf(LeftStart, Left, Left.Items.Count);

                RebalanceBranchAfterDelete(Parent);
                return;
            }

            if (Right != null)
            {
                RemoveCachedLeaf(LeafStart, Leaf);
                RemoveCachedLeaf(RightStart, Right);
                ShiftCachedStarts(RightStart + RightCount, -1);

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
                if (WasLeafCached || WasRightCached)
                    SetCachedLeaf(LeafStart, Leaf, Leaf.Items.Count);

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
            _CacheRoot = null;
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
