namespace TiendaMascotas.Application.Services;

using TiendaMascotas.Business.Patrones.Memento;
using TiendaMascotas.Business.Servicios;

/// <summary>
/// Application Service que coordina el patrón Memento para guardar
/// y recuperar el historial de estados de servicios.
/// </summary>
public class HistorialService
{
    private readonly IHistorialServicio _historial;

    public HistorialService(IHistorialServicio historial)
    {
        _historial = historial;
    }

    /// <summary>Crea un memento del estado actual del servicio y lo persiste en el historial.</summary>
    public void GuardarEstadoServicio(ServicioBase servicio)
    {
        var memento = new ServicioMemento(
            servicio.Estado.GetNombre(),
            servicio.Nombre,
            servicio.GetCosto()
        );
        _historial.Guardar(memento);
        Console.WriteLine($"[HistorialService] Estado guardado: {memento}");
    }

    /// <summary>Muestra todos los estados guardados en el historial.</summary>
    public void MostrarHistorial() => _historial.MostrarHistorial();
}
