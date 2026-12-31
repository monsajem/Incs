using Monsajem_Incs.Serialization;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Monsajem_Incs.Collection.Array.TreeBased
{
    public partial class Array<ValueType> :
        Base.IArray<ValueType, Array<ValueType>>,
#if DEBUG
        Serialization.ISerializable<(Array<ValueType>.Node Root, int Len,
            ArrayBased.DynamicSize.Array<ValueType> ItemsForDebug)>
#else
        Serialization.ISerializable<(Array<ValueType>.Node Root, int Len)>
#endif
    {

        public Array()
        { }
        public Array(ValueType[] Values)
        {
            Insert(Values);
        }

        public Action<(Node Before, Node Next)> ChangedNextSequence;

#if DEBUG
        private Array.ArrayBased.DynamicSize.Array<ValueType> ItemsForDebug =
            new(100);

        private void SyncDebugComparer()
        {
            ItemsForDebug.Comparer = Comparer;
        }

        private void CheckBugs()
        {
            // The debug mirror must use the same ordering as the tree. Use
            // binary lookup below so invariant checks remain practical for
            // large collections.
            SyncDebugComparer();

            (int Len, int Deep) CheckInners(Node Current)
            {
                var Next = Current.Next;
                var Before = Current.Before;
                var NextLen = 0;
                var BeforeLen = 0;
                var NextDeep = 0;
                var BeforeDeep = 0;

                if (Next != null)
                {
                    var Result = CheckInners(Next);
                    NextLen = Result.Len;
                    NextDeep = Result.Deep;
                }

                if (Before != null)
                {
                    var Result = CheckInners(Before);
                    BeforeLen = Result.Len;
                    BeforeDeep = Result.Deep;
                }

                if (Current.Balance > 1 || Current.Balance < -1)
                    throw new Exception("Balance Faild!");
                if (Current.Holder == null && Current != Root)
                    throw new Exception("Some Data lost!");

                if (Current.NextDeep != NextDeep)
                    throw new Exception("Data not correct!");
                if (Current.NextLen != NextLen)
                    throw new Exception("Data not correct!");

                if (Next != null)
                {
                    if (Current.Next.Holder != Current)
                        throw new Exception("Some Data lost!");
                }

                if (Current.BeforeDeep != BeforeDeep)
                    throw new Exception("Data not correct!");
                if (Current.BeforeLen != BeforeLen)
                    throw new Exception("Data not correct!");

                if (Current.Before != null)
                {
                    if (Current.Before.Holder != Current)
                        throw new Exception("Some Data lost!");
                }

                if (Current.Holder != null)
                {
                    if (Current.Holder == Current)
                        throw new Exception("infinity loop!");

                    if (Current.IsNext && Current != Current.Holder.Next)
                        throw new Exception("Some Data lost!");
                    else if (Current.IsNext == false && Current != Current.Holder.Before)
                        throw new Exception("Some Data lost!");
                    // ItemsForDebug represents logical array order, not comparer order.
                    // Structural reachability and the parent/child reference checks above
                    // already validate this holder; BinarySearch is invalid for unsorted arrays.
                }

                return (NextLen + BeforeLen + 1, Math.Max(NextDeep, BeforeDeep) + 1);
            }

            if (Root != null)
            {
                if (CheckInners(Root).Len != Length)
                    throw new Exception("Length is wrong or bad data exist!");
            }

            for (int i = 0; i < ItemsForDebug.Length; i++)
            {
                var ItemValue = ItemsForDebug[i];

                // When enabled, exercise both cache levels through the public
                // indexer after every structural mutation in Debug builds.
                if (_cacheEnabled &&
                    Comparer.Compare(this[i], ItemValue) != 0)
                    throw new Exception("Cached Item is not correct!");

                var Current = GetItem(i, out var Before, out var Next);
                if (Current == null || Comparer.Compare(Current.Value, ItemValue) != 0)
                    throw new Exception("Some Item lost!");

            }
        }
#endif

        private Node _Root;
        public Node Root { get => _Root; set { _Root = value; } }
        public List<Node> CacheData = new List<Node>();
        private UInt64 CacheUpdateCode;

        // A direct-mapped, fixed-size second-level cache. The full index is
        // stored with each entry, so hash collisions can only cause misses.
        private const int IndexCacheCapacity = 128;
        private const int IndexCacheMask = IndexCacheCapacity - 1;

        private struct IndexCacheEntry
        {
            public int Position;
            public Node Value;
        }

        private IndexCacheEntry[] _indexCache;
        private IndexCacheEntry[] _indexCacheBuffer;

        private bool _cacheEnabled;
        public bool CacheEnabled
        {
            get => _cacheEnabled;
            set
            {
                if (_cacheEnabled == value)
                    return;

                _cacheEnabled = value;
                ResetCache();
            }
        }

        private void ResetCache()
        {
            if (CacheEnabled)
            {
                CacheData = new List<Node>(Length);
                for (int i = 0; i < Length; i++)
                    CacheData.Add(null);

                // Allocate both buffers only when caching is enabled. All
                // subsequent insert/delete maintenance reuses these arrays.
                _indexCache = new IndexCacheEntry[IndexCacheCapacity];
                _indexCacheBuffer = new IndexCacheEntry[IndexCacheCapacity];
            }
            else
            {
                CacheData = new List<Node>();
                _indexCache = null;
                _indexCacheBuffer = null;
            }

            AdvanceCacheGeneration();
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void AdvanceCacheGeneration()
        {
            unchecked
            {
                CacheUpdateCode++;
            }

            // Avoid the theoretical stale-entry match after UInt64 wraparound.
            if (CacheUpdateCode == 0)
            {
                CacheUpdateCode = 1;
                for (int i = 0; i < CacheData.Count; i++)
                {
                    var Cached = CacheData[i];
                    if (Cached != null)
                        Cached.UpdateCode = 0;
                }
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void StoreCachedNode(
            int Position,
            Node Current,
            List<Node> PrimaryCache,
            UInt64 Generation)
        {
            PrimaryCache[Position] = Current;
            Current.UpdateCode = Generation;
            Current.UpdatePosition = Position;

            var SecondaryCache = _indexCache;
            if (SecondaryCache != null)
            {
                var Slot = Position & IndexCacheMask;
                SecondaryCache[Slot].Position = Position;
                SecondaryCache[Slot].Value = Current;
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private bool TryGetSecondaryCache(int Position, out Node Current)
        {
            var SecondaryCache = _indexCache;
            if (SecondaryCache != null)
            {
                var Entry = SecondaryCache[Position & IndexCacheMask];
                if (Entry.Value != null && Entry.Position == Position)
                {
                    Current = Entry.Value;
                    return true;
                }
            }

            Current = null;
            return false;
        }

        // Rebuild into the spare fixed-size buffer. Rehashing is bounded by
        // 128 entries, uses no per-operation allocations, and a collision
        // merely evicts one cache entry rather than compromising correctness.
        private void ShiftSecondaryCacheAfterInsert(int Position)
        {
            var Source = _indexCache;
            if (Source == null)
                return;

            // Appending does not move any existing index.
            if (Position == Length - 1)
                return;

            // The spare buffer is empty: every previous rebuild clears the
            // old source entries while scanning them.
            var Target = _indexCacheBuffer;

            for (int i = 0; i < Source.Length; i++)
            {
                var Entry = Source[i];
                Source[i].Value = null;

                if (Entry.Value == null)
                    continue;

                var NewPosition = Entry.Position >= Position
                    ? Entry.Position + 1
                    : Entry.Position;
                var Slot = NewPosition & IndexCacheMask;

                Target[Slot].Position = NewPosition;
                Target[Slot].Value = Entry.Value;
            }

            _indexCache = Target;
            _indexCacheBuffer = Source;
        }

        private void ShiftSecondaryCacheAfterDelete(int Position)
        {
            var Source = _indexCache;
            if (Source == null)
                return;

            // Deleting the last item needs only an exact-key removal.
            if (Position == Length)
            {
                var LastSlot = Position & IndexCacheMask;
                if (Source[LastSlot].Position == Position)
                    Source[LastSlot].Value = null;
                return;
            }

            var Target = _indexCacheBuffer;

            for (int i = 0; i < Source.Length; i++)
            {
                var Entry = Source[i];
                Source[i].Value = null;

                if (Entry.Value == null || Entry.Position == Position)
                    continue;

                var NewPosition = Entry.Position > Position
                    ? Entry.Position - 1
                    : Entry.Position;
                var Slot = NewPosition & IndexCacheMask;

                Target[Slot].Position = NewPosition;
                Target[Slot].Value = Entry.Value;
            }

            _indexCache = Target;
            _indexCacheBuffer = Source;
        }

        public class Node
        {
            public Node(ValueType Value, Array<ValueType> Collector)
            {
                this.Value = Value;
                this.Collector = Collector;
            }

            public Array<ValueType> Collector;
            public UInt64 UpdateCode { get; set; }
            public int UpdatePosition { get; set; }
            public int Balance { get => NextDeep - BeforeDeep; }
            public int NextDeep { get; set; }
            public int BeforeDeep { get; set; }
            public int NextLen { get; set; }
            public int BeforeLen { get; set; }
            public ValueType Value { get; set; }


            public Node _Holder;
            public Node Holder { get => _Holder; set { _Holder = value; } }

            public bool IsNext { get; set; }

            private Node _Next;
            public Node Next { get => _Next; set { _Next = value; } }

            private Node _Before;
            public Node Before { get => _Before; set { _Before = value; } }

            [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
            public Node FindNextSequnce()
            {
                Node holder = default;
                var next = Next;
                if (next != null)
                {
                    while (next != null)
                    {
                        holder = next;
                        next = next.Before;
                    }
                }
                else
                {
                    holder = Holder;
                    if (IsNext == true)
                    {
                        while (holder != null && holder.IsNext == true)
                            holder = holder.Holder;
                        if (holder != null)
                            holder = holder.Holder;
                    }
                }
                return holder;
            }

            public Node FindBeforeSequnce()
            {
                Node holder = default;
                var before = Before;
                if (before != null)
                {
                    while (before != null)
                    {
                        holder = before;
                        before = before.Next;
                    }
                }
                else
                {
                    holder = Holder;
                    if (IsNext == false)
                    {
                        while (holder != null && holder.IsNext == false)
                            holder = holder.Holder;
                        if (holder != null)
                            holder = holder.Holder;
                    }
                }
                return holder;
            }

            public override string ToString()
            {
                return Holder == null ? "Root" : IsNext ? $"Body next: {Value}" : $"Body before: {Value}";
            }
        }

        private Node GetItem(
            int position,
            out Node Before,
            out Node Next)
        {
            var UseCache = this.CacheEnabled;
            List<Node> CacheData = null;
            UInt64 CacheUpdateCode = 0;
            if (UseCache)
            {
                CacheData = this.CacheData;
                CacheUpdateCode = this.CacheUpdateCode;
            }

            Before = default;
            Next = default;
            if (position < 0)
                throw new Exception("Position must start at zero.");
            position++;
            var Current = Root;
            var CurrentPosition = 0;
            while (Current != null)
            {
                var cmp = position - (Current.BeforeLen + 1);
                if (UseCache && cmp >= 0)
                {
                    var CP = CurrentPosition + Current.BeforeLen;
                    StoreCachedNode(CP, Current, CacheData, CacheUpdateCode);
                }
                if (cmp == 0)
                    return Current;
                else if (cmp > 0)
                {
                    Before = Current;
                    var AddNewLen = Current.BeforeLen + 1;
                    position -= AddNewLen;
                    CurrentPosition += AddNewLen;
                    Current = Current.Next;
                }
                else
                {
                    Next = Current;
                    Current = Current.Before;
                }
            }

            return null;
        }

        public override ValueType this[int Position]
        {
            get
            {
                if (Position < 0 || Position >= Length)
                    throw new ArgumentOutOfRangeException(nameof(Position));

                if (_cacheEnabled)
                {
                    var Generation = CacheUpdateCode;
                    var Primary = CacheData;
                    var Data = Primary[Position];
                    if (Data != null &&
                        Data.UpdateCode == Generation &&
                        Data.UpdatePosition == Position)
                        return Data.Value;

                    if (TryGetSecondaryCache(Position, out var Secondary))
                    {
                        Primary[Position] = Secondary;
                        Secondary.UpdateCode = Generation;
                        Secondary.UpdatePosition = Position;
                        return Secondary.Value;
                    }
                }

                return GetItem(Position, out _, out _).Value;
            }
            set
            {
                if (Position < 0 || Position >= Length)
                    throw new ArgumentOutOfRangeException(nameof(Position));

                GetItem(Position, out var x, out var y).Value = value;
#if DEBUG
                ItemsForDebug[Position] = value;
                CheckBugs();
#endif
            }
        }

        public override void Insert(ValueType Value, int Position)
        {
            if (Position < 0 || Position > Length)
                throw new ArgumentOutOfRangeException(nameof(Position));

            Node Before; Node Next;
            var Current = GetItem(Position, out Before, out Next);
            Insert(Value, Current, Before, Next, Position);

#if DEBUG
            ItemsForDebug.Insert(Value, Position);
            CheckBugs();
#endif
        }

        public override int BinaryInsert(ValueType Value)
        {
            Node Before; Node Next; int Pos;
            var Current = Find(Value, out Before, out Next, out Pos);
            Insert(Value, Current, Before, Next, Pos);

#if DEBUG
            // BinaryInsert is an ordered insertion, not a unique-key insertion.
            // Keep the debug mirror at the exact same position so equal keys
            // remain supported and the mirror stays aligned with the tree.
            ItemsForDebug.Insert(Value, Pos);
            CheckBugs();
#endif
            return Pos;
        }

        public override (int Index, ValueType Value) BinarySearch(ValueType key, int minNum, int maxNum)
        {
            if (minNum < 0 || maxNum < 0 ||
                minNum > Length || maxNum > Length - minNum)
                throw new ArgumentOutOfRangeException(nameof(minNum));

            if (minNum == 0 && maxNum == Length)
            {
                int Pos;
                var Current = Find(key, out _, out _, out Pos);
                var Result = Current != null
                    ? (Index: Pos, Value: Current.Value)
                    : (Index: ~Pos, Value: default(ValueType));
#if DEBUG
                CheckBugs();
                SyncDebugComparer();
                if (Result.Index >= 0 &&
                    Comparer.Compare(ItemsForDebug[Result.Index], key) != 0)
                    throw new Exception("Binary search result is wrong!");
#endif
                return Result;
            }

            var Start = minNum;
            var End = minNum + maxNum;
            while (Start < End)
            {
                var Mid = Start + ((End - Start) / 2);
                if (Comparer.Compare(this[Mid], key) < 0)
                    Start = Mid + 1;
                else
                    End = Mid;
            }

            if (Start < minNum + maxNum)
            {
                var Value = this[Start];
                if (Comparer.Compare(Value, key) == 0)
                    return (Start, Value);
            }
            return (~Start, default);
        }

        private void Insert(ValueType Value, Node Current, Node Before, Node Next, int Position)
        {
            if (Root == null)
            {
                Current = new Node(Value, this);
                Root = Current;
                goto End;
            }

            if (Current != null)
            {
                Next = Current;
                Before = Next.Before;
                if (Before != null)
                {
                    while (Before.Next != null)
                        Before = Before.Next;
                    Next = null;
                }
            }
            else if (Before != null && Next != null)
            {
                if (Before.NextDeep > Next.BeforeDeep)
                    Before = null;
            }
            Current = new Node(Value, this);

            if (Before != null)
            {
                Current.IsNext = true;
                Current.Holder = Before;
                Next = Before.Next;
                Before.Next = Current;
                if (Next != null)
                {
                    Current.Next = Next;
                    Current.NextLen = Next.NextLen + Next.BeforeLen + 1;
                    Next.Holder = Current;
                    Current.NextDeep = Math.Max(Next.BeforeDeep, Next.NextDeep) + 1;
                    Before.NextLen = Current.NextLen;
                    Before.NextDeep = Current.NextDeep;
                    Current = Next;
                }
            }
            else
            {
                Current.IsNext = false;
                Current.Holder = Next;
                Before = Next.Before;
                Next.Before = Current;
                if (Before != null)
                {
                    Current.Before = Before;
                    Current.BeforeLen = Before.NextLen + Before.BeforeLen + 1;
                    Before.Holder = Current;
                    Current.BeforeDeep = Math.Max(Before.BeforeDeep, Before.NextDeep) + 1;
                    Next.BeforeLen = Current.BeforeLen;
                    Next.BeforeDeep = Current.BeforeDeep;
                    Current = Before;
                }
            }
            FixBalance(Current);

        End:
            Length++;

            if (_cacheEnabled)
            {
                AdvanceCacheGeneration();
                CacheData.Add(null);
                ShiftSecondaryCacheAfterInsert(Position);
            }

            ChangedNextSequence?.Invoke((Current.FindBeforeSequnce(), Current));

        }

        public override void DeleteByPosition(int Position)
        {
            if (Position < 0 || Position >= Length)
                throw new ArgumentOutOfRangeException(nameof(Position));

            var Item = GetItem(Position, out _, out _);

            Node BeforeSequnce = default;
            var ChangedNextSequence = this.ChangedNextSequence;
            if (ChangedNextSequence != null)
                BeforeSequnce = Item.FindBeforeSequnce();

            Drop(Item);
            Length--;

            if (_cacheEnabled)
            {
                AdvanceCacheGeneration();
                CacheData.RemoveAt(this.Length);
                ShiftSecondaryCacheAfterDelete(Position);
            }

            ChangedNextSequence?.Invoke((BeforeSequnce, BeforeSequnce?.FindNextSequnce()));

#if DEBUG
            ItemsForDebug.DeleteByPosition(Position);
            CheckBugs();
#endif
        }

        public override (int Index, ValueType Value) BinaryDelete(ValueType Value)
        {
            int Pos;
            var Item = Find(Value, out _, out _, out Pos);
            if (Item == null)
                return (~Pos, default(ValueType));
            var Result = (Pos, Item.Value);
            Drop(Item);
            Length--;

            if (_cacheEnabled)
            {
                AdvanceCacheGeneration();
                CacheData.RemoveAt(this.Length);
                ShiftSecondaryCacheAfterDelete(Pos);
            }

#if DEBUG
            if (Pos < 0 || Pos >= ItemsForDebug.Length ||
                Comparer.Compare(ItemsForDebug[Pos], Value) != 0)
                throw new Exception("Binary delete result is wrong!");

            // Delete the same occurrence from the mirror. BinarySearch may
            // select a different equal item when duplicate keys are present.
            ItemsForDebug.DeleteByPosition(Pos);
            CheckBugs();
#endif
            return Result;
        }

        private void MoveToHolder(Node Node)
        {
            var Holder = Node.Holder;
            var Root = Holder.Holder;
            var HolderIsNext = Holder.IsNext;
            var NodeIsNext = Node.IsNext;
            if (Root != null)
            {
                if (HolderIsNext)
                {
                    Root.Next = Node;
                    Node.IsNext = true;
                }
                else
                {
                    Root.Before = Node;
                    Node.IsNext = false;
                }
            }
            else
                this.Root = Node;

            if (NodeIsNext)
            {
                Holder.NextLen = Node.BeforeLen;
                Node.BeforeLen = Holder.NextLen + Holder.BeforeLen + 1;
                var Before = Node.Before;
                Holder.Next = Before;
                if (Before != null)
                {
                    Before.Holder = Holder;
                    Before.IsNext = true;
                    Holder.NextDeep = Math.Max(Before.NextDeep, Before.BeforeDeep) + 1;
                }
                else
                    Holder.NextDeep = 0;
                Node.Before = Holder;
                Holder.IsNext = false;
                Node.BeforeDeep = Math.Max(Holder.NextDeep, Holder.BeforeDeep) + 1;
            }
            else
            {
                Holder.BeforeLen = Node.NextLen;
                Node.NextLen = Holder.NextLen + Holder.BeforeLen + 1;
                var Next = Node.Next;
                Holder.Before = Next;
                if (Next != null)
                {
                    Next.Holder = Holder;
                    Next.IsNext = false;
                    Holder.BeforeDeep = Math.Max(Next.NextDeep, Next.BeforeDeep) + 1;
                }
                else
                    Holder.BeforeDeep = 0;
                Node.Next = Holder;
                Holder.IsNext = true;
                Node.NextDeep = Math.Max(Holder.NextDeep, Holder.BeforeDeep) + 1;
            }

            Holder.Holder = Node;
            if (Root != null)
            {
                Node.Holder = Root;
                if (Node.IsNext)
                    Root.NextDeep = Math.Max(Node.NextDeep, Node.BeforeDeep) + 1;
                else
                    Root.BeforeDeep = Math.Max(Node.NextDeep, Node.BeforeDeep) + 1;
            }
            else
                Node.Holder = null;
        }

        private void Drop(Node Node)
        {
            var Root = Node.Holder;
            var BeforeLen = Node.BeforeLen;
            var NextLen = Node.NextLen;
            if (BeforeLen == 0 && NextLen == 0)
            {
                DropFromHolder(Node, null);
                FixWay(Root);
                return;
            }
            else if (BeforeLen == 0)
            {
                DropFromHolder(Node, Node.Next);
                FixWay(Root);
                return;
            }
            else if (NextLen == 0)
            {
                DropFromHolder(Node, Node.Before);
                FixWay(Root);
                return;
            }

            var Holder = Node;
            if (Node.BeforeLen > Node.NextLen)
            {
                Node = Node.Before;
                while (Node.NextLen > 0)
                {
                    Node.NextLen--;
                    Node = Node.Next;
                }
                var Replace = Node.Before;
                DropFromHolder(Node, Replace);
                Replace ??= Node;
                FixWay(Replace);
            }
            else
            {
                Node = Node.Next;
                while (Node.BeforeLen > 0)
                {
                    Node.BeforeLen--;
                    Node = Node.Before;
                }
                var Replace = Node.Next;
                DropFromHolder(Node, Replace);
                Replace ??= Node;
                FixWay(Replace);
            }
            var Before = Holder.Before;
            var Next = Holder.Next;
            Node.Before = Before;
            Node.Next = Next;
            if (Before != null)
            {
                Node.BeforeLen = Before.BeforeLen + Before.NextLen + 1;
                Node.BeforeDeep = Math.Max(Before.BeforeDeep, Before.NextDeep) + 1;
                Before.Holder = Node;
            }
            else
            {
                Node.BeforeLen = 0;
                Node.BeforeDeep = 0;
            }
            if (Next != null)
            {
                Node.NextLen = Next.BeforeLen + Next.NextLen + 1;
                Node.NextDeep = Math.Max(Next.BeforeDeep, Next.NextDeep) + 1;
                Next.Holder = Node;
            }
            else
            {
                Node.NextLen = 0;
                Node.NextDeep = 0;
            }
            DropFromHolder(Holder, Node);
            FixWay(Root);
        }

        private void DropFromHolder(Node Node, Node Replace)
        {
            var Holder = Node.Holder;
            if (Holder == null)
            {
                Root = Replace;
                if (Replace != null)
                    Replace.Holder = null;
            }
            else
            {
                var len = 0;
                if (Replace != null)
                    len = Replace.NextLen + Replace.BeforeLen + 1;

                if (Node.IsNext)
                {
                    Holder.Next = Replace;
                    if (Replace != null)
                    {
                        Replace.Holder = Holder;
                        Replace.IsNext = true;
                    }
                    Holder.NextLen = len;
                }
                else
                {
                    Holder.Before = Replace;
                    if (Replace != null)
                    {
                        Replace.Holder = Holder;
                        Replace.IsNext = false;
                    }
                    Holder.BeforeLen = len;
                }
            }
            return;
        }

        private void FixWay(Node Holder)
        {
            while (Holder != null)
            {
                var Next = Holder.Next;
                var Before = Holder.Before;
                if (Next != null)
                {
                    Holder.NextDeep = Math.Max(Next.NextDeep, Next.BeforeDeep) + 1;
                    Holder.NextLen = Next.NextLen + Next.BeforeLen + 1;
                }
                else
                {
                    Holder.NextDeep = 0;
                    Holder.NextLen = 0;
                }
                if (Before != null)
                {
                    Holder.BeforeDeep = Math.Max(Before.NextDeep, Before.BeforeDeep) + 1;
                    Holder.BeforeLen = Before.NextLen + Before.BeforeLen + 1;
                }
                else
                {
                    Holder.BeforeDeep = 0;
                    Holder.BeforeLen = 0;
                }

                if (Holder.Balance > 1)
                {
                    var node = Next;
                    if (node.Balance >= 0)
                    {
                        MoveToHolder(node);
                        Holder = node;
                    }
                    else
                    {
                        Before = node.Before;
                        MoveToHolder(Before);
                        MoveToHolder(Before);
                        Holder = Before;
                    }
                }
                else if (Holder.Balance < -1)
                {
                    var node = Before;
                    if (node.Balance <= 0)
                    {
                        MoveToHolder(node);
                        Holder = node;
                    }
                    else
                    {
                        Next = node.Next;
                        MoveToHolder(Next);
                        MoveToHolder(Next);
                        Holder = Next;
                    }
                }
                else
                    Holder = Holder.Holder;
            }
        }

        public Node Find(ValueType Value)
        {
            return Find(Value, out _, out _, out _);
        }

        public override object MyOptions { get => null; set { } }

        public Node Find(
         ValueType Value,
         out Node Before,
         out Node Next,
         out int Position)
        {
            var UseCache = this.CacheEnabled;
            List<Node> CacheData = null;
            UInt64 CacheUpdateCode = 0;
            if (UseCache)
            {
                CacheData = this.CacheData;
                CacheUpdateCode = this.CacheUpdateCode;
            }

            Before = default;
            Next = default;
            Position = 0;

            var Current = Root;

            while (Current != null)
            {
                var cmp = Comparer.Compare(Current.Value, Value);

                if (cmp == 0)
                {
                    Position += Current.BeforeLen;

                    if (UseCache)
                    {
                        StoreCachedNode(Position, Current, CacheData, CacheUpdateCode);
                    }

                    return Current;
                }
                else if (cmp < 0)
                {
                    Position += Current.BeforeLen + 1;

                    if (UseCache)
                    {
                        StoreCachedNode(Position - 1, Current, CacheData, CacheUpdateCode);
                    }

                    Before = Current;
                    Current = Current.Next;
                }
                else
                {
                    Next = Current;
                    Current = Current.Before;
                }
            }

            return null;
        }

        private void FixBalance(Node node)
        {
            while (node != null && node.Holder != null)
            {
                var Holder = node.Holder;
                var HolderDeep = Math.Max(node.NextDeep, node.BeforeDeep) + 1;
                var HolderLen = node.NextLen + node.BeforeLen + 1;
                if (node.IsNext == true)
                {
                    Holder.NextLen = HolderLen;
                    Holder.NextDeep = HolderDeep;
                }
                else
                {
                    Holder.BeforeLen = HolderLen;
                    Holder.BeforeDeep = HolderDeep;
                }

                var HolderBalance = Holder.Balance;
                if (HolderBalance > 1)
                {
                    if (node.Balance >= 0)
                        MoveToHolder(node);
                    else
                    {
                        var Before = node.Before;
                        MoveToHolder(Before);
                        MoveToHolder(Before);
                        node = Before;
                    }
                }
                else if (HolderBalance < -1)
                {
                    if (node.Balance <= 0)
                        MoveToHolder(node);
                    else
                    {
                        var Next = node.Next;
                        MoveToHolder(Next);
                        MoveToHolder(Next);
                        node = Next;
                    }
                }
                else
                    node = node.Holder;
            }
        }

        protected override Array<ValueType> MakeSameNew()
        {
            return new Array<ValueType>();
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public override IEnumerator<ValueType> GetEnumerator()
        {
            Node Node = GetItem(0, out _, out _);
            while (Node != null)
            {
                yield return Node.Value;
                Node = Node.FindNextSequnce();
            }
        }

#if DEBUG
        (Node Root, int Len, ArrayBased.DynamicSize.Array<ValueType> ItemsForDebug)
            ISerializable<(Node Root, int Len, ArrayBased.DynamicSize.Array<ValueType> ItemsForDebug)>.
            GetData()
        {
            return (Root, Length, ItemsForDebug);
        }

        void ISerializable<(Node Root, int Len, ArrayBased.DynamicSize.Array<ValueType> ItemsForDebug)>.
            SetData((Node Root, int Len, ArrayBased.DynamicSize.Array<ValueType> ItemsForDebug) Data)
        {
            Comparer = Comparer<ValueType>.Default;
            Root = Data.Root;
            Length = Data.Len;
            ItemsForDebug = Data.ItemsForDebug;
            ResetCache();
            return;
        }
#else
        (Node Root, int Len) ISerializable<(Node Root, int Len)>.GetData()
        {
            return (this.Root, Length);
        }

        void ISerializable<(Node Root, int Len)>.SetData((Node Root, int Len) Data)
        {
            Comparer = Comparer<ValueType>.Default;
            this.Root = Data.Root;
            this.Length = Data.Len;
            ResetCache();
        }
#endif

    }
}