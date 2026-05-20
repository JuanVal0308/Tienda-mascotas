namespace TiendaMascotas.Technology.Patterns.Observer;

using TiendaMascotas.Business.Entities;
using TiendaMascotas.Business.Patrones.Observer;
using TiendaMascotas.Business.Servicios;

/// <summary>
/// GestorServicios actúa como Subject en el patrón Observer.
/// Notifica a los clientes suscritos cuando se crea un nuevo servicio.
/// </summary>
public class GestorServicios : ISubject, IGestorServicios
{
    private readonly List<IObserver> _observers = new();
    private string _ultimoEvento = string.Empty;

    public void Attach(IObserver o)
    {
        _observers.Add(o);
        Console.WriteLine($"[Observer] Observador registrado: {o.GetType().Name}");
    }

    public void Detach(IObserver o)
    {
        _observers.Remove(o);
        Console.WriteLine($"[Observer] Observador removido: {o.GetType().Name}");
    }

    public void Notify()
    {
        foreach (var observer in _observers)
            observer.Update(_ultimoEvento);
    }

    /// <summary>
    /// Notifica a todos los observadores con un evento específico.
    /// Usado por la capa de aplicación para enviar mensajes personalizados.
    /// </summary>
    public void NotificarEvento(string evento)
    {
        _ultimoEvento = evento;
        Notify();
    }

    public void CrearServicio(IServicio servicio)
    {
        Console.WriteLine($"\n[GestorServicios] Servicio creado: {servicio.GetType().Name}");
        _ultimoEvento = $"Nuevo servicio disponible: {servicio.GetType().Name} (${servicio.GetCosto():F2})";
        Notify();
        servicio.EjecutarServicio();
    }
}
