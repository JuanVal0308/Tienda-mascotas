namespace TiendaMascotas.Application.Services;

using TiendaMascotas.Business.Mascotas;
using TiendaMascotas.Business.Patrones.Builder;
using TiendaMascotas.Business.Servicios;

/// <summary>
/// Application Service que coordina los patrones Builder y State para
/// construir y ejecutar servicios veterinarios.
/// </summary>
public class VeterinarioService
{
    private readonly IServicioBuilder _builder;

    public VeterinarioService(IServicioBuilder builder)
        => _builder = builder;

    /// <summary>Construye un servicio veterinario usando el Builder y ejecuta los estados.</summary>
    public ServicioBase AtenderMascota(IMascota mascota, double precio = 50.00)
    {
        _builder.SetMascota(mascota);
        _builder.SetPrecio(precio);
        var servicio = _builder.Build();

        Console.WriteLine($"[VeterinarioService] Iniciando atención para {mascota.GetNombre()}");

        Console.WriteLine($"  Estado: {servicio.Estado.GetNombre()}");
        servicio.EjecutarServicio();
        Console.WriteLine($"  Estado: {servicio.Estado.GetNombre()}");
        servicio.EjecutarServicio();
        Console.WriteLine($"  Estado: {servicio.Estado.GetNombre()}");

        return servicio;
    }
}
