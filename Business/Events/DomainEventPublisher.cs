namespace TiendaMascotas.Business.Events;

/// <summary>
/// Publicador estático de Domain Events.
/// Los agregados lo invocan para notificar a los suscriptores.
/// </summary>
public static class DomainEventPublisher
{
    private static readonly List<Action<IDomainEvent>> _handlers = new();

    public static void Subscribe(Action<IDomainEvent> handler)
        => _handlers.Add(handler);

    public static void Publish(IDomainEvent evt)
    {
        foreach (var handler in _handlers)
            handler(evt);
    }

    public static void Clear() => _handlers.Clear();
}
