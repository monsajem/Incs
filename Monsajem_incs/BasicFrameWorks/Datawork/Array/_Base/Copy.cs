using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Monsajem_Incs.Collection.Array.Base
{
    public abstract partial class IArray<ArrayType> :
        IArray, IEnumerable<ArrayType>
    {

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        protected static void Copy(
            IArray<ArrayType> sourceArray,
            int sourceIndex,
            IArray<ArrayType> destinationArray,
            int destinationIndex,
            int length)
        {
            sourceArray.CopyTo(sourceIndex, destinationArray, destinationIndex, length);
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        protected static void Copy(
            IArray<ArrayType> sourceArray,
            int sourceIndex,
            ArrayType[] destinationArray,
            int destinationIndex,
            int length)
        {
            sourceArray.CopyTo(sourceIndex, destinationArray, destinationIndex, length);
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        protected static void Copy(
            ArrayType[] sourceArray,
            int sourceIndex,
            IArray<ArrayType> destinationArray,
            int destinationIndex,
            int length)
        {
            destinationArray.CopyFrom(sourceIndex, sourceArray, destinationIndex, length);
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public virtual void CopyTo(int sourceIndex, ArrayType[] destination, int destinationIndex, int Length)
        {
            if (destination == null)
                throw new System.ArgumentNullException(nameof(destination));
            if (Length == 0)
                return;
            if (Length < 0 || sourceIndex < 0 || destinationIndex < 0 ||
                sourceIndex > this.Length || Length > this.Length - sourceIndex ||
                destinationIndex > destination.Length || Length > destination.Length - destinationIndex)
                throw new System.ArgumentOutOfRangeException(nameof(Length));
            for (int i = 0; i < Length; i++)
                destination[i + destinationIndex] = this[i + sourceIndex];
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public virtual void CopyTo(int sourceIndex, IArray<ArrayType> destination, int destinationIndex, int Length)
        {
            if (destination == null)
                throw new System.ArgumentNullException(nameof(destination));
            if (Length == 0)
                return;
            if (Length < 0 || sourceIndex < 0 || destinationIndex < 0 ||
                sourceIndex > this.Length || Length > this.Length - sourceIndex ||
                destinationIndex > destination.Length || Length > destination.Length - destinationIndex)
                throw new System.ArgumentOutOfRangeException(nameof(Length));
            var Ar = new ArrayType[Length];
            CopyTo(sourceIndex, Ar, 0, Length);
            destination.CopyFrom(0, Ar, destinationIndex, Length);
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public virtual void CopyFrom(int sourceIndex, ArrayType[] sourceArray, int destinationIndex, int Length)
        {
            if (sourceArray == null)
                throw new System.ArgumentNullException(nameof(sourceArray));
            if (Length == 0)
                return;
            if (Length < 0 || sourceIndex < 0 || destinationIndex < 0 ||
                sourceIndex > sourceArray.Length || Length > sourceArray.Length - sourceIndex ||
                destinationIndex > this.Length || Length > this.Length - destinationIndex)
                throw new System.ArgumentOutOfRangeException(nameof(Length));
            for (int i = 0; i < Length; i++)
                this[i + destinationIndex] = sourceArray[i + sourceIndex];
        }
    }
}