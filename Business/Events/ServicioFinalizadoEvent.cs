namespace TiendaMascotas.Business.Events;

/// <summary>Evento: un servicio fue completado y llegó a estado Finalizado.</summary>
public class ServicioFinalizadoEvent : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OcurridoEn { get; } = DateTime.Now;
    public string NombreServicio { get; }
    public string EstadoFinal { get; }

    public ServicioFinalizadoEvent(string nombreServicio, string estadoFinal)
    {
        NombreServicio = nombreServicio;
        EstadoFinal    = estadoFinal;
    }
}
