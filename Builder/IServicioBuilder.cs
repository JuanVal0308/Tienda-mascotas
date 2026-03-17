namespace TiendaMascotas.Builder;

using TiendaMascotas.Mascotas;
using TiendaMascotas.Servicios;

public interface IServicioBuilder
{
    void Reset();
    void SetMascota(IMascota m);
    void SetPrecio(double p);
    ServicioBase Build();
}
