using System;
using System.Runtime.CompilerServices;

namespace Monsajem_Incs.Collection.Array.ArrayBased.Hyper
{

    public class ArrayHuge<ArrayType> : Array<ArrayType>
    {
        public ArrayHuge() : base(50000, 100, 500) { }
    }
    public class Array<ArrayType> :
        Base.IArray<ArrayType, Array<ArrayType>>
    {

        public Func<Array.Base.IArray<ArrayType>> MakeInner;
        protected override Array<ArrayType> MakeSameNew()
        {
            return new Array<ArrayType>(MinCount, Sub, MinSub);
        }

        public class ArrayInstance :
            IComparable<ArrayInstance>
        {
            public int FromPos;
            public Array.Base.IArray<ArrayType> ar;
            public int CompareTo(ArrayInstance other)
            {
                return FromPos - other.FromPos;
            }
        }
        public DynamicSize.Array<ArrayInstance> ar;
        internal int MinCount;
        private int Sub;
        private int MinSub;
        private int MaxLen;
        private int MaxLen_Div2;

        public Array() : this(500, 0, 0) { }

        public Array(int MinCount, int Sub, int MinSub)
        {
            if (MinCount < 3)
                throw new ArgumentOutOfRangeException(nameof(MinCount), "MinCount must be at least 3 for segment splitting.");
            if (Sub < 0 || Sub == 1 || MinSub < 0)
                throw new ArgumentOutOfRangeException(nameof(Sub));
            if (Sub == 0)
                Sub = MinCount + 1;
            MyOptions = (MinCount, Sub, MinSub);
        }
        public Array(ArrayType[] ar, int MinCount = 500, int Sub = 0, int MinSub = 0) :
            this(MinCount, Sub, MinSub)
        {
            Insert(ar);
        }

        public override object MyOptions
        {
            get => (MinCount, Sub, MinSub);
            set
            {
                var Option = ((int MinCount, int Sub, int MinSub))value;
                Sub = Option.Sub;
                MinCount = Option.MinCount;
                MinSub = Option.MinSub;
                var SubMinCount = MinCount / Sub;
                if (MinSub > SubMinCount)
                    SubMinCount = 0;

                MakeInner = SubMinCount == 0 ? (() => new FixedSize.Array<ArrayType>(MinCount)) : (() => new Array<ArrayType>(SubMinCount, Sub, MinSub));
                MaxLen = MinCount - 1;
                MaxLen_Div2 = MaxLen / 2;

                if (ar == null)
                {
                    ar = new DynamicSize.Array<ArrayInstance>();
                    ar.Insert(new ArrayInstance()
                    {
                        ar = MakeInner(),
                        FromPos = 0
                    }, 0);
                }
            }
        }

        public override ArrayType this[int Pos]
        {
            [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
            get
            {
                if (Pos < 0 || Pos >= Length)
                    throw new ArgumentOutOfRangeException(nameof(Pos));
                ArrayInstance Myar;
                var arInfo = ar.BinarySearch(new ArrayInstance() { FromPos = Pos });
                var Index = arInfo.Index;
                if (Index < 0)
                {
                    Index = (Index * -1) - 2;
                    Myar = ar[Index];
                    return Myar.ar[Pos - Myar.FromPos];
                }

                Myar = arInfo.Value;
                return Myar.ar[Pos - Myar.FromPos];
            }
            [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
            set
            {
                if (Pos < 0 || Pos >= Length)
                    throw new ArgumentOutOfRangeException(nameof(Pos));
                ArrayInstance Myar;
                var arInfo = ar.BinarySearch(new ArrayInstance() { FromPos = Pos });
                var Index = arInfo.Index;
                if (Index < 0)
                {
                    Index = (Index * -1) - 2;
                    Myar = ar[Index];
                    Myar.ar[Pos - Myar.FromPos] = value;
                    return;
                }

                Myar = arInfo.Value;
                Myar.ar[Pos - Myar.FromPos] = value;
                return;
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        private void Optimization(DynamicSize.Array<ArrayInstance> ar)
        {
            for (int i = 0; i < ar.Length; i++)
            {
                i += Optimization(ar, i);
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        private int Optimization(DynamicSize.Array<ArrayInstance> ar, int Pos)
        {
            var OldAr = ar[Pos];

            Array.Base.IArray<ArrayType> MergeSegments(ArrayInstance First, ArrayInstance Second)
            {
                // A segment may be a FixedSize array created by an earlier split
                // and may not have spare capacity. Rebuild the merged segment
                // through MakeInner instead of growing either source in place.
                var Merged = MakeInner();
                Merged.Insert(First.ar.ToArray());
                Merged.Insert(Second.ar.ToArray());
                return Merged;
            }

            if (OldAr.ar.Length > MaxLen)
            {
                var SplitPosition = Math.Max(1, MaxLen_Div2);
                var NewAr = (Base.IArray<ArrayType>)OldAr.ar.PopFrom(SplitPosition);
                ar.Insert(new ArrayInstance()
                {
                    FromPos = OldAr.FromPos + OldAr.ar.Length,
                    ar = NewAr
                },
                Pos + 1);
                return 1;
            }
            else if (OldAr.ar.Length == 0)
            {
                if (ar.Length > 1)
                {
                    ar.DeleteByPosition(Pos);
                    return -1;
                }
            }
            else if (OldAr.ar.Length < MaxLen_Div2)
            {
                if (Pos == 0)
                {
                    if (ar.Length > 1)
                    {
                        var NextAr = ar[1];
                        if ((NextAr.ar.Length + OldAr.ar.Length) < MaxLen_Div2)
                        {
                            NextAr.ar = MergeSegments(OldAr, NextAr);
                            NextAr.FromPos = OldAr.FromPos;
                            ar.DeleteByPosition(Pos);
                            return -1;
                        }
                    }
                }
                else if (Pos == ar.Length - 1)
                {
                    var BeforeAr = ar[Pos - 1];
                    if ((BeforeAr.ar.Length + OldAr.ar.Length) < MaxLen_Div2)
                    {
                        BeforeAr.ar = MergeSegments(BeforeAr, OldAr);
                        ar.DeleteByPosition(Pos);
                        return -1;
                    }
                }
                else
                {
                    var NextAr = ar[Pos + 1];
                    if ((NextAr.ar.Length + OldAr.ar.Length) < MaxLen_Div2)
                    {
                        NextAr.ar = MergeSegments(OldAr, NextAr);
                        NextAr.FromPos = OldAr.FromPos;
                        ar.DeleteByPosition(Pos);
                        return -1;
                    }
                    else
                    {
                        var BeforeAr = ar[Pos - 1];
                        if ((BeforeAr.ar.Length + OldAr.ar.Length) < MaxLen_Div2)
                        {
                            BeforeAr.ar = MergeSegments(BeforeAr, OldAr);
                            ar.DeleteByPosition(Pos);
                            return -1;
                        }
                    }
                }
            }
            return 0;
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public override void Insert(ArrayType Value, int Position)
        {
            if (Position < 0 || Position > Length)
                throw new ArgumentOutOfRangeException(nameof(Position));

            var arInfo = ar.BinarySearch(new ArrayInstance() { FromPos = Position });
            var arPos = arInfo.Index;
            ArrayInstance MyAr;
            if (arPos < 0)
            {
                arPos = (arPos * -1) - 2;
                MyAr = ar[arPos];

                if (MyAr.ar.Length >= MinCount)
                {
                    Position -= MyAr.FromPos;
                    if (Position == MyAr.ar.Length)
                    {
                        var InnerAr = MakeInner();
                        InnerAr.Insert(Value);
                        var NewAr = new ArrayInstance()
                        {
                            FromPos = MyAr.FromPos + MyAr.ar.Length,
                            ar = InnerAr
                        };
                        arPos += 1;
                        ar.Insert(NewAr, arPos);
                    }
                    else
                    {
                        var InnerAr = MyAr.ar.PopFrom(Position);
                        MyAr.ar.Insert(Value);
                        var NewAr = new ArrayInstance()
                        {
                            FromPos = MyAr.FromPos + MyAr.ar.Length,
                            ar = (Base.IArray<ArrayType>)InnerAr
                        };
                        arPos += 1;
                        ar.Insert(NewAr, arPos);
                    }
                }
                else
                    MyAr.ar.Insert(Value, Position - MyAr.FromPos);
            }
            else
            {
                MyAr = arInfo.Value;
                if (MyAr.ar.Length >= MinCount)
                {
                    var InnerAr = MakeInner();
                    InnerAr.Insert(Value);
                    var NewAr = new ArrayInstance()
                    {
                        FromPos = MyAr.FromPos,
                        ar = InnerAr
                    };
                    ar.Insert(NewAr, arPos);
                }
                else
                    MyAr.ar.Insert(Value, 0);
            }
            for (int i = arPos + 1; i < ar.Length; i++)
                ar[i].FromPos += 1;
            Length++;
        }

        public override void DeleteByPosition(int Position)
        {
            if (Position < 0 || Position >= Length)
                throw new ArgumentOutOfRangeException(nameof(Position));

            var arPos = ar.BinarySearch(new ArrayInstance() { FromPos = Position }).Index;
            if (arPos < 0)
            {
                arPos = (arPos * -1) - 2;
            }
            var MyAr = ar[arPos];
            MyAr.ar.DeleteByPosition(Position - MyAr.FromPos);
            for (int i = arPos + 1; i < ar.Length; i++)
                ar[i].FromPos -= 1;
            _ = Optimization(ar, arPos);
            Length--;
        }

        internal override void AddLength(int Count)
        {
            if (Count < 0)
                throw new ArgumentOutOfRangeException(nameof(Count));
            if (Count == 0)
                return;

            // Reserve logical space by appending a default-valued segment.
            // The caller can then shift existing items and populate that space
            // using the normal indexer, just as the one-array implementations do.
            AddFromTo(Length, new ArrayType[Count], 0, Count);
        }

        public override void DeleteFrom(int from)
        {
            // Negative truncation positions clear the array; positions at
            // or beyond Length do not change it.
            if (from < 0)
                from = 0;
            if (from >= Length)
                return;

            if (from == 0)
            {
                // Keep one empty segment so later insertions still have a
                // valid segment at logical position zero.
                ar = new DynamicSize.Array<ArrayInstance>();
                ar.Insert(new ArrayInstance()
                {
                    ar = MakeInner(),
                    FromPos = 0
                }, 0);
                Length = 0;
                return;
            }

            var arPos = ar.BinarySearch(new ArrayInstance() { FromPos = from }).Index;
            if (arPos < 0)
            {
                arPos = (arPos * -1) - 2;
                var MyAr = ar[arPos];
                MyAr.ar.DeleteFrom(from - MyAr.FromPos);
                // The logical suffix may span multiple segments. Remove all
                // segments after the one that contains the truncation point.
                ar.DeleteFrom(arPos + 1);
            }
            else
            {
                // The truncation starts exactly at a segment boundary.
                ar.DeleteFrom(arPos);
            }

            Length = from;
        }

        internal override void AddFromTo(int From, System.Array Ar, int Ar_From, int Ar_Len)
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

            var arPos = ar.BinarySearch(new ArrayInstance() { FromPos = From }).Index;
            if (arPos < 0)
            {
                arPos = (arPos * -1) - 2;
                var FromAr = ar[arPos];
                FromAr = new ArrayInstance()
                {
                    ar = (Base.IArray<ArrayType>)FromAr.ar.PopFrom(From - FromAr.FromPos)
                };
                arPos += 1;
                ar.Insert(new ArrayInstance()
                {
                    FromPos = From,
                    ar = FromAr.ar
                }, arPos);
            }

            // A segment needs capacity to grow up to its configured split
            // threshold. Larger incoming ranges are stored as-is and split by
            // Optimization immediately afterwards.
            var SegmentCapacity = Math.Max(MinCount, Ar_Len);
            var Values = new ArrayType[SegmentCapacity];
            System.Array.Copy(Ar, Ar_From, Values, 0, Ar_Len);
            var Instance = new ArrayInstance()
            {
                ar = new FixedSize.Array<ArrayType>(Values, Ar_Len),
                FromPos = From
            };

            var Opt = new DynamicSize.Array<ArrayInstance>(10);
            Opt.Insert(Instance);
            Optimization(Opt);
            ar.Insert(arPos, Opt.ToArray());
            for (int i = arPos + Opt.Length; i < ar.Length; i++)
            {
                ar[i].FromPos += Ar_Len;
            }
            var Pos = Optimization(ar, arPos);
            Pos = arPos + Opt.Length + Pos;
            _ = Optimization(ar, Pos);
            Length += Ar_Len;
        }

        internal override System.Array GetArrayFrom(int From, out int Ar_From, out int Ar_Len)
        {
            var arPos = ar.BinarySearch(new ArrayInstance() { FromPos = From }).Index;
            if (arPos < 0)
            {
                arPos = (arPos * -1) - 2;
            }
            if (ar.Length > 0)
                From = ar[0].FromPos - From;
            throw new NotSupportedException();
            //return ar[arPos].ar.GetArrayFrom(From, out Ar_From, out Ar_Len);
        }

        internal override System.Array GetArrayPos(int Ar_Pos, out int Ar_From, out int Ar_Len)
        {

            throw new NotSupportedException();
            //return ar[Ar_Pos].ar.GetArrayFrom(0, out Ar_From, out Ar_Len);
        }
    }
}