namespace TiendaMascotas.Business.Events;

/// <summary>Interfaz marcadora para todos los Domain Events.</summary>
public interface IDomainEvent
{
    Guid EventId { get; }
    DateTime OcurridoEn { get; }
}
