namespace TiendaMascotas.Technology.Repositories;

using TiendaMascotas.Business.Mascotas;
using TiendaMascotas.Business.Repositories;

/// <summary>
/// Implementación en memoria del IMascotaRepository.
/// No referencia tecnologías externas (SQL, NoSQL, APIs).
/// </summary>
public class MascotaRepository : IMascotaRepository
{
    private readonly List<IMascota> _store = new();

    public void Guardar(IMascota mascota) => _store.Add(mascota);

    public IReadOnlyList<IMascota> ObtenerTodas() => _store.AsReadOnly();

    public IReadOnlyList<IMascota> ObtenerPorTipo(string tipo)
        => _store.Where(m => m.GetTipo().Equals(tipo, StringComparison.OrdinalIgnoreCase))
                 .ToList().AsReadOnly();
}
