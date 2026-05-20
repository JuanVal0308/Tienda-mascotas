namespace TiendaMascotas.Application.UseCases;

using TiendaMascotas.Business.Aggregates;
using TiendaMascotas.Business.Pagos;
using TiendaMascotas.Business.Repositories;
using TiendaMascotas.Business.Servicios;

/// <summary>
/// Use Case: realizar una venta aplicando el método de pago elegido (Strategy).
/// Una sola acción de negocio: procesar pago y persistir venta.
/// </summary>
public class RealizarVentaUseCase
{
    private readonly IVentaRepository _ventaRepo;

    public RealizarVentaUseCase(IVentaRepository ventaRepo)
        => _ventaRepo = ventaRepo;

    public VentaAggregate Ejecutar(
        ClienteAggregate cliente, ServicioBase servicio, IMetodoPago metodoPago)
    {
        var venta = VentaAggregate.Realizar(cliente, servicio, metodoPago);
        _ventaRepo.Guardar(venta);
        return venta;
    }
}
