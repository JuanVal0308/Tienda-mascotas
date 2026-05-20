namespace TiendaMascotas.Business.Patrones.Estado;

using TiendaMascotas.Business.Servicios;

public interface IEstadoServicio
{
    void Avanzar(IServicio servicio);
    string GetNombre();
}
