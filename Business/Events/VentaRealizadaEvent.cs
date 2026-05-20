namespace TiendaMascotas.Business.Events;

/// <summary>Evento: una venta fue realizada y el pago aprobado.</summary>
public class VentaRealizadaEvent : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OcurridoEn { get; } = DateTime.Now;
    public Guid VentaId { get; }
    public string NombreCliente { get; }
    public double Total { get; }

    public VentaRealizadaEvent(Guid ventaId, string nombreCliente, double total)
    {
        VentaId       = ventaId;
        NombreCliente = nombreCliente;
        Total         = total;
    }
}
