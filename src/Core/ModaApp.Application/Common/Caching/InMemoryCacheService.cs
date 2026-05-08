using System.Collections.Concurrent;
using ModaApp.Domain.Caching.Abstractions;
using ModaApp.Domain.Caching.Enums;

namespace ModaApp.Application.Common.Caching;

public sealed class InMemoryCacheService : ICache
{
    private sealed record CacheEntry(object? Value, DateTime? AbsoluteExpiry);

    private readonly ConcurrentDictionary<string, ConcurrentDictionary<string, CacheEntry>> _stores = new();

    private ConcurrentDictionary<string, CacheEntry> GetStore(CacheInstanceType t)
        => _stores.GetOrAdd(t.ToString(), _ => new ConcurrentDictionary<string, CacheEntry>());

    private static bool TryGetEntry(ConcurrentDictionary<string, CacheEntry> store, string key, out CacheEntry? entry)
    {
        if (!store.TryGetValue(key, out var e))
        {
            entry = null;
            return false;
        }

        if (e.AbsoluteExpiry.HasValue && e.AbsoluteExpiry.Value < DateTime.UtcNow)
        {
            store.TryRemove(key, out _);
            entry = null;
            return false;
        }

        entry = e;
        return true;
    }

    public T? Get<T>(string key, CacheInstanceType instanceTypeCode)
    {
        var store = GetStore(instanceTypeCode);
        return TryGetEntry(store, key, out var e) && e!.Value is T t ? t : default;
    }

    public Task<T?> GetAsync<T>(string key, CacheInstanceType instanceTypeCode, CancellationToken token = default)
        => Task.FromResult(Get<T>(key, instanceTypeCode));

    public Task<string?> GetAsync(string key, CacheInstanceType instanceTypeCode, CancellationToken token = default)
        => Task.FromResult(Get<string>(key, instanceTypeCode));

    public bool Set<T>(string key, T value, int duration, CacheInstanceType instanceTypeCode, bool extend = false) where T : class
        => Set(key, value, TimeSpan.FromSeconds(duration), instanceTypeCode, extend);

    public bool Set<T>(string key, T value, TimeSpan duration, CacheInstanceType instanceTypeCode, bool extend = false) where T : class
    {
        var store = GetStore(instanceTypeCode);
        var exp = DateTime.UtcNow.Add(duration);
        store.AddOrUpdate(key, new CacheEntry(value, exp), (_, _) => new CacheEntry(value, exp));
        return true;
    }

    public bool Set<T>(string key, T value, DateTime duration, CacheInstanceType instanceTypeCode, bool extend = false) where T : class
    {
        var store = GetStore(instanceTypeCode);
        store.AddOrUpdate(key, new CacheEntry(value, duration), (_, _) => new CacheEntry(value, duration));
        return true;
    }

    public Task<bool> SetAsync<T>(string key, T value, int duration, CacheInstanceType instanceTypeCode, bool extend = false, CancellationToken token = default) where T : class
        => Task.FromResult(Set(key, value, duration, instanceTypeCode, extend));

    public Task<bool> SetAsync<T>(string key, T value, TimeSpan duration, CacheInstanceType instanceTypeCode, bool extend = false, CancellationToken token = default) where T : class
        => Task.FromResult(Set(key, value, duration, instanceTypeCode, extend));

    public Task<bool> SetAsync<T>(string key, T value, DateTime duration, CacheInstanceType instanceTypeCode, bool extend = false, CancellationToken token = default) where T : class
        => Task.FromResult(Set(key, value, duration, instanceTypeCode, extend));

    public bool Remove(string key, CacheInstanceType instanceTypeCode)
        => GetStore(instanceTypeCode).TryRemove(key, out _);

    public Task<bool> RemoveAsync(string key, CacheInstanceType instanceTypeCode, CancellationToken token = default)
        => Task.FromResult(Remove(key, instanceTypeCode));

    public bool Exists(string key, CacheInstanceType instanceTypeCode)
        => TryGetEntry(GetStore(instanceTypeCode), key, out _);

    public Task<bool> ExistsAsync(string key, CacheInstanceType instanceTypeCode, CancellationToken token = default)
        => Task.FromResult(Exists(key, instanceTypeCode));

    public TimeSpan? TimeToLive(string key, CacheInstanceType cacheInstanceType)
    {
        if (!GetStore(cacheInstanceType).TryGetValue(key, out var e) || !e.AbsoluteExpiry.HasValue)
            return null;
        var rem = e.AbsoluteExpiry.Value - DateTime.UtcNow;
        return rem < TimeSpan.Zero ? TimeSpan.Zero : rem;
    }

    public Task<TimeSpan?> TimeToLiveAsync(string key, CacheInstanceType cacheInstanceType, CancellationToken token = default)
        => Task.FromResult(TimeToLive(key, cacheInstanceType));
}
