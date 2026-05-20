namespace TiendaMascotas.Application.Services;

using TiendaMascotas.Business.Aggregates;
using TiendaMascotas.Business.Repositories;

/// <summary>
/// Application Service que genera facturas y resúmenes de ventas
/// por cliente consultando el repositorio de ventas.
/// </summary>
public class FacturaService
{
    private readonly IVentaRepository _ventaRepository;

    public FacturaService(IVentaRepository ventaRepository)
    {
        _ventaRepository = ventaRepository;
    }

    /// <summary>Genera e imprime la factura detallada de un cliente.</summary>
    public void GenerarFactura(ClienteAggregate cliente)
    {
        var ventas = _ventaRepository.ObtenerPorCliente(cliente.Id);

        Console.WriteLine($"\n[FacturaService] ═══════════════════════════════════");
        Console.WriteLine($"  FACTURA — Cliente: {cliente.Nombre}");
        Console.WriteLine($"  Teléfono: {cliente.Telefono}");
        Console.WriteLine($"  Fecha: {DateTime.Now:dd/MM/yyyy HH:mm}");
        Console.WriteLine($"  ───────────────────────────────────");
        Console.WriteLine($"  Servicios:");

        double subtotal = 0;
        foreach (var v in ventas.Where(x => x.PagoExitoso))
        {
            Console.WriteLine($"    • {v.NombreServicio,-25} ${v.Total.Valor,8:F2}");
            subtotal += v.Total.Valor;
        }

        Console.WriteLine($"  ───────────────────────────────────");
        Console.WriteLine($"  TOTAL:                      ${subtotal,8:F2}");
        Console.WriteLine($"  Pagos registrados:");
        foreach (var v in ventas)
            Console.WriteLine($"    [{(v.PagoExitoso ? "✔" : "✘")}] {v.MetodoPago,-20} ${v.Total.Valor,8:F2}");

        Console.WriteLine($"═══════════════════════════════════════");
    }
}
