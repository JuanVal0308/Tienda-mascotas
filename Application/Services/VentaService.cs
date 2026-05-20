namespace TiendaMascotas.Application.Services;

using TiendaMascotas.Business.Aggregates;
using TiendaMascotas.Business.Pagos;
using TiendaMascotas.Business.Repositories;
using TiendaMascotas.Business.Servicios;

/// <summary>
/// Application Service que coordina el patrón Strategy para procesar
/// pagos de servicios y registrar ventas en el repositorio.
/// </summary>
public class VentaService
{
    private readonly IVentaRepository _ventaRepository;

    public VentaService(IVentaRepository ventaRepository)
    {
        _ventaRepository = ventaRepository;
    }

    /// <summary>Registra la venta de un servicio aplicando el método de pago elegido (Strategy).</summary>
    public bool RegistrarVenta(ClienteAggregate cliente, ServicioBase servicio, IMetodoPago metodoPago)
    {
        double total = servicio.GetCosto();
        Console.WriteLine($"[VentaService] Procesando venta — Cliente: {cliente.Nombre} | " +
                          $"Servicio: {servicio.Nombre} | Total: ${total:F2}");

        var venta = VentaAggregate.Realizar(cliente, servicio, metodoPago);
        _ventaRepository.Guardar(venta);

        if (venta.PagoExitoso)
            Console.WriteLine($"[VentaService] ✔ Pago aprobado con {metodoPago.GetType().Name}");
        else
            Console.WriteLine($"[VentaService] ✘ Pago rechazado con {metodoPago.GetType().Name}");

        return venta.PagoExitoso;
    }
}
