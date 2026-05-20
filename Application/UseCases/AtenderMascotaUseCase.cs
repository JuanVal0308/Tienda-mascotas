namespace TiendaMascotas.Application.UseCases;

using TiendaMascotas.Business.Mascotas;
using TiendaMascotas.Business.Patrones.Builder;
using TiendaMascotas.Business.Servicios;

/// <summary>
/// Use Case: atender una mascota con servicio veterinario.
/// Orquesta Builder + State sin contener lógica de negocio propia.
/// </summary>
public class AtenderMascotaUseCase
{
    private readonly IServicioBuilder _builder;

    public AtenderMascotaUseCase(IServicioBuilder builder)
        => _builder = builder;

    public ServicioBase Ejecutar(IMascota mascota, double precio = 50.00)
    {
        _builder.SetMascota(mascota);
        _builder.SetPrecio(precio);
        var servicio = _builder.Build();

        Console.WriteLine($"[AtenderMascotaUseCase] Iniciando atención para {mascota.GetNombre()}");
        Console.WriteLine($"  Estado: {servicio.Estado.GetNombre()}");
        servicio.EjecutarServicio();
        Console.WriteLine($"  Estado: {servicio.Estado.GetNombre()}");
        servicio.EjecutarServicio();
        Console.WriteLine($"  Estado: {servicio.Estado.GetNombre()}");
        return servicio;
    }
}
