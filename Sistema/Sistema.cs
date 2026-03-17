namespace TiendaMascotas.SistemaCore;

using TiendaMascotas.Servicios;
using TiendaMascotas.Sistema.Historial;
using TiendaMascotas.Tienda;

/// <summary>
/// Sistema coordina la Tienda y el Historial, implementando el patrón Memento
/// para guardar y restaurar estados de servicios.
/// </summary>
public class Sistema
{
    private readonly Tienda _tienda;
    private readonly HistorialServicio _historial = new();
    private ServicioBase? _ultimoServicio;

    public Tienda Tienda => _tienda;
    public HistorialServicio Historial => _historial;

    public Sistema(Tienda tienda)
    {
        _tienda = tienda;
    }

    public void RegistrarUltimoServicio(ServicioBase servicio)
    {
        _ultimoServicio = servicio;
    }

    public void GuardarEstado()
    {
        if (_ultimoServicio is null)
        {
            Console.WriteLine("[Sistema] No hay servicio activo para guardar.");
            return;
        }
        var memento = new ServicioMemento(
            _ultimoServicio.Estado.GetNombre(),
            _ultimoServicio.Nombre,
            _ultimoServicio.GetCosto()
        );
        _historial.Guardar(memento);
    }

    public void RestaurarEstado()
    {
        var memento = _historial.Restaurar();
        if (memento is not null)
            Console.WriteLine($"[Sistema] Estado restaurado a: {memento.Estado}");
    }
}
