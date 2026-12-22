# Cache

## Purpose

This folder contains key-based caching helpers for expensive computations or conversions. The cache types store results in the framework's ordered Dictionary implementation and expose a Get method that either returns an existing result or calculates it.

There are two distinct implementations in this folder:

- Cache<TOutput,TKey> in CacheX1.cs: a key/result cache with per-key single-flight coordination and a configurable maximum number of cached results.
- Cache<TInput,TOutput,TKey> in CacheHardDrive.cs: a cache that derives keys from input values and provides single-item and batch APIs.

Despite the CacheHardDrive.cs filename, the current implementation shown in that file stores entries in an in-memory Dictionary and does not perform disk persistence.

## Cache by explicit key

    using Monsajem_Incs.Collection.Cache;

    var cache = new Cache<string, int>();

    string GetLabel(int id)
    {
        return cache.Get(id, () => ExpensiveLookup(id));
    }

    string ExpensiveLookup(int id)
    {
        Console.WriteLine("Calculating " + id);
        return "Item-" + id;
    }

    Console.WriteLine(GetLabel(12));
    Console.WriteLine(GetLabel(12)); // served from cache

The first generic argument is the output type and the second is the key type.

## Cache with input-to-key mapping

For the input-oriented variant, supply a converter and a key selector:

    using Monsajem_Incs.Collection.Cache;

    var cache = new Cache<int, string, int>(
        converter: text => text.Length,
        getKeyInput: text => text);

    int first = cache.Get("hello");
    int second = cache.Get("hello");

The generic order is Cache<TInput,TOutput,TKey>. Get(input) calculates its cache key through getKeyInput and uses converter only on a cache miss.

You can also provide a key and a factory explicitly:

    int length = cache.Get("hello", () => "hello".Length);

## Cache controls

The explicit-key cache exposes:

- CanCache: enables or disables caching on this cache instance.
- Cache.CanCacheInAll: a static global switch affecting all cache instances.
- MaxCache: maximum number of entries retained by Cache<TOutput,TKey>.
- GetConvert<T>: typed convenience conversion through the cached output.
- DontCacheGetConvert<T>: execute the factory without storing its result.

When caching is disabled, Get invokes the factory directly.

## Concurrency behavior

Cache<TOutput,TKey> tracks active calculations by key. If multiple callers request the same key while its factory is running, the later callers wait for that calculation and receive the same result. Calculations for different keys are performed outside the cache lock and are not intentionally serialized behind one long-running factory.

If a factory throws, its waiting callers observe the exception and the in-progress entry is removed so a later call may retry.

## Batch input behavior and cautions

The input-oriented cache provides Get(TInput[]) and GetUnsafe(IPointerArray<TInput>). The batch implementation orders inputs by their extracted keys before performing its cache lookup; the returned result array follows that sorted order, not necessarily the original input order. Account for that behavior before using the batch result as a positional replacement for the input array.

GetUnsafe expects an already sorted pointer-array input. Its name indicates that the caller is responsible for meeting the method's preconditions. Prefer the normal Get overload unless you have verified ordering and range assumptions.

## When to use it

Use these helpers when:
- A computation is expensive and many requests repeat the same key.
- Several concurrent callers may request the same result at once.
- A deterministic key can be extracted from the input.

Do not use the cache when the output changes independently of the key unless you provide an invalidation/replacement strategy. The current public API does not expose a general expiration policy.
