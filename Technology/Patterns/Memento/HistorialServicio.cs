namespace TiendaMascotas.Technology.Patterns.Memento;

using TiendaMascotas.Business.Patrones.Memento;

/// <summary>
/// Caretaker en el patrón Memento: guarda y restaura snapshots del historial.
/// </summary>
public class HistorialServicio : IHistorialServicio
{
    private readonly List<ServicioMemento> _mementos = new();

    public void Guardar(ServicioMemento memento)
    {
        _mementos.Add(memento);
        Console.WriteLine($"[HistorialServicio] Estado guardado: {memento}");
    }

    public ServicioMemento? Restaurar()
    {
        if (_mementos.Count == 0)
        {
            Console.WriteLine("[HistorialServicio] No hay estados guardados.");
            return null;
        }
        var ultimo = _mementos[^1];
        _mementos.RemoveAt(_mementos.Count - 1);
        Console.WriteLine($"[HistorialServicio] Estado restaurado: {ultimo}");
        return ultimo;
    }

    public void MostrarHistorial()
    {
        Console.WriteLine("\n=== Historial de Servicios ===");
        if (_mementos.Count == 0)
        {
            Console.WriteLine("  (vacío)");
            return;
        }
        foreach (var m in _mementos)
            Console.WriteLine($"  {m}");
    }
}
