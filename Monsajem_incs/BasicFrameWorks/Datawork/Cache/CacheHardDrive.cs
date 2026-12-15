
using Monsajem_Incs.Collection.Array;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;

namespace Monsajem_Incs.Collection.Cache
{
    public class Cache<TInput, TOutput, TKey>
    {
        public readonly Monsajem_Incs.Collection.Dictionary<TKey, TOutput> _cache;

        private readonly Func<TInput, TOutput> _converter;
        private readonly Func<TInput, TKey> _getKeyInput;
        private readonly IComparer<TKey> _keyComparer;

        private readonly object _sync = new object();

        public Cache(
            Func<TInput, TOutput> converter,
            Func<TInput, TKey> getKeyInput,
            IComparer<TKey> keyComparer = null)
        {
            _converter = converter ??
                throw new ArgumentNullException(nameof(converter));

            _getKeyInput = getKeyInput ??
                throw new ArgumentNullException(nameof(getKeyInput));

            _keyComparer = keyComparer ??
                Comparer<TKey>.Default;

            _cache =
                new Monsajem_Incs.Collection.Dictionary<TKey, TOutput>(
                    new Monsajem_Incs.Collection.Array.TreeBased.Array<TKey>(),
                    new Monsajem_Incs.Collection.Array.TreeBased.Array<TOutput>());
        }


        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        private TOutput GetLocked(TInput input, TKey key)
        {
            if (!Cache.CanCacheInAll)
                return _converter(input);

            if (_cache.TryGetValue(key, out var cached))
                return cached;

            cached = _converter(input);

            _cache.Add(key, cached);

            return cached;
        }

        /// <summary>
        /// دریافت یک ورودی
        /// </summary>
        /// 
        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public TOutput Get(TKey Key,Func<TOutput> CreateOutput)
        {

            if (!Cache.CanCacheInAll)
                return CreateOutput();

            lock (_sync)
            {
                if (_cache.TryGetValue(Key, out var cached))
                    return cached;
            }
            var Result = CreateOutput();
            lock (_sync)
            {
                _cache.Add(Key, Result);
                return Result;
            }
        }

        /// <summary>
        /// دریافت یک ورودی
        /// </summary>
        /// 
        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public TOutput Get(TInput input)
        {
            if (!Cache.CanCacheInAll)
                return _converter(input);

            lock (_sync)
            {
                var key = _getKeyInput(input);

                return GetLocked(input, key);
            }
        }

        /// <summary>
        /// دریافت گروهی ورودی‌ها با پیمایش مستقیم کش
        /// </summary>
        /// 
        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public TOutput[] Get(TInput[] inputs)
        {
            if (!Cache.CanCacheInAll)
                return inputs.Select((c) => _converter(c)).ToArray();

            if (inputs == null)
                throw new ArgumentNullException(nameof(inputs));

            int length = inputs.Length;

            if (length == 0)
                return System.Array.Empty<TOutput>();

            lock (_sync)
            {
                // آماده‌سازی ورودی‌ها
                var ordered = new Monsajem_Incs.Collection.Array.TreeBased.Array<(TKey Key,TInput Value)>();
                ordered.Comparer = Comparer<(TKey Key, TInput Value)>.Create((c1, c2) => _keyComparer.Compare(c1.Key, c2.Key));

                for (int i = 0; i < length; i++)
                {
                    var Value = inputs[i];
                    var Key = _getKeyInput(Value);
                    ordered.BinaryInsert((Key,Value));
                }

                var outputs = new TOutput[length];

                int cacheCount = _cache.Count;

                if (cacheCount > 0)
                {
                    // پیدا کردن محدوده کلیدها با BinarySearch اختصاصی
                    var PositionFirst = _cache.Keys.BinarySearch(ordered[0].Key);
                    var PositionLast = _cache.Keys.BinarySearch(ordered[length - 1].Key);

                    if (PositionFirst.Index < 0)
                        PositionFirst.Index = (-PositionFirst.Index) - 2;

                    if (PositionLast.Index < 0)
                        PositionLast.Index = (-PositionLast.Index) - 2;

                    // محدود کردن محدوده به اندیس‌های معتبر
                    int Start = Math.Max(0, PositionFirst.Index);
                    int End = Math.Min(cacheCount - 1, PositionLast.Index);

                    // دسترسی مستقیم به کلیدها و مقادیر
                    var CachedKeys = _cache.Keys.ToPointer().To(End).From(Start);
                    var CachedValues = _cache.Values.ToPointer().To(End).From(Start);
                    var CachedPosition = 0;
                    var MissingIndexes = new List<int>();
                    for(int i=0;i< ordered.Length;i++)
                    {
                        if(CachedPosition<CachedKeys.Length)
                        {
                            var CurrentInput = ordered[i];
                            var CurrentCacheKey = CachedKeys[CachedPosition];
                            if (_keyComparer.Compare(ordered[i].Key, CurrentCacheKey) == 0)
                            {
                                outputs[i] = CachedValues[CachedPosition];
                                CachedPosition++;
                            }
                            else
                                MissingIndexes.Add(i);
                        }
                        else
                            MissingIndexes.Add(i);
                    }

                    foreach(var MissingIndex in MissingIndexes)
                        outputs[MissingIndex]=Get(ordered[MissingIndex].Value);
                }
                else
                {
                    for (int i = 0; i < ordered.Length; i++)
                    {
                        outputs[i] = Get(inputs[i]);
                    }
                }
                return outputs;
            }
        }

