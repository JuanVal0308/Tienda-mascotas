namespace TiendaMascotas.Technology.Patterns.Estado;

using TiendaMascotas.Business.Patrones.Estado;
using TiendaMascotas.Business.Servicios;

public class EstadoFinalizado : IEstadoServicio
{
    public string GetNombre() => "Finalizado";

    public void Avanzar(IServicio servicio)
    {
        Console.WriteLine("[Estado] El servicio ya está Finalizado. No hay más transiciones.");
    }
}
