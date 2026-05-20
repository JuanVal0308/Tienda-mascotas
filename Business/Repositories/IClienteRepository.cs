namespace TiendaMascotas.Business.Repositories;

using TiendaMascotas.Business.Aggregates;

/// <summary>Interfaz de repositorio definida en el Dominio. La implementación vive en Infrastructure.</summary>
public interface IClienteRepository
{
    void Guardar(ClienteAggregate cliente);
    ClienteAggregate? ObtenerPorId(Guid id);
    ClienteAggregate? ObtenerPorNombre(string nombre);
    IReadOnlyList<ClienteAggregate> ObtenerTodos();
}
