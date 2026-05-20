namespace TiendaMascotas.Technology.Cache;

/// <summary>
/// Implementación en memoria del servicio de caché con soporte de TTL.
/// Solo se usa en la capa de Infraestructura.
/// </summary>
public class MemoryCacheService : ICacheService
{
    private record CacheEntry(object Value, DateTime? Expira);
    private readonly Dictionary<string, CacheEntry> _cache = new();

    public T? Get<T>(string key)
    {
        if (!_cache.TryGetValue(key, out var entry)) return default;
        if (entry.Expira.HasValue && DateTime.Now > entry.Expira.Value)
        {
            _cache.Remove(key);
            return default;
        }
        return (T)entry.Value;
    }

    public void Set<T>(string key, T value, TimeSpan? ttl = null)
    {
        if (value is null) return;
        var expira = ttl.HasValue ? DateTime.Now.Add(ttl.Value) : (DateTime?)null;
        _cache[key] = new CacheEntry(value, expira);
        Console.WriteLine($"[Cache] SET '{key}'" + (ttl.HasValue ? $" TTL:{ttl.Value.TotalSeconds}s" : ""));
    }

    public void Remove(string key)
    {
        _cache.Remove(key);
        Console.WriteLine($"[Cache] REMOVE '{key}'");
    }

    public bool Exists(string key)
    {
        if (!_cache.TryGetValue(key, out var entry)) return false;
        if (entry.Expira.HasValue && DateTime.Now > entry.Expira.Value)
        {
            _cache.Remove(key);
            return false;
        }
        return true;
    }
}
