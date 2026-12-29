using System;
using System.Runtime.CompilerServices;

namespace Monsajem_Incs.Collection.Array.ArrayBased.OneArrayBase
{
    public abstract class Array<ArrayType, OwnerType> :
        Base.IArray<ArrayType, OwnerType>
        where OwnerType : Array<ArrayType, OwnerType>
    {
        public ArrayType[] ar;

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public Array()
        {
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public Array(ArrayType[] ar)
        {
            this.ar = ar;
        }

        public override ArrayType this[int Pos]
        {
            [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
            get
            {
                if (Pos < 0 || Pos >= Length)
                    throw new ArgumentOutOfRangeException(nameof(Pos));
                return ar[Pos];
            }
            [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
            set
            {
                if (Pos < 0 || Pos >= Length)
                    throw new ArgumentOutOfRangeException(nameof(Pos));
                ar[Pos] = value;
            }
        }

        public override void Clear()
        {
            if (ar != null)
                System.Array.Clear(ar, 0, ar.Length);
            if (Length > 0)
                DeleteFrom(0);
        }

        internal override System.Array GetArrayFrom(int From, out int Ar_From, out int Ar_Len)
        {
            if (From < 0 || From > Length)
                throw new ArgumentOutOfRangeException(nameof(From));
            Ar_From = From;
            Ar_Len = Length - From;
            return ar;
        }

        internal override System.Array GetArrayPos(int Ar_Pos, out int Ar_From, out int Ar_Len)
        {
            if (Ar_Pos > 0)
                throw new IndexOutOfRangeException("Position of array is wrong!");
            Ar_From = 0;
            Ar_Len = Length;
            return ar;
        }

        internal override void SetFromTo(int From, System.Array Ar, int Ar_From, int Ar_Len)
        {
            if (Ar == null)
                throw new ArgumentNullException(nameof(Ar));
            if (From < 0 || Ar_From < 0 || Ar_Len < 0 ||
                From > Length || Ar_From > Ar.Length ||
                Ar_Len > Length - From || Ar_Len > Ar.Length - Ar_From)
                throw new ArgumentOutOfRangeException(nameof(Ar_Len));
            System.Array.Copy(Ar, Ar_From, ar, From, Ar_Len);
        }

        public override void CopyFrom(int sourceIndex, ArrayType[] sourceArray, int destinationIndex, int Length)
        {
            if (sourceArray == null)
                throw new ArgumentNullException(nameof(sourceArray));
            if (Length == 0)
                return;
            if (sourceIndex < 0 || destinationIndex < 0 || Length < 0 ||
                sourceIndex > sourceArray.Length || Length > sourceArray.Length - sourceIndex ||
                destinationIndex > this.Length || Length > this.Length - destinationIndex)
                throw new ArgumentOutOfRangeException(nameof(Length));

            System.Array.Copy(sourceArray, sourceIndex, ar, destinationIndex, Length);
        }
    }
}