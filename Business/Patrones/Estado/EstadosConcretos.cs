namespace TiendaMascotas.Business.Patrones.Estado;

using TiendaMascotas.Business.Servicios;

public class EstadoPendiente : IEstadoServicio
{
    public string GetNombre() => "Pendiente";
    public void Avanzar(IServicio servicio) =>
        Console.WriteLine("[Estado] Servicio pasa de Pendiente → En Proceso.");
}

public class EstadoEnProceso : IEstadoServicio
{
    public string GetNombre() => "En Proceso";
    public void Avanzar(IServicio servicio) =>
        Console.WriteLine("[Estado] Servicio pasa de En Proceso → Finalizado.");
}

public class EstadoFinalizado : IEstadoServicio
{
    public string GetNombre() => "Finalizado";
    public void Avanzar(IServicio servicio) =>
        Console.WriteLine("[Estado] El servicio ya está Finalizado. No hay más transiciones.");
}
