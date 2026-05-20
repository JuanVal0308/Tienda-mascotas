namespace TiendaMascotas.Application.Services;

using TiendaMascotas.Business.Mascotas;
using TiendaMascotas.Business.Patrones.Builder;
using TiendaMascotas.Business.Servicios;

/// <summary>
/// Application Service que coordina los patrones Builder y State para
/// construir y ejecutar servicios de baño.
/// </summary>
public class BanoService
{
    private readonly IServicioBuilder _builder;

    public BanoService(IServicioBuilder builder)
        => _builder = builder;

    /// <summary>Construye un servicio de baño usando el Builder y ejecuta los estados.</summary>
    public ServicioBase RealizarBano(IMascota mascota)
    {
        _builder.SetMascota(mascota);
        var servicio = _builder.Build();

        Console.WriteLine($"[BanoService] Iniciando baño para {mascota.GetNombre()}");

        Console.WriteLine($"  Estado: {servicio.Estado.GetNombre()}");
        servicio.EjecutarServicio();
        Console.WriteLine($"  Estado: {servicio.Estado.GetNombre()}");
        servicio.EjecutarServicio();
        Console.WriteLine($"  Estado: {servicio.Estado.GetNombre()}");

        Console.WriteLine($"[BanoService] Baño finalizado — ${servicio.GetCosto():F2}");
        return servicio;
    }
}
