namespace TiendaMascotas.Presentation.Controllers;

using TiendaMascotas.Application.UseCases;
using TiendaMascotas.Business.Aggregates;
using TiendaMascotas.Business.Pagos;
using TiendaMascotas.Business.Servicios;
using TiendaMascotas.Presentation.DTOs;

/// <summary>
/// Controller delgado: valida DTO, invoca RealizarVentaUseCase, retorna FacturaResponseDto.
/// No contiene lógica de negocio.
/// </summary>
public class VentaController
{
    private readonly RealizarVentaUseCase _ventaUC;
    private readonly GenerarFacturaUseCase _facturaUC;

    public VentaController(RealizarVentaUseCase ventaUC, GenerarFacturaUseCase facturaUC)
    {
        _ventaUC   = ventaUC;
        _facturaUC = facturaUC;
    }

    public void ProcesarVenta(
        RealizarVentaDto dto, ClienteAggregate cliente,
        ServicioBase servicio, IMetodoPago metodoPago)
    {
        // Validación en el boundary
        dto.Validar();

        try
        {
            // Invocar Use Case (commit)
            _ventaUC.Ejecutar(cliente, servicio, metodoPago);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"[VentaController] ✘ Error (rollback): {ex.Message}");
            throw;
        }
    }

    public void MostrarFactura(ClienteAggregate cliente)
        => _facturaUC.Ejecutar(cliente);
}
