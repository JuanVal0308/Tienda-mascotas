namespace TiendaMascotas.Business.Patrones.Memento;

/// <summary>
/// Interfaz de dominio para el Caretaker del patrón Memento.
/// La implementación concreta vive en Technology.
/// </summary>
public interface IHistorialServicio
{
    void Guardar(ServicioMemento memento);
    ServicioMemento? Restaurar();
    void MostrarHistorial();
}
