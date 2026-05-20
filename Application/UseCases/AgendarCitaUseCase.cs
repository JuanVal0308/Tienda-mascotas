namespace TiendaMascotas.Application.UseCases;

using TiendaMascotas.Business.Aggregates;
using TiendaMascotas.Business.Mascotas;
using TiendaMascotas.Business.Repositories;

/// <summary>
/// Use Case: agendar una cita para un cliente con su mascota.
/// Una sola acción de negocio: crear CitaAggregate y persistir.
/// </summary>
public class AgendarCitaUseCase
{
    private readonly ICitaRepository _citaRepo;

    public AgendarCitaUseCase(ICitaRepository citaRepo)
        => _citaRepo = citaRepo;

    public CitaAggregate Ejecutar(
        ClienteAggregate cliente, IMascota mascota, DateTime fecha, string motivo)
    {
        var cita = CitaAggregate.Agendar(cliente, mascota, fecha, motivo);
        _citaRepo.Guardar(cita);
        return cita;
    }
}
