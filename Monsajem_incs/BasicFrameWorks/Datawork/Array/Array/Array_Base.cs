using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace Monsajem_Incs.Collection.Array.ArrayBased.Base
{
    public abstract partial class IArray<ArrayType> :
        Array.Base.IArray<ArrayType>
    {
        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        internal abstract void AddLength(int Count);


        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public override void DeleteByPosition(int Position)
        {
            if (Position < 0 || Position >= Length)
                throw new ArgumentOutOfRangeException(nameof(Position));
            if (Position == Length - 1)
            {
                DeleteFrom(Position);
                return;
            }
            //System.Array.Copy(ar, 0, ar, 0, Position);
            CopyTo(Position + 1, this, Position, Length - Position - 1);
            DeleteFrom(Length - 1);
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public static void Copy(
            IArray<ArrayType> sourceArray,
            int sourceIndex,
            IArray<ArrayType> destinationArray,
            int destinationIndex,
            int length)
        {
            try
            {
                int Source_From; int Source_Len;
                var Source_Ar = sourceArray.GetArrayFrom(sourceIndex, out Source_From, out Source_Len);
                if (Source_Len >= length)
                {
                    destinationArray.SetFromTo(destinationIndex, Source_Ar, Source_From, length);
                    return;
                }
                else
                    destinationArray.SetFromTo(destinationIndex, Source_Ar, Source_From, Source_Len);
                var Ar_Pos = 1;
                while (true)
                {
                    length -= Source_Len;
                    destinationIndex += Source_Len;
                    Source_Ar = sourceArray.GetArrayPos(Ar_Pos++, out Source_From, out Source_Len);
                    if (Source_Len >= length)
                    {
                        destinationArray.SetFromTo(destinationIndex, Source_Ar, Source_From, length);
                        return;
                    }
                    destinationArray.SetFromTo(destinationIndex, Source_Ar, Source_From, Source_Len);
                }
            }
            catch (NotSupportedException)
            {
                // Some layouts (for example segmented arrays) do not expose
                // contiguous backing-array segments through GetArrayFrom.
                // Keep Copy correct for those layouts through indexed access.
                // Buffer first so overlapping copies within the same array work.
                var Values = new ArrayType[length];
                for (int i = 0; i < length; i++)
                    Values[i] = sourceArray[sourceIndex + i];
                for (int i = 0; i < length; i++)
                    destinationArray[destinationIndex + i] = Values[i];
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public static void Copy(
            IArray<ArrayType> sourceArray,
            int sourceIndex,
            ArrayType[] destinationArray,
            int destinationIndex,
            int length)
        {
            try
            {
                int Source_From; int Source_Len;
                var Source_Ar = sourceArray.GetArrayFrom(sourceIndex, out Source_From, out Source_Len);
                if (Source_Len >= length)
                {
                    System.Array.Copy(Source_Ar, Source_From, destinationArray, destinationIndex, length);
                    return;
                }
                else
                    System.Array.Copy(Source_Ar, Source_From, destinationArray, destinationIndex, Source_Len);
                var Ar_Pos = 1;
                while (true)
                {
                    length -= Source_Len;
                    destinationIndex += Source_Len;
                    Source_Ar = sourceArray.GetArrayPos(Ar_Pos++, out Source_From, out Source_Len);
                    if (Source_Len >= length)
                    {
                        System.Array.Copy(Source_Ar, Source_From, destinationArray, destinationIndex, length);
                        return;
                    }
                    System.Array.Copy(Source_Ar, Source_From, destinationArray, destinationIndex, Source_Len);
                }
            }
            catch (NotSupportedException)
            {
                var Values = new ArrayType[length];
                for (int i = 0; i < length; i++)
                    Values[i] = sourceArray[sourceIndex + i];
                System.Array.Copy(Values, 0, destinationArray, destinationIndex, length);
            }
        }


        public void CopyTo(int sourceIndex, IArray<ArrayType> destination, int destinationIndex, int Length)
        {
            if (destination == null)
                throw new ArgumentNullException(nameof(destination));
            if (Length == 0)
                return;
            ValidateCopyTo(sourceIndex, destination.Length, destinationIndex, Length);
            Copy(this, sourceIndex, destination, destinationIndex, Length);
        }

        public override void CopyTo(int sourceIndex, Array.Base.IArray<ArrayType> destination, int destinationIndex, int Length)
        {
            if (destination == null)
                throw new ArgumentNullException(nameof(destination));
            if (Length == 0)
                return;
            ValidateCopyTo(sourceIndex, destination.Length, destinationIndex, Length);
            if (destination.GetType().IsAssignableTo(typeof(IArray<ArrayType>)))
                CopyTo(sourceIndex, (IArray<ArrayType>)destination, destinationIndex, Length);
            else
                base.CopyTo(sourceIndex, destination, destinationIndex, Length);
        }

        public override void CopyTo(int sourceIndex, ArrayType[] destination, int destinationIndex, int Length)
        {
            if (destination == null)
                throw new ArgumentNullException(nameof(destination));
            if (Length == 0)
                return;
            ValidateCopyTo(sourceIndex, destination.Length, destinationIndex, Length);
            Copy(this, sourceIndex, destination, destinationIndex, Length);
        }

        protected void ValidateCopyTo(int sourceIndex, int destinationLength, int destinationIndex, int Count)
        {
            if (Count < 0 || sourceIndex < 0 || destinationIndex < 0 ||
                sourceIndex > Length || Count > Length - sourceIndex ||
                destinationIndex > destinationLength || Count > destinationLength - destinationIndex)
                throw new ArgumentOutOfRangeException(nameof(Count));
        }

        protected virtual IEnumerator<ArrayType> _GetEnumerator()
        {
            return new MyEnum() { ar = GetAllArrays().Ar };
        }

        public override IEnumerator<ArrayType> GetEnumerator() => _GetEnumerator();

        private class MyEnum : IEnumerator<ArrayType>
        {
            private (int From, int To, System.Array Ar)[] _ar;
            public (int From, int To, System.Array Ar)[] ar
            {
                set
                {
                    _ar = value;
                    var AR = _ar[0];
                    CurrnetAr = (ArrayType[])AR.Ar;
                    CurrnetLen = AR.To;
                    CurrentPos = AR.From - 1;
                    ArLastPos = _ar.Length - 1;
                }
            }
            private ArrayType[] CurrnetAr;
            private int CurrentPos;
            private int CurrnetLen;
            private int ArPos;
            private int ArLastPos;
            public ArrayType Current => CurrnetAr[CurrentPos];

            object IEnumerator.Current => CurrnetAr[CurrentPos];

            public void Dispose()
            {
                System.GC.SuppressFinalize(this);
            }

            public bool MoveNext()
            {
                while (true)
                {
                    CurrentPos++;
                    if (CurrentPos < CurrnetLen)
                        return true;

                    ArPos++;
                    if (ArPos > ArLastPos)
                        return false;

                    var AR = _ar[ArPos];
                    CurrnetAr = (ArrayType[])AR.Ar;
                    CurrnetLen = AR.To;
                    CurrentPos = AR.From - 1;
                }
            }

            public void Reset()
            {
                ArPos = 0;
                var First = _ar[0];
                CurrnetAr = (ArrayType[])First.Ar;
                CurrnetLen = First.To;
                CurrentPos = First.From - 1;
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        internal virtual ((int From, int Len, System.Array Ar)[] Ar, int MaxLen)
            GetAllArrays()
        {
            return (new (int From, int Len, System.Array Ar)[] { (0, Length, ToArray()) }, Length);
        }

        internal virtual void SetAllArrays
            (((int From, int Len, System.Array Ar)[] Ar, int MaxLen) Ar)
        {
            Clear();
            var From = 0;
            for (int i = 0; i < Ar.Ar.Length; i++)
            {
                var CurrentAr = Ar.Ar[i];
                AddFromTo(From, CurrentAr.Ar, CurrentAr.From, CurrentAr.Len);
                From += CurrentAr.Len;
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public override void Insert(int From, Array.Base.IArray<ArrayType> sourceArray, int sourceIndex, int length)
        {
            if (sourceArray == null)
                throw new ArgumentNullException(nameof(sourceArray));
            if (length < 0)
                throw new ArgumentOutOfRangeException(nameof(length));
            if (length == 0)
                return;
            if (From < 0 || From > Length)
                throw new ArgumentOutOfRangeException(nameof(From));
            if (sourceIndex < 0 ||
                sourceIndex > sourceArray.Length || length > sourceArray.Length - sourceIndex)
                throw new ArgumentOutOfRangeException(nameof(sourceIndex));

            if (sourceArray is IArray<ArrayType> ArraySource)
                Insert(From, ArraySource, sourceIndex, length);
            else
                base.Insert(From, sourceArray, sourceIndex, length);
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public void Insert(int From, IArray<ArrayType> sourceArray, int sourceIndex, int length)
        {
            if (sourceArray == null)
                throw new ArgumentNullException(nameof(sourceArray));
            if (length < 0)
                throw new ArgumentOutOfRangeException(nameof(length));
            if (length == 0)
                return;
            if (From < 0 || From > Length)
                throw new ArgumentOutOfRangeException(nameof(From));
            if (sourceIndex < 0 ||
                sourceIndex > sourceArray.Length || length > sourceArray.Length - sourceIndex)
                throw new ArgumentOutOfRangeException(nameof(sourceIndex));

            if (ReferenceEquals(sourceArray, this))
            {
                var Snapshot = new ArrayType[length];
                for (int i = 0; i < length; i++)
                    Snapshot[i] = sourceArray[sourceIndex + i];
                AddFromTo(From, Snapshot, 0, length);
                return;
            }

            try
            {
                int Source_From; int Source_Len;
                var Source_Ar = sourceArray.GetArrayFrom(sourceIndex, out Source_From, out Source_Len);
                if (Source_Len >= length)
                {
                    AddFromTo(From, Source_Ar, Source_From, length);
                    return;
                }
                else
                    AddFromTo(From, Source_Ar, Source_From, Source_Len);
                var Ar_Pos = 1;
                while (true)
                {
                    length -= Source_Len;
                    From += Source_Len;
                    Source_Ar = sourceArray.GetArrayPos(Ar_Pos++, out Source_From, out Source_Len);
                    if (Source_Len >= length)
                    {
                        AddFromTo(From, Source_Ar, Source_From, length);
                        return;
                    }
                    AddFromTo(From, Source_Ar, Source_From, Source_Len);
                }
            }
            catch (NotSupportedException)
            {
                // Non-contiguous arrays may intentionally hide their storage
                // segments. Materialize the requested range before modifying
                // the destination so self-insertion and overlap remain safe.
                var Values = new ArrayType[length];
                for (int i = 0; i < length; i++)
                    Values[i] = sourceArray[sourceIndex + i];
                AddFromTo(From, Values, 0, length);
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public override void Insert(int From, ArrayType[] Values, int Values_From, int ValuesLen)
        {
            if (Values == null)
                throw new ArgumentNullException(nameof(Values));
            if (ValuesLen < 0)
                throw new ArgumentOutOfRangeException(nameof(ValuesLen));
            if (ValuesLen == 0)
                return;
            if (From < 0 || From > Length)
                throw new ArgumentOutOfRangeException(nameof(From));
            if (Values_From < 0 ||
                Values_From > Values.Length || ValuesLen > Values.Length - Values_From)
                throw new ArgumentOutOfRangeException(nameof(Values_From));
            AddFromTo(From, Values, Values_From, ValuesLen);
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public override void Insert(int From, IEnumerable<ArrayType> Values)
        {
            if (Values == null)
                throw new ArgumentNullException(nameof(Values));
            var Snapshot = Values.ToArray();
            if (Snapshot.Length == 0)
                return;
            Insert(From, Snapshot, 0, Snapshot.Length);
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public override void Insert(ArrayType Value, int Position)
        {
            if (Position < 0 || Position > Length)
                throw new ArgumentOutOfRangeException(nameof(Position));

            AddLength(1);
            if (Position == Length)
                this[Position] = Value;
            else
            {
                shiftEnd(Position, Length - 1, 1);
                this[Position] = Value;
            }
        }

        internal virtual System.Array GetArrayFrom(int From, out int Ar_From, out int Ar_Len)
        {
            var Result = new ArrayType[Length - From];
            Ar_From = 0;
            Ar_Len = Result.Length;
            for (int i = 0; i < Ar_Len; i++)
                Result[i] = this[i + From];
            return Result;
        }
        internal virtual System.Array GetArrayPos(int Ar_Pos, out int Ar_From, out int Ar_Len)
        {
            if (Ar_Pos > 0)
                throw new IndexOutOfRangeException("Position of array is wrong!");
            var Result = new ArrayType[Length];
            Ar_Len = Result.Length;
            for (int i = 0; i < Ar_Len; i++)
                Result[i] = this[i];
            Ar_From = 0;
            return Result;
        }
        internal virtual void SetFromTo(int From, System.Array Ar, int Ar_From, int Ar_Len)
        {
            var _Ar = (ArrayType[])Ar;
            var I_To = Ar_From + Ar_Len;
            for (int i = Ar_From; i < I_To; i++)
                this[From++] = _Ar[i];
        }
        internal virtual void AddFromTo(int From, System.Array Ar, int Ar_From, int Ar_Len)
        {
            if (From < 0 || From > Length)
                throw new ArgumentOutOfRangeException(nameof(From));
            if (Ar == null)
                throw new ArgumentNullException(nameof(Ar));
            if (Ar_From < 0 || Ar_Len < 0 ||
                Ar_From > Ar.Length || Ar_Len > Ar.Length - Ar_From)
                throw new ArgumentOutOfRangeException(nameof(Ar_From));
            if (Ar_Len == 0)
                return;
            _ = Length;
            AddLength(Ar_Len);
            shiftEndFrom(From, Ar_Len);
            SetFromTo(From, Ar, Ar_From, Ar_Len);
        }
    }

    public abstract class IArray<ArrayType, OwnerType> :
    IArray<ArrayType>
    where OwnerType : IArray<ArrayType, OwnerType>
    {
        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        protected abstract new OwnerType MakeSameNew();

        protected override IArray<ArrayType> _MakeSameNew()
        {
            var NewAr = MakeSameNew();
            NewAr.Comparer = Comparer;
            return NewAr;
        }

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