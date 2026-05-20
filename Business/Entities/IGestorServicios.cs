namespace TiendaMascotas.Business.Entities;

using TiendaMascotas.Business.Patrones.Observer;
using TiendaMascotas.Business.Servicios;

public interface IGestorServicios
{
    void CrearServicio(IServicio servicio);
    void Attach(IObserver observer);
}
