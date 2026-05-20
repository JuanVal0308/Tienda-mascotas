namespace TiendaMascotas.Business.Repositories;

using TiendaMascotas.Business.Aggregates;

/// <summary>Interfaz de repositorio definida en el Dominio. La implementación vive en Infrastructure.</summary>
public interface ICitaRepository
{
    void Guardar(CitaAggregate cita);
    IReadOnlyList<CitaAggregate> ObtenerPorCliente(Guid clienteId);
    IReadOnlyList<CitaAggregate> ObtenerTodas();
}
