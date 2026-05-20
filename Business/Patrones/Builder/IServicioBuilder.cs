namespace TiendaMascotas.Business.Patrones.Builder;

using TiendaMascotas.Business.Mascotas;
using TiendaMascotas.Business.Servicios;

public interface IServicioBuilder
{
    void Reset();
    void SetMascota(IMascota m);
    void SetPrecio(double p);
    ServicioBase Build();
}
