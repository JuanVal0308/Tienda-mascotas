namespace TiendaMascotas.Application.UseCases;

using TiendaMascotas.Business.Patrones.Observer;

/// <summary>
/// Use Case: enviar notificación a todos los clientes suscritos (Observer).
/// Una sola acción de negocio: notificar un evento.
/// </summary>
public class NotificarClientesUseCase
{
    private readonly ISubject _gestorServicios;

    public NotificarClientesUseCase(ISubject gestorServicios)
        => _gestorServicios = gestorServicios;

    public void Ejecutar(string evento)
    {
        Console.WriteLine($"[NotificarClientesUseCase] Enviando: \"{evento}\"");
        _gestorServicios.NotificarEvento(evento);
    }
}
