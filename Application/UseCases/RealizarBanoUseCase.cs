namespace TiendaMascotas.Application.UseCases;

using TiendaMascotas.Business.Mascotas;
using TiendaMascotas.Business.Patrones.Builder;
using TiendaMascotas.Business.Servicios;

/// <summary>
/// Use Case: realizar un servicio de baño a una mascota.
/// Orquesta Builder + State sin contener lógica de negocio propia.
/// </summary>
public class RealizarBanoUseCase
{
    private readonly IServicioBuilder _builder;

    public RealizarBanoUseCase(IServicioBuilder builder)
        => _builder = builder;

    public ServicioBase Ejecutar(IMascota mascota)
    {
        _builder.SetMascota(mascota);
        var servicio = _builder.Build();

        Console.WriteLine($"[RealizarBanoUseCase] Iniciando baño para {mascota.GetNombre()}");
        Console.WriteLine($"  Estado: {servicio.Estado.GetNombre()}");
        servicio.EjecutarServicio();
        Console.WriteLine($"  Estado: {servicio.Estado.GetNombre()}");
        servicio.EjecutarServicio();
        Console.WriteLine($"  Estado: {servicio.Estado.GetNombre()}");
        Console.WriteLine($"[RealizarBanoUseCase] Baño finalizado — ${servicio.GetCosto():F2}");
        return servicio;
    }
}
