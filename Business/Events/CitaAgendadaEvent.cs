namespace TiendaMascotas.Business.Events;

/// <summary>Evento: una cita fue agendada en el sistema.</summary>
public class CitaAgendadaEvent : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OcurridoEn { get; } = DateTime.Now;
    public Guid CitaId { get; }
    public string NombreCliente { get; }
    public DateTime FechaCita { get; }

    public CitaAgendadaEvent(Guid citaId, string nombreCliente, DateTime fechaCita)
    {
        CitaId        = citaId;
        NombreCliente = nombreCliente;
        FechaCita     = fechaCita;
    }
}
