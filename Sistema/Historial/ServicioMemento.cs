namespace TiendaMascotas.Sistema.Historial;

using TiendaMascotas.Servicios;

/// <summary>
/// Memento: almacena el estado de un servicio.
/// </summary>
public class ServicioMemento
{
    public string Estado { get; }
    public string NombreServicio { get; }
    public double Costo { get; }
    public DateTime FechaGuardado { get; }

    public ServicioMemento(string estado, string nombreServicio, double costo)
    {
        Estado = estado;
        NombreServicio = nombreServicio;
        Costo = costo;
        FechaGuardado = DateTime.Now;
    }

    public override string ToString() =>
        $"[Memento] {NombreServicio} | Estado: {Estado} | Costo: ${Costo:F2} | Guardado: {FechaGuardado:HH:mm:ss}";
}
