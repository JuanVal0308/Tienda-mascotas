namespace TiendaMascotas.Application.UseCases;

using TiendaMascotas.Business.Aggregates;
using TiendaMascotas.Business.Repositories;

/// <summary>
/// Use Case: generar la factura de un cliente consultando sus ventas.
/// Una sola acción: consultar y proyectar la información de facturación.
/// </summary>
public class GenerarFacturaUseCase
{
    private readonly IVentaRepository _ventaRepo;

    public GenerarFacturaUseCase(IVentaRepository ventaRepo)
        => _ventaRepo = ventaRepo;

    public void Ejecutar(ClienteAggregate cliente)
    {
        var ventas = _ventaRepo.ObtenerPorCliente(cliente.Id);
        double subtotal = ventas.Where(v => v.PagoExitoso).Sum(v => v.Total.Valor);

        Console.WriteLine($"\n[GenerarFacturaUseCase] ═══════════════════════════════");
        Console.WriteLine($"  FACTURA — Cliente: {cliente.Nombre}");
        Console.WriteLine($"  Teléfono: {cliente.Telefono}");
        Console.WriteLine($"  Fecha: {DateTime.Now:dd/MM/yyyy HH:mm}");
        Console.WriteLine($"  ───────────────────────────────────");
        Console.WriteLine($"  Servicios:");
        foreach (var v in ventas.Where(x => x.PagoExitoso))
            Console.WriteLine($"    • {v.NombreServicio,-25} {v.Total,10}");
        Console.WriteLine($"  ───────────────────────────────────");
        Console.WriteLine($"  TOTAL:                      ${subtotal,8:F2}");
        foreach (var v in ventas)
            Console.WriteLine($"    [{(v.PagoExitoso ? "✔" : "✘")}] {v.MetodoPago,-20} ${v.Total.Valor,8:F2}");
        Console.WriteLine($"═══════════════════════════════════════");
    }
}
