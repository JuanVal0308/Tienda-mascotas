namespace TiendaMascotas.Estado;

using TiendaMascotas.Servicios;

public class EstadoEnProceso : IEstadoServicio
{
    public string GetNombre() => "En Proceso";

    public void Avanzar(IServicio servicio)
    {
        Console.WriteLine("[Estado] Servicio pasa de En Proceso → Finalizado.");
    }
}
