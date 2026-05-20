namespace TiendaMascotas.Application.Services;

using TiendaMascotas.Business.Patrones.Observer;

/// <summary>
/// Application Service que coordina el patrón Observer para
/// enviar notificaciones a los clientes suscritos.
/// </summary>
public class NotificacionService
{
    private readonly ISubject _gestorServicios;

    public NotificacionService(ISubject gestorServicios)
    {
        _gestorServicios = gestorServicios;
    }

    /// <summary>Notifica a todos los observers suscritos con un evento personalizado.</summary>
    public void NotificarClientes(string evento)
    {
        Console.WriteLine($"[NotificacionService] Enviando notificación: \"{evento}\"");
        _gestorServicios.NotificarEvento(evento);
    }

    /// <summary>Notifica sobre la creación de un nuevo servicio.</summary>
    public void NotificarNuevoServicio(string nombreServicio) =>
        NotificarClientes($"Nuevo servicio disponible: {nombreServicio}");

    /// <summary>Notifica sobre un cambio de estado en un servicio.</summary>
    public void NotificarCambioEstado(string nombreServicio, string nuevoEstado) =>
        NotificarClientes($"Servicio '{nombreServicio}' cambió a estado: {nuevoEstado}");
}
