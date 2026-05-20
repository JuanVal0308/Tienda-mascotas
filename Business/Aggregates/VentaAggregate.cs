namespace TiendaMascotas.Business.Aggregates;

using TiendaMascotas.Business.Events;
using TiendaMascotas.Business.Pagos;
using TiendaMascotas.Business.Servicios;
using TiendaMascotas.Business.ValueObjects;

/// <summary>
/// Aggregate Root: Venta.
/// Gestiona el proceso de pago aplicando el patrón Strategy.
/// Emite VentaRealizadaEvent cuando el pago es aprobado.
/// </summary>
public class VentaAggregate : AggregateRoot
{
    public Guid ClienteId { get; private set; }
    public string NombreCliente { get; private set; } = string.Empty;
    public string NombreServicio { get; private set; } = string.Empty;
    public Precio Total { get; private set; } = null!;
    public string MetodoPago { get; private set; } = string.Empty;
    public bool PagoExitoso { get; private set; }
    public DateTime FechaVenta { get; private set; }

    private VentaAggregate() { } // para ORM

    /// <summary>
    /// Factory method: crea una venta y procesa el pago (Strategy).
    /// Emite VentaRealizadaEvent si el pago es aprobado.
    /// </summary>
    public static VentaAggregate Realizar(
        ClienteAggregate cliente, ServicioBase servicio, IMetodoPago metodoPago)
    {
        if (cliente is null) throw new ArgumentNullException(nameof(cliente));
        if (servicio is null) throw new ArgumentNullException(nameof(servicio));
        if (metodoPago is null) throw new ArgumentNullException(nameof(metodoPago));

        double monto = servicio.GetCosto();
        bool exitoso = metodoPago.Procesar(monto);

        var venta = new VentaAggregate
        {
            ClienteId     = cliente.Id,
            NombreCliente = cliente.Nombre.Valor,
            NombreServicio = servicio.Nombre,
            Total         = new Precio(monto),
            MetodoPago    = metodoPago.GetType().Name,
            PagoExitoso   = exitoso,
            FechaVenta    = DateTime.Now
        };

        if (exitoso)
        {
            venta.RaiseDomainEvent(
                new VentaRealizadaEvent(venta.Id, cliente.Nombre.Valor, monto));
            Console.WriteLine($"[VentaAggregate] ✔ Venta realizada — {cliente.Nombre} | " +
                              $"{servicio.Nombre} | {venta.Total}");
        }
        else
            Console.WriteLine($"[VentaAggregate] ✘ Pago rechazado con {metodoPago.GetType().Name}");

        return venta;
    }

    /// <summary>Reconstituye el agregado desde persistencia (sin emitir eventos).</summary>
    public static VentaAggregate Reconstituir(
        Guid id, Guid clienteId, string nombreCliente, string nombreServicio,
        Precio total, string metodoPago, bool pagoExitoso, DateTime fechaVenta)
    {
        return new VentaAggregate
        {
            Id             = id,
            ClienteId      = clienteId,
            NombreCliente  = nombreCliente,
            NombreServicio = nombreServicio,
            Total          = total,
            MetodoPago     = metodoPago,
            PagoExitoso    = pagoExitoso,
            FechaVenta     = fechaVenta
        };
    }
}
