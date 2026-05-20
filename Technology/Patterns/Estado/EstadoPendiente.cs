namespace TiendaMascotas.Technology.Patterns.Estado;

using TiendaMascotas.Business.Patrones.Estado;
using TiendaMascotas.Business.Servicios;

public class EstadoPendiente : IEstadoServicio
{
    public string GetNombre() => "Pendiente";

    public void Avanzar(IServicio servicio)
    {
        Console.WriteLine("[Estado] Servicio pasa de Pendiente → En Proceso.");
    }
}
