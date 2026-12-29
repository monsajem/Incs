using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace Monsajem_Incs.Collection.Array.Base
{
    public static class IPointerArrayExtentions
    {
        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public static IPointerArray<ArrayType> ToPointer<ArrayType>(this ArrayType[] ar) => (IPointerArray <ArrayType>)ar;
    }
    public class IPointerArray<ArrayType> :
        IEnumerable<ArrayType>
    {
        internal Func<int, ArrayType> GetValue;
        internal int GetLength;

        public int Length
        {
            [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
            get => GetLength;
        }


        public ArrayType this[int Pos]
        {
            [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
            get
            {
                if (Pos < 0 || Pos >= GetLength)
                    throw new ArgumentOutOfRangeException(nameof(Pos));
                return GetValue(Pos);
            }
        }

        public virtual IEnumerator<ArrayType> GetEnumerator()
        {
            for (int i = 0; i < Length; i++)
                yield return this[i];
        }
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public static implicit operator ArrayType[](IPointerArray<ArrayType> ar)
        {
            return ar.ToArray();
        }
        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public static implicit operator IPointerArray<ArrayType>(IArray<ArrayType> ar)
        {
            return new IPointerArray<ArrayType>()
            {
                GetValue = (pos) => ar[pos],
                GetLength = ar.Length,
                Comparer = ar.Comparer
            };
        }
        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public static implicit operator IPointerArray<ArrayType>(ArrayType[] ar)
        {
            return new IPointerArray<ArrayType>()
            {
                GetValue = (pos) => ar[pos],
                GetLength = ar.Length
            };
        }
        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public static implicit operator IPointerArray<ArrayType>(ArrayType ar)
        {
            return new IPointerArray<ArrayType>()
            {
                GetValue = (pos) => ar,
                GetLength = 1
            };
        }
        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public static IPointerArray<ArrayType> operator +(IPointerArray<ArrayType> ar1, IPointerArray<ArrayType> ar2)
        {
            if (ar1.Length <= 0) return ar2;
            if(ar2.Length <= 0) return ar1;
            var NewLength = checked(ar1.Length + ar2.Length);
            return new IPointerArray<ArrayType>()
            {
                GetValue = (Pos) =>
                {
                    if (Pos < 0 || Pos >= NewLength)
                        throw new ArgumentOutOfRangeException(nameof(Pos));

                    if (Pos < ar1.GetLength)
                        return ar1[Pos];
                    else
                        return ar2[Pos - ar1.GetLength];
                },
                GetLength = NewLength,
                Comparer = ar1.Comparer
            };
        }
        
        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public IPointerArray<ArrayType> Reverse()
        {
            var LastPos = GetLength - 1;
            return new IPointerArray<ArrayType>
            {
                GetValue = (Pos) => this[LastPos - Pos],
                GetLength = GetLength,
                Comparer = System.Collections.Generic.Comparer<ArrayType>.Create(
                    (x, y) => Comparer.Compare(y, x))
            };
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public IPointerArray<ArrayType> SkipPosition(int Position)
        {
            if (Position < 0 || Position >= Length)
                throw new ArgumentOutOfRangeException(nameof(Position));
            return new IPointerArray<ArrayType>
            {
                GetValue = (Pos) =>
                {
                    if (Pos >= Position)
                        Pos += 1;
                    return this[Pos];
                },
                GetLength = GetLength - 1,
                Comparer = Comparer
            };
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public IPointerArray<ArrayType> SkipFrom(int Position)
        {
            if (Position <= 0)
            {
                return new IPointerArray<ArrayType>
                {
                    GetValue = (Pos) =>
                    {
                        throw new ArgumentOutOfRangeException(nameof(Pos));
                    },
                    GetLength = 0,
                    Comparer = Comparer
                };
            }

            if (Position >= Length)
                return this;

            return new IPointerArray<ArrayType>
            {
                GetValue = (Pos) =>
                {
                    return this[Pos];
                },
                GetLength = Position,
                Comparer = Comparer
            };
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public IPointerArray<ArrayType> SkipTo(int Position)
        {
            if(Position<0)
                return this;
            if (Position >= Length - 1)
                return new IPointerArray<ArrayType>
                {
                    GetValue = (Pos) =>
                    {
                        throw new ArgumentOutOfRangeException("Index is out of range");
                    },
                    GetLength = 0,
                    Comparer = Comparer
                };
            var NewLength = (GetLength - Position)-1;
            var StartFrom = GetLength - NewLength;
            return new IPointerArray<ArrayType>
            {
                GetValue = (Pos) =>
                {
                    return this[Pos+StartFrom];
                },
                GetLength = NewLength,
                Comparer = Comparer
            };
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public IPointerArray<ArrayType> SkipFromTo(int fromPosition, int ToPosition)
        {
            if (ToPosition < fromPosition)
                return this;

            return SkipFrom(fromPosition) + SkipTo(ToPosition);
        }
        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public IPointerArray<ArrayType> SkipFirst(int Length)
        {
            if (Length <= 0)
                return this;

            if (Length >= this.Length)
                return SkipFrom(0);

            return SkipTo(Length - 1);
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public IPointerArray<ArrayType> SkipFirstWhile(Func<ArrayType, bool> Condition)
        {
            return SkipFirst(CountFirstWhile(Condition));
        }
        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public int CountFirstWhile(Func<ArrayType, bool> Condition)
        {
            var Count = 0;
            for (int i = 0; i < Length; i++)
            {
                if (Condition(this[i]))
                    Count++;
                else
                    break;
            }
            return Count;
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public IPointerArray<ArrayType> SkipLastWhile(Func<ArrayType,bool> Condition)
        {
            return SkipLast(CountLastWhile(Condition));
        }
        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public int CountLastWhile(Func<ArrayType,bool> Condition)
        {
            var Count = 0;
            for(int i =Length-1;i>-1;i--)
            {
                if (Condition(this[i]))
                    Count++;
                else
                    break;
            }
            return Count;
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public IPointerArray<ArrayType> SkipLast(int Length)
        {
            if (Length <= 0)
                return this;

            if (Length >= this.Length)
                return SkipFrom(0);

            return TakeFirst(this.Length - Length);
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public (ArrayType Poped,IPointerArray<ArrayType> ArrayResult) Pop()
        {
            var Item = this[Length - 1];
            return (Item, DeleteFrom(Length - 1));
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public (IPointerArray<ArrayType> Poped, IPointerArray<ArrayType> ArrayResult) PopFrom(int From)
        {
            if (From < 0 || From > Length)
                throw new ArgumentOutOfRangeException(nameof(From));

            return (this.From(From), DeleteFrom(From));
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public (IPointerArray<ArrayType> Poped, IPointerArray<ArrayType> ArrayResult) PopTo(int To)
        {
            if (To < -1 || To >= Length)
                throw new ArgumentOutOfRangeException(nameof(To));

            return (this.To(To), DeleteTo(To));
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public (IPointerArray<ArrayType> Poped, IPointerArray<ArrayType> ArrayResult) PopFromTo(int From, int To)
        {
            if (From < 0 || From > Length)
                throw new ArgumentOutOfRangeException(nameof(From));
            if (To < From - 1 || To >= Length)
                throw new ArgumentOutOfRangeException(nameof(To));

            return (this.FromTo(From, To), DeleteFromTo(From, To));
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public (ArrayType Poped, IPointerArray<ArrayType> ArrayResult) Pop(int Position)
        {
            if (Position == Length - 1)
                return Pop();
            var Item = this[Position];
            return (Item, SkipPosition(Position));
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public (ArrayType Poped,IPointerArray<ArrayType> ArrayResult) BinaryPop(ArrayType Key)
        {
            var Result = BinarySearch(Key);
            if (Result.Index < 0)
                throw new KeyNotFoundException($"The value '{Key}' was not found.");
            return (Result.Value, SkipPosition(Result.Index));
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public IPointerArray<ArrayType> Insert(IPointerArray<ArrayType> Value)
        {
            return Insert(Length, Value);
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public IPointerArray<ArrayType> Insert(int From, IPointerArray<ArrayType> sourceArray)
        {
            if (sourceArray == null)
                throw new ArgumentNullException(nameof(sourceArray));
            if (From < 0 || From > Length)
                throw new ArgumentOutOfRangeException(nameof(From));
            if (sourceArray.Length == 0)
                return this;

            IPointerArray<ArrayType> Result;
            if (From == 0)
                Result = sourceArray + this;
            else if (From < Length)
                Result = this.SkipFrom(From) + sourceArray + this.SkipTo(From - 1);
            else
                Result = this + sourceArray;

            // The resulting sequence remains governed by the source Pointer's comparer,
            // regardless of the comparer carried by the inserted segment.
            Result.Comparer = Comparer;
            return Result;
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public IPointerArray<ArrayType> Insert(ArrayType Value)
        {
            return Insert(Length, (IPointerArray<ArrayType>)Value);
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public IPointerArray<ArrayType> Insert(ArrayType Value, int Position)
        {
            return Insert(Position, (IPointerArray<ArrayType>)Value);
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public IPointerArray<ArrayType> Insert(int From, IPointerArray<ArrayType> sourceArray,
            int sourceIndex, int length)
        {
            if (sourceArray == null)
                throw new ArgumentNullException(nameof(sourceArray));
            if (From < 0 || From > Length)
                throw new ArgumentOutOfRangeException(nameof(From));
            if (sourceIndex < 0 || length < 0 ||
                sourceIndex > sourceArray.Length || length > sourceArray.Length - sourceIndex)
                throw new ArgumentOutOfRangeException(nameof(sourceIndex));
            if (length == 0)
                return this;

            return Insert(From, sourceArray.From(sourceIndex).TakeFirst(length));
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public IPointerArray<ArrayType> Insert(IEnumerable<ArrayType> Values)
        {
            return Insert(Length, Values);
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public IPointerArray<ArrayType> Insert(int From, IEnumerable<ArrayType> Values)
        {
            if (Values == null)
                throw new ArgumentNullException(nameof(Values));

            // Enumerables are snapshotted once: their source may be stateful or one-shot.
            var Snapshot = Values.ToArray();
            return Insert(From, Snapshot.ToPointer());
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public IPointerArray<ArrayType> Insert(int From, IEnumerable<ArrayType> Values,
            int sourceIndex, int length)
        {
            if (Values == null)
                throw new ArgumentNullException(nameof(Values));

            var Snapshot = Values.ToArray();
            if (sourceIndex < 0 || length < 0 ||
                sourceIndex > Snapshot.Length || length > Snapshot.Length - sourceIndex)
                throw new ArgumentOutOfRangeException(nameof(sourceIndex));
            if (length == 0)
            {
                if (From < 0 || From > Length)
                    throw new ArgumentOutOfRangeException(nameof(From));
                return this;
            }

            var Segment = new ArrayType[length];
            System.Array.Copy(Snapshot, sourceIndex, Segment, 0, length);
            return Insert(From, Segment.ToPointer());
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public IPointerArray<ArrayType> Insert(params ArrayType[] Values)
        {
            if (Values == null)
                throw new ArgumentNullException(nameof(Values));
            return Insert(Length, Values.ToPointer());
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public IPointerArray<ArrayType> Insert(int From, ArrayType[] Values)
        {
            if (Values == null)
                throw new ArgumentNullException(nameof(Values));
            return Insert(From, Values.ToPointer());
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public IPointerArray<ArrayType> Insert(int From, ArrayType[] Values,
            int Values_From, int ValuesLen)
        {
            if (Values == null)
                throw new ArgumentNullException(nameof(Values));
            if (Values_From < 0 || ValuesLen < 0 ||
                Values_From > Values.Length || ValuesLen > Values.Length - Values_From)
                throw new ArgumentOutOfRangeException(nameof(Values_From));
            if (ValuesLen == 0)
            {
                if (From < 0 || From > Length)
                    throw new ArgumentOutOfRangeException(nameof(From));
                return this;
            }

            var Segment = new ArrayType[ValuesLen];
            System.Array.Copy(Values, Values_From, Segment, 0, ValuesLen);
            return Insert(From, Segment.ToPointer());
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public IPointerArray<ArrayType> DeleteByPosition(int Position)
        {
            return SkipPosition(Position);
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public IPointerArray<ArrayType> DeleteFrom(int From)
        {
            if (From < 0 || From > Length)
                throw new ArgumentOutOfRangeException(nameof(From));
            return SkipFrom(From);
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public IPointerArray<ArrayType> DeleteTo(int To)
        {
            if (To < -1 || To >= Length)
                throw new ArgumentOutOfRangeException(nameof(To));
            return To < 0 ? this : SkipTo(To);
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public IPointerArray<ArrayType> DeleteFromTo(int From, int To)
        {
            if (From < 0 || From > Length)
                throw new ArgumentOutOfRangeException(nameof(From));
            if (To < From - 1 || To >= Length)
                throw new ArgumentOutOfRangeException(nameof(To));
            if (To == From - 1)
                return this;

            return SkipFrom(From) + SkipTo(To);
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public IPointerArray<ArrayType> DropFromInsertTo(int From, int To, ArrayType Value)
        {
            if (From < 0 || From >= Length)
                throw new ArgumentOutOfRangeException(nameof(From));
            if (To < 0 || To >= Length)
                throw new ArgumentOutOfRangeException(nameof(To));

            return new IPointerArray<ArrayType>
            {
                GetValue = (Position) =>
                {
                    if (From < To)
                    {
                        if (Position < From)
                            return this[Position];
                        if (Position < To)
                            return this[Position + 1];
                        if (Position == To)
                            return Value;
                        return this[Position];
                    }

                    if (From > To)
                    {
                        if (Position < To)
                            return this[Position];
                        if (Position == To)
                            return Value;
                        if (Position <= From)
                            return this[Position - 1];
                        return this[Position];
                    }

                    return Position == To ? Value : this[Position];
                },
                GetLength = Length,
                Comparer = Comparer
            };
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public IPointerArray<ArrayType> DropFromInsertTo(int From, int To)
        {
            if (From < 0 || From >= Length)
                throw new ArgumentOutOfRangeException(nameof(From));
            return DropFromInsertTo(From, To, this[From]);
        }


        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public IPointerArray<t> Browse<t>(Func<ArrayType, t> Selector)
        {
            return new IPointerArray<t>()
            {
                GetValue = (c) => Selector(this[c]),
                GetLength = Length
            };
        }

        //[MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        //public IPointerArray<ArrayType> Browse(Func<ArrayType, bool> Condition)
        //{
        //    IPointerArray<ArrayType> Result=TakeFirstWhile(Condition);
        //    var Count = Result.Length;
        //    while(Count<Length)
        //    {
        //        Count+=this.From(Count).Count((c)=>!Condition()
        //    }
        //    for (int i = 0; i < Length; i++)
        //    {
        //        if (Condition(this[i]))
        //        {
        //            if (LastState == null)
        //                Result[Count] = Value;
        //            Count++;
        //        }
        //    }
        //    System.Array.Resize(ref Result, Count);
        //    return Result;
        //}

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
        public (int Index, ArrayType Value,IPointerArray<ArrayType> ArrayResult) BinaryDelete(ArrayType Value)
        {
            var Place = BinarySearch(Value, 0, Length);
            var Index = Place.Index;
            if (Index >= 0)
            {
               return(Place.Index,Place.Value, SkipPosition(Index));
            }
            return (Place.Index, Place.Value, this);
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public IPointerArray<ArrayType> BinaryDelete(IEnumerable<ArrayType> Values)
        {
            if (Values == null)
                throw new ArgumentNullException(nameof(Values));

            var Result = this;
            foreach (var Value in Values)
                Result = Result.BinaryDelete(Value).ArrayResult;
            return Result;
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public (int Index, IPointerArray<ArrayType> ArrayResult) BinaryInsert(ArrayType Value)
        {
            var Place = BinarySearch(Value).Index;
            var Index = Place < 0 ? ~Place : Place;
            return (Index, Insert(Value, Index));
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public (int Index, IPointerArray<ArrayType> ArrayResult) BinaryInsert(ref ArrayType Value)
        {
            var Place = BinarySearch(Value);
            if (Place.Index < 0)
                return (Place.Index, Insert(Value, ~Place.Index));

            Value = Place.Value;
            return (Place.Index, this);
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public IPointerArray<ArrayType> BinaryInsert(params ArrayType[] Values)
        {
            if (Values == null)
                throw new ArgumentNullException(nameof(Values));
            return BinaryInsert((IEnumerable<ArrayType>)Values);
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public IPointerArray<ArrayType> BinaryInsert(IEnumerable<ArrayType> Values)
        {
            if (Values == null)
                throw new ArgumentNullException(nameof(Values));

            var Result = this;
            foreach (var Value in Values)
                Result = Result.BinaryInsert(Value).ArrayResult;
            return Result;
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public (int OldIndex, int NewIndex, IPointerArray<ArrayType> ArrayResult) BinaryUpdate(
            ArrayType OldValue, ArrayType NewValue)
        {
            var OldIndex = BinarySearch(OldValue).Index;
            if (OldIndex < 0)
                throw new KeyNotFoundException($"The value '{OldValue}' was not found.");

            var WithoutOldValue = DeleteByPosition(OldIndex);
            var Inserted = WithoutOldValue.BinaryInsert(NewValue);
            return (OldIndex, Inserted.Index, Inserted.ArrayResult);
        }

        //[MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        //public virtual int BinaryInsert(ArrayType Value)
        //{
        //    var Place = BinarySearch(Value, 0, Length).Index;
        //    if (Place < 0)
        //        Place = ~Place;
        //    Insert(Value, Place);
        //    return Place;
        //}

        //[MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        //public int BinaryInsert(ref ArrayType Value)
        //{
        //    var Place = BinarySearch(Value, 0, Length);
        //    var Index = Place.Index;
        //    if (Index < 0)
        //    {
        //        Insert(Value, ~Index);
        //        return Index;
        //    }
        //    Value = Place.Value;
        //    return Index;
        //}

        //[MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        //public void BinaryInsert(params ArrayType[] Values)
        //{
        //    for (int i = 0; i < Values.Length; i++)
        //    {
        //        _ = BinaryInsert(Values[i]);
        //    }
        //}

        //[MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        //public void BinaryInsert(IEnumerable<ArrayType> Values)
        //{
        //    foreach (var Value in Values)
        //    {
        //        _ = BinaryInsert(Value);
        //    }
        //}

        //[MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        //public virtual (int OldIndex, int NewIndex) BinaryUpdate(ArrayType OldValue, ArrayType NewValue)
        //{
        //    var OldIndex = BinaryDelete(OldValue).Index;
        //    var NewIndex = BinaryInsert(NewValue);
        //    return (OldIndex, NewIndex);
        //}

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public (int Index, ArrayType Value) BinarySearch(ArrayType key)
        {
            return BinarySearch(key, 0, Length);
        }

        public IComparer<ArrayType> Comparer = Comparer<ArrayType>.Default;


        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public virtual (int Index, ArrayType Value) BinarySearch(ArrayType key, int minNum, int maxNum)
        {
            if (minNum < 0 || maxNum < 0 ||
                minNum > Length || maxNum > Length - minNum)
                throw new ArgumentOutOfRangeException(nameof(minNum));

            var Comparer = this.Comparer;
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

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public IPointerArray<ArrayType> From(int from)
        {
            if(from<=0)
                return this;
            return SkipTo(from-1);
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public IPointerArray<ArrayType> To(int to)
        {
            if (to < 0)
                return SkipFrom(0);

            if (to >= Length - 1)
                return this;

            return SkipFrom(to + 1);
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public IPointerArray<ArrayType> FromTo(int from, int to)
        {
            if (from < 0)
                from = 0;

            if (to < from || to < 0 || from >= Length)
                return SkipFrom(0);

            return From(from).To(to - from);
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public ArrayType FirstItem(int Index=0) => this[Index];
        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public ArrayType LastItem(int Index=0)=> this[this.Length-(1+Index)];

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public IPointerArray<ArrayType> TakeFirst(int Length)
        {
            if (Length <= 0)
                return SkipFrom(0);

            if (Length >= this.Length)
                return this;

            return FromTo(0, Length - 1);
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public IPointerArray<ArrayType> First(int Length) => TakeFirst(Length);
        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public IPointerArray<ArrayType> TakeLast(int Length)
        {
            if (Length <= 0)
                return SkipFrom(0);

            if (this.Length <= Length)
                return this;

            return this.FromTo(this.Length - Length, this.Length - 1);
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public IPointerArray<ArrayType> Last(int Length) => TakeLast(Length);

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public IPointerArray<ArrayType> TakeFirstWhile(Func<ArrayType,bool> Condition)
        {
            var Count = 0;
            for (int i = 0; i < Length; i++)
            {
                if (Condition(this[i]))
                    Count++;
                else
                    break;
            }
            return TakeFirst(Count);
        }
        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public IPointerArray<ArrayType> TakeLastWhile(Func<ArrayType, bool> Condition)
        {
            var Count = 0;
            for (int i = Length-1; i >-1; i--)
            {
                if (Condition(this[i]))
                    Count++;
                else
                    break;
            }
            return TakeLast(Count);
        }
    }
}