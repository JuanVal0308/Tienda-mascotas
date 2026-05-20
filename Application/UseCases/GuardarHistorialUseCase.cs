namespace TiendaMascotas.Application.UseCases;

using TiendaMascotas.Business.Patrones.Memento;
using TiendaMascotas.Business.Servicios;

/// <summary>
/// Use Case: guardar el estado actual de un servicio en el historial (Memento).
/// Una sola acción: crear snapshot y persistirlo.
/// </summary>
public class GuardarHistorialUseCase
{
    private readonly IHistorialServicio _historial;

    public GuardarHistorialUseCase(IHistorialServicio historial)
        => _historial = historial;

    public void Ejecutar(ServicioBase servicio)
    {
        var memento = new ServicioMemento(
            servicio.Estado.GetNombre(),
            servicio.Nombre,
            servicio.GetCosto());
        _historial.Guardar(memento);
        Console.WriteLine($"[GuardarHistorialUseCase] Historial guardado: {memento}");
    }

    public void MostrarHistorial() => _historial.MostrarHistorial();
}
