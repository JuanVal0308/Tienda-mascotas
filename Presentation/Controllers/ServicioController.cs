namespace TiendaMascotas.Presentation.Controllers;

using TiendaMascotas.Application.UseCases;
using TiendaMascotas.Business.Aggregates;
using TiendaMascotas.Business.Mascotas;
using TiendaMascotas.Business.Servicios;

/// <summary>
/// Controller delgado: coordina atención veterinaria y baños.
/// Invoca los Use Cases correspondientes sin lógica de negocio propia.
/// </summary>
public class ServicioController
{
    private readonly AtenderMascotaUseCase _atenderUC;
    private readonly RealizarBanoUseCase _banoUC;
    private readonly GuardarHistorialUseCase _historialUC;

    public ServicioController(
        AtenderMascotaUseCase atenderUC,
        RealizarBanoUseCase banoUC,
        GuardarHistorialUseCase historialUC)
    {
        _atenderUC   = atenderUC;
        _banoUC      = banoUC;
        _historialUC = historialUC;
    }

    public ServicioBase AtenderMascota(IMascota mascota, double precio = 50.00)
    {
        var servicio = _atenderUC.Ejecutar(mascota, precio);
        _historialUC.Ejecutar(servicio);
        return servicio;
    }

    public ServicioBase RealizarBano(IMascota mascota)
    {
        var servicio = _banoUC.Ejecutar(mascota);
        _historialUC.Ejecutar(servicio);
        return servicio;
    }

    public void MostrarHistorial() => _historialUC.MostrarHistorial();
}
