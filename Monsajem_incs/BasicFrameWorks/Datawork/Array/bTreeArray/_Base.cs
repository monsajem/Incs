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
            public readonly List<ValueType> Items = new List<ValueType>();
            public Leaf Previous;
            public Leaf Next;

            public override void Recalculate()
            {
                SubtreeCount = Items.Count;
                HasValue = Items.Count > 0;
                LastValue = HasValue ? Items[Items.Count - 1] : default;
            }
        }

        private sealed class Branch : Node
        {
            public readonly List<Node> Children = new List<Node>();

            public override void Recalculate()
            {
                SubtreeCount = 0;
                HasValue = false;
                LastValue = default;

                for (int i = 0; i < Children.Count; i++)
                    SubtreeCount += Children[i].SubtreeCount;

                if (Children.Count > 0)
                {
                    var LastChild = Children[Children.Count - 1];
                    HasValue = LastChild.HasValue;
                    if (HasValue)
                        LastValue = LastChild.LastValue;
                }
            }
        }

        private Node _Root;
        private Leaf _FirstLeaf;
        private Leaf _LastLeaf;
        private int _MinimumOccupancy;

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

            Insert(Values);
        }

        private void InitializeStorage(int NodeCapacity)
        {
            if (NodeCapacity < 4)
                throw new ArgumentOutOfRangeException(
                    nameof(NodeCapacity),
                    "B+ tree node capacity must be at least 4.");

            this.NodeCapacity = NodeCapacity;
            _MinimumOccupancy = (NodeCapacity + 1) / 2;

            var EmptyRoot = new Leaf();
            _Root = EmptyRoot;
            _FirstLeaf = EmptyRoot;
            _LastLeaf = EmptyRoot;
            Length = 0;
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
                RefreshUpwards(Leaf);
            }
        }

        public override void Insert(ValueType Value, int Position)
        {
            if (Position < 0 || Position > Length)
                throw new ArgumentOutOfRangeException(nameof(Position));

            var (Leaf, LocalPosition) = FindLeaf(Position);
            Leaf.Items.Insert(LocalPosition, Value);
            Length++;

            Leaf.Recalculate();
            if (Leaf.Items.Count > NodeCapacity)
                SplitLeaf(Leaf);
            else
                RefreshUpwards(Leaf.Parent);
        }

        public override void DeleteByPosition(int Position)
        {
            if (Position < 0 || Position >= Length)
                throw new ArgumentOutOfRangeException(nameof(Position));

            var (Leaf, LocalPosition) = FindLeaf(Position);
            Leaf.Items.RemoveAt(LocalPosition);
            Length--;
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
                Node Selected = null;

                for (int i = 0; i < Branch.Children.Count; i++)
                {
                    var Child = Branch.Children[i];
                    if (Child.HasValue &&
                        ValueComparer.Compare(Child.LastValue, Key) >= 0)
                    {
                        Selected = Child;
                        break;
                    }

                    Offset += Child.SubtreeCount;
                }

                if (Selected == null)
                    return (~Length, default);

                Current = Selected;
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
            var Current = _Root;
            while (Current is Branch Branch)
            {
                var SelectedIndex = Branch.Children.Count - 1;

                for (int i = 0; i < Branch.Children.Count; i++)
                {
                    var Child = Branch.Children[i];
                    if (Position < Child.SubtreeCount || i == Branch.Children.Count - 1)
                    {
                        SelectedIndex = i;
                        break;
                    }

                    Position -= Child.SubtreeCount;
                }

                Current = Branch.Children[SelectedIndex];
            }

            return ((Leaf)Current, Position);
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
            var Right = new Leaf();

            Right.Items.AddRange(
                Leaf.Items.GetRange(
                    SplitPosition,
                    Leaf.Items.Count - SplitPosition));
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
                var NewRoot = new Branch();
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
            var Right = new Branch();

            Right.Children.AddRange(
                Branch.Children.GetRange(
                    SplitPosition,
                    Branch.Children.Count - SplitPosition));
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
                var NewRoot = new Branch();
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
            var EmptyRoot = new Leaf();
            _Root = EmptyRoot;
            _FirstLeaf = EmptyRoot;
            _LastLeaf = EmptyRoot;
            Length = 0;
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
                Insert(Data.Values);
        }
    }
}
