namespace Adv_c_1.Generics;

/// <summary>Q20: Generic cache with expiration.</summary>
public class Cache<TKey, TValue> where TKey : notnull
{
    private sealed class Entry
    {
        public TValue Value { get; init; } = default!;
        public DateTimeOffset? ExpiresAtUtc { get; init; }
    }

    private readonly Dictionary<TKey, Entry> _map = new();

    /// <param name="ttl">Optional time-to-live from UtcNow.</param>
    public void Add(TKey key, TValue value, TimeSpan? ttl = null)
    {
        DateTimeOffset? expires = ttl is null ? null : DateTimeOffset.UtcNow + ttl;
        _map[key] = new Entry { Value = value, ExpiresAtUtc = expires };
    }

    /// <summary>Returns default and removes entry if missing or past ExpiresAtUtc.</summary>
    public TValue? Get(TKey key)
    {
        if (!_map.TryGetValue(key, out var entry))
            return default;

        if (entry.ExpiresAtUtc is { } exp && DateTimeOffset.UtcNow >= exp)
        {
            _map.Remove(key);
            return default;
        }

        return entry.Value;
    }

    public bool Remove(TKey key) => _map.Remove(key);

    /// <summary>False if missing or expired (expired entries are removed lazily).</summary>
    public bool Contains(TKey key)
    {
        if (!_map.TryGetValue(key, out var entry))
            return false;

        if (entry.ExpiresAtUtc is { } exp && DateTimeOffset.UtcNow >= exp)
        {
            _map.Remove(key);
            return false;
        }

        return true;
    }
}
