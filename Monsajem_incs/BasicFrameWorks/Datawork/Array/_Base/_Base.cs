using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace Monsajem_Incs.Collection.Array.Base
{
    internal interface IArray
    {
        System.Array ToArray();
        object MyOptions { get; set; }
        Type ElementType { get; }
        void Insert(System.Array Array);
        object Comparer { get; set; }
    }

    public abstract partial class IArray<ArrayType> :
        IArray, IEnumerable<ArrayType>
    {

        public virtual int Length
        {
            [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
            get;
            [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
            protected set;
        }

        public abstract object MyOptions { get; set; }

        public Type ElementType => typeof(ArrayType);

        object IArray.MyOptions { get => MyOptions; set => MyOptions = value; }

        Type IArray.ElementType => typeof(ArrayType);


        public abstract ArrayType this[int Pos]
        {
            [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
            get;
            [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
            set;
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public virtual void Clear()
        {
            if (Length > 0)
                DeleteFrom(0);
        }

        public IPointerArray<ArrayType> ToPointer() => new IPointerArray<ArrayType>()
        {
            GetValue = (pos) => this[pos],
            GetLength = Length,
            Comparer = Comparer
        };

        public virtual IEnumerator<ArrayType> GetEnumerator()
        {
            for (int i = 0; i < Length; i++)
                yield return this[i];
        }
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();


        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public ArrayType[] ToArray()
        {
            var NewAr = new ArrayType[Length];
            CopyTo(0, NewAr, 0, Length);
            return NewAr;
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public static implicit operator ArrayType[](IArray<ArrayType> ar)
        {
            return ar.ToArray();
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public abstract void DeleteByPosition(int Position);

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public virtual void DeleteFrom(int from)
        {
            if (from < 0 || from > Length)
                throw new ArgumentOutOfRangeException(nameof(from));

            while (Length > from)
                DeleteByPosition(Length - 1);
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public void DeleteFromTo(int from, int To)
        {
            if (from < 0 || from > Length)
                throw new ArgumentOutOfRangeException(nameof(from));
            if (To < from - 1 || To >= Length)
                throw new ArgumentOutOfRangeException(nameof(To));
            if (To == from - 1)
                return;

            var Count = To - from + 1;
            CopyTo(To + 1, this, from, Length - To - 1);
            DeleteFrom(Length - Count);
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public void DeleteTo(int To)
        {
            if (To < -1 || To >= Length)
                throw new ArgumentOutOfRangeException(nameof(To));
            if (To == -1)
                return;

            CopyTo(To + 1, this, 0, Length - To - 1);
            DeleteFrom(Length - To - 1);
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public ArrayType Pop()
        {
            if (Length == 0)
                throw new InvalidOperationException("Cannot pop from an empty array.");

            var Item = this[Length - 1];
            DeleteFrom(Length - 1);
            return Item;
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public ArrayType Pop(int Position)
        {
            if (Position < 0 || Position >= Length)
                throw new ArgumentOutOfRangeException(nameof(Position));
            if (Position == Length - 1)
                return Pop();

            var Item = this[Position];
            DeleteByPosition(Position);
            return Item;
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public ArrayType BinaryPop(ArrayType Key)
        {
            var Result = BinarySearch(Key);
            if (Result.Index < 0)
                throw new KeyNotFoundException($"The value '{Key}' was not found.");

            DeleteByPosition(Result.Index);
            return Result.Value;
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public virtual void Insert(ArrayType Value)
        {
            Insert(Value, Length);
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public virtual void Insert(int From, IArray<ArrayType> sourceArray, int sourceIndex, int length)
        {
            if (sourceArray == null)
                throw new ArgumentNullException(nameof(sourceArray));
            if (From < 0 || From > Length)
                throw new ArgumentOutOfRangeException(nameof(From));
            if (sourceIndex < 0 || length < 0 ||
                sourceIndex > sourceArray.Length || length > sourceArray.Length - sourceIndex)
                throw new ArgumentOutOfRangeException(nameof(sourceIndex));

            if (length == 0)
                return;

            // Snapshot before inserting so self-insertion cannot read values
            // that have already shifted as earlier elements are inserted.
            var Values = new ArrayType[length];
            for (int i = 0; i < length; i++)
                Values[i] = sourceArray[sourceIndex + i];

            for (int i = 0; i < length; i++)
                Insert(Values[i], From + i);
        }


        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public void Insert(int From, IEnumerable<ArrayType> Values, int sourceIndex, int length)
        {
            if (Values == null)
                throw new ArgumentNullException(nameof(Values));

            if (From < 0 || From > Length)
                throw new ArgumentOutOfRangeException(nameof(From));

            var Snapshot = Values.ToArray();
            if (sourceIndex < 0 || length < 0 ||
                sourceIndex > Snapshot.Length || length > Snapshot.Length - sourceIndex)
                throw new ArgumentOutOfRangeException(nameof(sourceIndex));

            // Call the positional primitive directly. Routing back through the
            // array-range overload would recurse in implementations that inherit
            // the default ArrayType[] overload.
            for (int i = 0; i < length; i++)
                Insert(Snapshot[sourceIndex + i], From + i);
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public void Insert(IEnumerable<ArrayType> Values) => Insert(Length, Values);

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public virtual void Insert(int From, IEnumerable<ArrayType> Values)
        {
            if (Values == null)
                throw new ArgumentNullException(nameof(Values));
            if (From < 0 || From > Length)
                throw new ArgumentOutOfRangeException(nameof(From));

            var Snapshot = Values.ToArray();
            for (int i = 0; i < Snapshot.Length; i++)
                Insert(Snapshot[i], From + i);
        }


        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public void Insert(params ArrayType[] Values) =>
            Insert(Length, Values, 0, Values.Length);

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public virtual void Insert(int From, ArrayType[] Values, int Values_From, int ValuesLen) =>
            Insert(From, (IEnumerable<ArrayType>)Values, Values_From, ValuesLen);

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public virtual void Insert(int From, ArrayType[] Values) =>
            Insert(From, (IEnumerable<ArrayType>)Values, 0, Values.Length);

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public abstract void Insert(ArrayType Value, int Position);

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public void DropFromInsertTo(int From, int To, ArrayType Value)
        {
            if (From < To)
            {
                CopyTo(From + 1, this, From, To - From);
            }
            else if (From > To)
            {
                CopyTo(To, this, To + 1, From - To);
            }
            this[To] = Value;
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public void DropFromInsertTo(int From, int To)
        {
            var Value = this[From];
            if (From < To)
            {
                CopyTo(From + 1, this, From, To - From);
            }
            else if (From > To)
            {
                CopyTo(To, this, To + 1, From - To);
            }
            this[To] = Value;
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        System.Array IArray.ToArray()
        {
            return ToArray();
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        void IArray.Insert(System.Array Array)
        {
            Insert((ArrayType[])Array);
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public t[] Browse<t>(Func<ArrayType, t> Selector)
        {
            var Result = new t[Length];
            for (int i = 0; i < Length; i++)
                Result[i] = Selector(this[i]);
            return Result;
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public ArrayType[] Browse(Func<ArrayType, bool> Selector)
        {
            var Result = new ArrayType[Length];
            var Count = 0;
            foreach (var Value in this)
            {
                if (Selector(Value))
                {
                    Result[Count] = Value;
                    Count++;
                }
            }
            System.Array.Resize(ref Result, Count);
            return Result;
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public void Browse(Action<ArrayType> Visitor)
        {
            foreach (var Value in this)
                Visitor(Value);
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public int Count(Func<ArrayType, bool> Selector)
        {
            var Count = 0;
            foreach (var Value in this)
                if (Selector(Value))
                    Count++;
            return Count;
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public virtual (int Index, ArrayType Value) BinaryDelete(ArrayType Value)
        {
            var Place = BinarySearch(Value, 0, Length);
            var Index = Place.Index;
            if (Index >= 0)
            {
                DeleteByPosition(Index);
            }
            return Place;
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public void BinaryDelete(IEnumerable<ArrayType> Values)
        {
            foreach (var Value in Values)
                _ = BinaryDelete(Value);
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public virtual int BinaryInsert(ArrayType Value)
        {
            var Place = BinarySearch(Value, 0, Length).Index;
            if (Place < 0)
                Place = ~Place;
            Insert(Value, Place);
            return Place;
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public int BinaryInsert(ref ArrayType Value)
        {
            var Place = BinarySearch(Value, 0, Length);
            var Index = Place.Index;
            if (Index < 0)
            {
                Insert(Value, ~Index);
                return Index;
            }
            Value = Place.Value;
            return Index;
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public void BinaryInsert(params ArrayType[] Values)
        {
            for (int i = 0; i < Values.Length; i++)
            {
                _ = BinaryInsert(Values[i]);
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public void BinaryInsert(IEnumerable<ArrayType> Values)
        {
            foreach (var Value in Values)
            {
                _ = BinaryInsert(Value);
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public virtual (int OldIndex, int NewIndex) BinaryUpdate(ArrayType OldValue, ArrayType NewValue)
        {
            var OldIndex = BinaryDelete(OldValue).Index;
            if (OldIndex < 0)
                throw new KeyNotFoundException($"The value '{OldValue}' was not found.");

            var NewIndex = BinaryInsert(NewValue);
            return (OldIndex, NewIndex);
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public (int Index, ArrayType Value) BinarySearch(ArrayType key)
        {
            return BinarySearch(key, 0, Length);
        }

        public IComparer<ArrayType> Comparer = Comparer<ArrayType>.Default;

        object IArray.Comparer { get => Comparer; set => Comparer = (IComparer<ArrayType>)value; }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public virtual (int Index, ArrayType Value) BinarySearch(ArrayType key, int minNum, int maxNum)
        {
            if (minNum < 0 || maxNum < 0 ||
                minNum > Length || maxNum > Length - minNum)
                throw new ArgumentOutOfRangeException(nameof(minNum));

            var Comparer = this.Comparer;
            var Start = minNum;
            var End = minNum + maxNum;

            // Lower-bound search gives a stable insertion position and honours
            // the requested [minNum, minNum + maxNum) sub-range.
            while (Start < End)
            {
                var Mid = Start + ((End - Start) / 2);
                var Value = this[Mid];
                if (Comparer.Compare(Value, key) < 0)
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

        public Func<IArray<ArrayType>> MakeSameNew = () =>
            throw new NotImplementedException($"MakeSameNew in array of {typeof(ArrayType)} not implementd!");

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        protected virtual IArray<ArrayType> _MakeSameNew() => MakeSameNew();

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public IArray<ArrayType> Copy()
        {
            var NewAr = _MakeSameNew();
            NewAr.Insert(this);
            return NewAr;
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public IArray<ArrayType> From(int from)
        {
            if (from < 0 || from > Length)
                throw new ArgumentOutOfRangeException(nameof(from));

            var Result = _MakeSameNew();
            Result.Insert(0, this, from, Length - from);
            return Result;
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public IArray<ArrayType> To(int to)
        {
            if (to < -1 || to >= Length)
                throw new ArgumentOutOfRangeException(nameof(to));

            var Result = _MakeSameNew();
            if (to >= 0)
                Result.Insert(0, this, 0, to + 1);
            return Result;
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public IArray<ArrayType> FromTo(int from, int to)
        {
            if (from < 0 || from > Length)
                throw new ArgumentOutOfRangeException(nameof(from));
            if (to < from - 1 || to >= Length)
                throw new ArgumentOutOfRangeException(nameof(to));

            var Result = _MakeSameNew();
            var Count = to - from + 1;
            if (Count > 0)
                Result.Insert(0, this, from, Count);
            return Result;
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public IArray<ArrayType> First(int Length)
        {
            if (Length < 0 || Length > this.Length)
                throw new ArgumentOutOfRangeException(nameof(Length));
            return FromTo(0, Length - 1);
        }
        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public IArray<ArrayType> Last(int Length)
        {
            if (Length < 0 || Length > this.Length)
                throw new ArgumentOutOfRangeException(nameof(Length));
            return this.FromTo(this.Length - Length, this.Length - 1);
        }


        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public IArray<ArrayType> PopFrom(int From)
        {
            if (From < 0 || From > Length)
                throw new ArgumentOutOfRangeException(nameof(From));

            var Result = this.From(From);
            DeleteFrom(From);
            return Result;
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public IArray<ArrayType> PopTo(int to)
        {
            if (to < -1 || to >= Length)
                throw new ArgumentOutOfRangeException(nameof(to));

            var Result = To(to);
            if (to >= 0)
                DeleteTo(to);
            return Result;
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public IArray<ArrayType> PopFromTo(int From, int To)
        {
            if (From < 0 || From > Length)
                throw new ArgumentOutOfRangeException(nameof(From));
            if (To < From - 1 || To >= Length)
                throw new ArgumentOutOfRangeException(nameof(To));

            var Result = this.From(From).To(To - From);
            if (To >= From)
                DeleteFromTo(From, To);
            return Result;
        }
    }

    public abstract class IArray<ArrayType, OwnerType> :
        IArray<ArrayType>
        where OwnerType : IArray<ArrayType, OwnerType>
    {
        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        protected abstract new OwnerType MakeSameNew();

        protected override IArray<ArrayType> _MakeSameNew() => MakeSameNew();

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public new OwnerType Copy() => (OwnerType)base.Copy();

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public new OwnerType From(int from) => (OwnerType)base.From(from);

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public new OwnerType To(int to) => (OwnerType)base.To(to);

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public new OwnerType FromTo(int from, int to) => (OwnerType)base.FromTo(from, to);

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public new OwnerType PopFrom(int From) => (OwnerType)base.PopFrom(From);

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public new OwnerType PopTo(int to) => (OwnerType)base.PopTo(to);

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public new OwnerType PopFromTo(int From, int To) => (OwnerType)base.PopFromTo(From, To);
    }
}