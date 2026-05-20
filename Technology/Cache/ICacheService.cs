namespace TiendaMascotas.Technology.Cache;

/// <summary>
/// Interfaz del servicio de caché. Definida en Infrastructure.
/// </summary>
public interface ICacheService
{
    T? Get<T>(string key);
    void Set<T>(string key, T value, TimeSpan? ttl = null);
    void Remove(string key);
    bool Exists(string key);
}
