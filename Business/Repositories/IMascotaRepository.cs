namespace TiendaMascotas.Business.Repositories;

using TiendaMascotas.Business.Mascotas;

/// <summary>Interfaz de repositorio definida en el Dominio. La implementación vive en Infrastructure.</summary>
public interface IMascotaRepository
{
    void Guardar(IMascota mascota);
    IReadOnlyList<IMascota> ObtenerTodas();
    IReadOnlyList<IMascota> ObtenerPorTipo(string tipo);
}
