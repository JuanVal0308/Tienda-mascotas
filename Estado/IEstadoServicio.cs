namespace TiendaMascotas.Estado;

using TiendaMascotas.Servicios;

public interface IEstadoServicio
{
    void Avanzar(IServicio servicio);
    string GetNombre();
}
