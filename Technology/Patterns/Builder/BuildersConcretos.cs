namespace TiendaMascotas.Technology.Patterns.Builder;

using TiendaMascotas.Business.Mascotas;
using TiendaMascotas.Business.Patrones.Builder;
using TiendaMascotas.Business.Servicios;

public class BuilderServicioVeterinaria : IServicioBuilder
{
    private ServicioVeterinario _servicio = new();

    public void Reset() => _servicio = new ServicioVeterinario();

    public void SetMascota(IMascota m) => _servicio.Mascota = m;

    public void SetPrecio(double p)
    {
        if (p > 0)
        {
            _servicio.Costo = p;
            Console.WriteLine($"[Builder] Precio veterinaria configurado: ${p:F2}");
        }
    }

    public ServicioBase Build()
    {
        var resultado = _servicio;
        Reset();
        Console.WriteLine($"[Builder] ServicioVeterinario construido para {resultado.Mascota?.GetNombre() ?? "sin mascota"}");
        return resultado;
    }
}

public class BuilderServicioBano : IServicioBuilder
{
    private ServicioBano _servicio = new();

    public void Reset() => _servicio = new ServicioBano();

    public void SetMascota(IMascota m) => _servicio.Mascota = m;

    public void SetPrecio(double p)
    {
        if (p > 0)
            Console.WriteLine($"[Builder] Precio baño configurado: ${p:F2}");
    }

    public ServicioBase Build()
    {
        var resultado = _servicio;
        Reset();
        Console.WriteLine($"[Builder] ServicioBano construido para {resultado.Mascota?.GetNombre() ?? "sin mascota"}");
        return resultado;
    }
}
