namespace TiendaMascotas.Estado;

using TiendaMascotas.Servicios;

public class EstadoFinalizado : IEstadoServicio
{
    public string GetNombre() => "Finalizado";

    public void Avanzar(IServicio servicio)
    {
        Console.WriteLine("[Estado] El servicio ya está Finalizado. No hay más transiciones.");
    }
}
