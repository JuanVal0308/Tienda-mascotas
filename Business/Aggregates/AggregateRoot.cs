namespace TiendaMascotas.Business.Aggregates;

using TiendaMascotas.Business.Events;

/// <summary>
/// Base para todas las raíces de agregado.
/// Gestiona la colección de Domain Events pendientes de publicar.
/// </summary>
public abstract class AggregateRoot
{
    public Guid Id { get; protected set; } = Guid.NewGuid();

    private readonly List<IDomainEvent> _domainEvents = new();

    protected void RaiseDomainEvent(IDomainEvent evt)
    {
        _domainEvents.Add(evt);
        DomainEventPublisher.Publish(evt);
    }

    public IReadOnlyList<IDomainEvent> GetDomainEvents() => _domainEvents.AsReadOnly();
    public void ClearDomainEvents() => _domainEvents.Clear();
}
