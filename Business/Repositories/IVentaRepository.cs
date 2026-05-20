namespace TiendaMascotas.Business.Repositories;

using TiendaMascotas.Business.Aggregates;

/// <summary>Interfaz de repositorio definida en el Dominio. La implementación vive en Infrastructure.</summary>
public interface IVentaRepository
{
    void Guardar(VentaAggregate venta);
    IReadOnlyList<VentaAggregate> ObtenerPorCliente(Guid clienteId);
    double TotalVentas();
}
