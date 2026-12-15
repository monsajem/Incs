
using Monsajem_Incs.Collection.Array;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace Monsajem_Incs.Collection.Cache
{
    public class Cache
    {
        public static bool CanCacheInAll = true;
    }
    public class Cache<TOutput, TKey>
    {
        public bool CanCache = true;
        public uint MaxCache = uint.MaxValue;
        private class Work
        {
            public TKey Calculating;
            public TOutput Result;
            public TaskCompletionSource Waiting;
        }

        public readonly Monsajem_Incs.Collection.Dictionary<TKey, TOutput> _cache;
        public readonly Monsajem_Incs.Collection.Dictionary<UInt128, TKey> _cacheID;
        private UInt128 LastID;
        private readonly SortedDictionary<TKey, Work> _calculating;
        private readonly IComparer<TKey> _keyComparer;

        private readonly ReaderWriterLockSlim Sync = new ReaderWriterLockSlim();

        public Cache(IComparer<TKey> keyComparer = null)
        {
            _keyComparer = keyComparer ??
                Comparer<TKey>.Default;
            _calculating =new SortedDictionary<TKey, Work>(_keyComparer);

            _cache =
                new Monsajem_Incs.Collection.Dictionary<TKey, TOutput>(
                    new Monsajem_Incs.Collection.Array.TreeBased.Array<TKey>(),
                    new Monsajem_Incs.Collection.Array.TreeBased.Array<TOutput>());
            _cacheID = new Monsajem_Incs.Collection.Dictionary<UInt128, TKey>(
                    new Monsajem_Incs.Collection.Array.TreeBased.Array<UInt128>(),
                    new Monsajem_Incs.Collection.Array.TreeBased.Array<TKey>());
        }


        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public TOutput GetEmpty()
        {
            return default;
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public TOutput Get(TKey Key, Func<TOutput> CreateOutput)
        {
            if (!Cache.CanCacheInAll || !CanCache)
                return CreateOutput();

            Work Working;
            bool RootWorking = false;

            Sync.EnterWriteLock();
            try
            {
                if (_calculating.TryGetValue(Key, out var NewWorking))
                {
                    Working = NewWorking;
                }
                else
                {
                    if (_cache.TryGetValue(Key, out var cached))
                        return cached;

                    Working = new Work()
                    {
                        Calculating = Key,
                        Waiting = new TaskCompletionSource(
                            TaskCreationOptions.RunContinuationsAsynchronously)
                    };

                    _calculating.Add(Key, Working);
                    RootWorking = true;
                }
            }
            finally
            {
                Sync.ExitWriteLock();
            }

            if (!RootWorking)
            {
                Working.Waiting.Task.GetAwaiter().GetResult();
                return Working.Result;
            }

            try
            {
                // محاسبه کاملاً خارج از Lock
                var Result = CreateOutput();

                Sync.EnterWriteLock();
                try
                {
                    if (_cache.AddIfNotExist(Key, Result))
                    {
                        LastID++;
                        _cacheID.Add(LastID, Key);

                        while (_cacheID.Count > MaxCache)
                        {
                            var Oldest = _cacheID.First();

                            _cacheID.Remove(Oldest.Key);

                            if (_cache.ContainsKey(Oldest.Value))
                                _cache.Remove(Oldest.Value);
                        }
                    }

                    Working.Result = Result;

                    if (_calculating.TryGetValue(Key, out var Current) &&
                        ReferenceEquals(Current, Working))
                    {
                        _calculating.Remove(Key);
                    }
                }
                finally
                {
                    Sync.ExitWriteLock();
                }

                Working.Waiting.TrySetResult();
                return Result;
            }
            catch (Exception ex)
            {
                Sync.EnterWriteLock();
                try
                {
                    if (_calculating.TryGetValue(Key, out var Current) &&
                        ReferenceEquals(Current, Working))
                    {
                        _calculating.Remove(Key);
                    }
                }
                finally
                {
                    Sync.ExitWriteLock();
                }

                Working.Waiting.TrySetException(ex);
                throw;
            }
        }



        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public t GetConvert<t>(TKey Key, Func<t> CreateOutput)
        {
            return (t)(object) Get(Key,()=>(TOutput)(object)CreateOutput());
        }


        [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.AggressiveInlining)]
        public t DontCacheGetConvert<t>(TKey Key, Func<t> CreateOutput)
        {
            return (t)(object)(TOutput)(object)CreateOutput();
        }
    }
}
