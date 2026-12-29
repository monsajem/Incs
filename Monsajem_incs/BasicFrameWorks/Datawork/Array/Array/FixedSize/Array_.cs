using System;

namespace Monsajem_Incs.Collection.Array.ArrayBased.FixedSize
{
    public class Array<ArrayType> :
        OneArrayBase.Array<ArrayType, Array<ArrayType>>
    {
        private int MaxLen;
        public Array(int Count) : base(new ArrayType[Count])
        {
            MaxLen = Count;
        }

        public Array(ArrayType[] Ar) : base(Ar)
        {
            Length = ar.Length;
            MaxLen = ar.Length;
        }

        public Array(ArrayType[] Ar, int Length) : base(Ar)
        {
            if (Ar == null)
                throw new ArgumentNullException(nameof(Ar));
            if (Length < 0 || Length > Ar.Length)
                throw new ArgumentOutOfRangeException(nameof(Length));
            this.Length = Length;
            MaxLen = Ar.Length;
        }

        public override object MyOptions
        {
            get => null;
            set { }
        }

        public override void DeleteFrom(int from)
        {
            if (from <= 0)
                from = 0;
            else if (from >= Length)
                return;
            System.Array.Clear(ar, from, Length - from);
            Length = from;
        }
        internal override void AddLength(int Count)
        {
            if (Count < 0)
                throw new ArgumentOutOfRangeException(nameof(Count));
            if (Count > MaxLen - Length)
                throw new OverflowException($"Max size is {MaxLen}!");
            Length += Count;
        }

        public bool IsFull { get => Length == MaxLen; }

        protected override Array<ArrayType> MakeSameNew()
        {
            return new Array<ArrayType>(ar.Length);
        }
    }
}