        /// <summary>
        /// دریافت گروهی ورودی‌ها با پیمایش مستقیم کش
        /// </summary>
        /// 
        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public TOutput[] GetUnsafe(Monsajem_Incs.Collection.Array.Base.IPointerArray<TInput> SortedInputs)
        {
            if (!Cache.CanCacheInAll)
                return SortedInputs.Select((c) =>_converter(c)).ToArray();

            if (SortedInputs == null)
                throw new ArgumentNullException(nameof(SortedInputs));

            int length = SortedInputs.Length;

            if (length == 0)
                return System.Array.Empty<TOutput>();

            lock (_sync)
            {
                var OrgSortedInputs = SortedInputs;
                int cacheCount = _cache.Count;

                if (cacheCount > 0)
                {
                    var FirstCacheKey = _cache.Keys.First().Value;
                    var LastCacheKey = _cache.Keys.Last().Value;
                    var FirstInputKey = _getKeyInput(SortedInputs[0]);
                    var LastInputKey = _getKeyInput(SortedInputs[length - 1]);

                    var FirstKeyCompare = _keyComparer.Compare(FirstCacheKey, FirstInputKey);
                    var LastKeyCompare = _keyComparer.Compare(LastCacheKey, LastInputKey);

                    int? PositionFirst =null;
                    int? PositionLast = null;

                    Func<TOutput[]> MakeOutput = () =>
                    {
                        int Start = PositionFirst==null?
                                         _cache.Keys.BinarySearch(FirstInputKey).Index
                                         :PositionFirst.Value;
                        int End = PositionLast==null?
                                        _cache.Keys.BinarySearch(LastInputKey).Index
                                        :PositionLast.Value;

                        int Start_2 = _cache.Keys.ToList().IndexOf(FirstInputKey);
                        int End_2 = _cache.Keys.ToList().IndexOf(LastInputKey);

                        // دسترسی مستقیم به کلیدها و مقادیر
                        //var CachedKeys = _cache.Keys.ToPointer().To(End).From(Start);
                        var CachedValues = _cache.Values.ToPointer().To(End).From(Start);

                        if (CachedValues.Length == SortedInputs.Length)
                            return CachedValues;
                        else
                            throw new Exception("missmach Cached length");
                    };

                    if (FirstKeyCompare <= 0 && LastKeyCompare >= 0)
                    {
                        return MakeOutput();
                    }
                    else if (FirstKeyCompare < 0)
                    {
                        var LastKey = _cache.Keys.Last().Value;
                        var Calculated = SortedInputs.Browse((c) => (Key: _getKeyInput(c), Output: _converter(c))).
                                         TakeLastWhile((c) =>
                                         {
                                             var Result = _keyComparer.Compare(c.Key, LastKey);
                                             if (Result < 0)
                                                 throw new Exception("not sync");
                                             return Result != 0;
                                         });
                        var RemindLength = SortedInputs.Length - Calculated.Length;
                        if (RemindLength>0)
                        {
                            if (_keyComparer.Compare(
                                    _cache.Keys.ToPointer().TakeLast(RemindLength).FirstItem(),
                                    _getKeyInput(SortedInputs[0]))!=0)
                                throw new Exception("not sync");
                        }
                        _cache.Keys.Insert(_cache.Keys.Length, Calculated.Select((c) => c.Key));
                        _cache.Values.Insert(_cache.Values.Length, Calculated.Select((c) => c.Output));
                        PositionFirst = _cache.Keys.Length - SortedInputs.Length;
                        PositionLast = _cache.Keys.Length - 1;
                        return MakeOutput();
                    }
                    else if (LastKeyCompare > 0)
                    {
                        var FirstKey = _cache.Keys.First().Value;
                        var Calculated = SortedInputs.Browse((c) => (Key: _getKeyInput(c), Output: _converter(c))).
                                        TakeFirstWhile((c) =>
                                        {
                                            var Result = _keyComparer.Compare(c.Key, FirstKey);
                                            if (Result > 0)
                                                throw new Exception("not sync");
                                            return Result != 0;
                                        });
                        var RemindLength = SortedInputs.Length - Calculated.Length;
                        if (RemindLength > 0)
                        {
                            if (_keyComparer.Compare(
                                    _cache.Keys.ToPointer().TakeFirst(RemindLength).LastItem(),
                                    _getKeyInput(SortedInputs.LastItem())) != 0)
                                throw new Exception("not sync");
                        }
                        _cache.Keys.Insert(0, Calculated.Select((c) => c.Key));
                        _cache.Values.Insert(0, Calculated.Select((c) => c.Output));
                        PositionFirst = 0;
                        PositionLast = SortedInputs.Length - 1;
                        return MakeOutput();
                    }
                    else
                    {
                        {
                            var FirstKey = _cache.Keys.First().Value;
                            var Calculated = SortedInputs.Browse((c) => (Key: _getKeyInput(c), Output: _converter(c))).
                                            TakeFirstWhile((c) => _keyComparer.Compare(c.Key, FirstKey) != 0).ToArray();
                            _cache.Keys.Insert(0, Calculated.Select((c) => c.Key));
                            _cache.Values.Insert(0, Calculated.Select((c) => c.Output));
                        }
                        {
                            var LastKey = _cache.Keys.Last().Value;
                            var Calculated = SortedInputs.Browse((c) => (Key: _getKeyInput(c), Output: _converter(c))).
                                            TakeLastWhile((c) => _keyComparer.Compare(c.Key, LastKey) != 0);
                            _cache.Keys.Insert(_cache.Keys.Length, Calculated.Select((c) => c.Key));
                            _cache.Values.Insert(_cache.Values.Length, Calculated.Select((c) => c.Output));
                        }
                        PositionFirst = 0;
                        PositionLast = SortedInputs.Length - 1;
                        return MakeOutput();
                    }
                }
                else
                {
                    var Recalculated = SortedInputs.Select((c) => (Key: _getKeyInput(c), Output: _converter(c))).ToArray();
                    var Keys = Recalculated.Select((c) => c.Key);
                    var Outputs = Recalculated.Select((c) => c.Output).ToArray();
                    _cache.Keys.Insert(Keys);
                    _cache.Values.Insert(Outputs);
                    return Outputs;

                }
            }
        }


        public int Count
        {
            get
            {
                lock (_sync)
                    return _cache.Count;
            }
        }

        public void Clear()
        {
            lock (_sync)
                _cache.Clear();
        }
    }
}
