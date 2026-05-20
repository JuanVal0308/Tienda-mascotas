namespace TiendaMascotas.Technology.ORM;

using TiendaMascotas.Business.Aggregates;
using TiendaMascotas.Business.ValueObjects;

/// <summary>
/// Mapper ORM: convierte entre VentaAggregate (dominio) y VentaRecord (persistencia).
/// Solo existe en la capa de Infraestructura.
/// </summary>
public class VentaMapper
{
    public VentaRecord ToRecord(VentaAggregate venta) =>
        new(venta.Id, venta.ClienteId, venta.NombreCliente,
            venta.NombreServicio, venta.Total.Valor,
            venta.MetodoPago, venta.PagoExitoso, venta.FechaVenta);

    public VentaAggregate ToDomain(VentaRecord r)
    {
        // Reconstrucción del agregado desde registro (sin emitir eventos)
        var venta = new VentaAggregateBuilder
        {
            Id            = r.Id,
            ClienteId     = r.ClienteId,
            NombreCliente = r.NombreCliente,
            NombreServicio = r.NombreServicio,
            Total         = new Precio(r.Total),
            MetodoPago    = r.MetodoPago,
            PagoExitoso   = r.PagoExitoso,
            FechaVenta    = r.FechaVenta
        };
        return venta.Build();
    }
}

/// <summary>Builder interno para reconstruir VentaAggregate desde persistencia.</summary>
internal class VentaAggregateBuilder
{
    public Guid Id { get; set; }
    public Guid ClienteId { get; set; }
    public string NombreCliente { get; set; } = string.Empty;
    public string NombreServicio { get; set; } = string.Empty;
    public Precio Total { get; set; } = null!;
    public string MetodoPago { get; set; } = string.Empty;
    public bool PagoExitoso { get; set; }
    public DateTime FechaVenta { get; set; }

    public VentaAggregate Build() => VentaAggregate.Reconstituir(
        Id, ClienteId, NombreCliente, NombreServicio,
        Total, MetodoPago, PagoExitoso, FechaVenta);
}
