namespace TiendaMascotas.Technology.Patterns.Estado;

using TiendaMascotas.Business.Patrones.Estado;
using TiendaMascotas.Business.Servicios;

public class EstadoEnProceso : IEstadoServicio
{
    public string GetNombre() => "En Proceso";

    public void Avanzar(IServicio servicio)
    {
        Console.WriteLine("[Estado] Servicio pasa de En Proceso → Finalizado.");
    }
}
