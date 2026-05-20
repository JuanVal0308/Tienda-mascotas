namespace TiendaMascotas.Business.Events;

/// <summary>Evento: un cliente fue registrado en el sistema.</summary>
public class ClienteRegistradoEvent : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OcurridoEn { get; } = DateTime.Now;
    public Guid ClienteId { get; }
    public string Nombre { get; }
    public string Telefono { get; }

    public ClienteRegistradoEvent(Guid clienteId, string nombre, string telefono)
    {
        ClienteId = clienteId;
        Nombre    = nombre;
        Telefono  = telefono;
    }
}
