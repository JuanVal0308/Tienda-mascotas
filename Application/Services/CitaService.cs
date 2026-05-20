namespace TiendaMascotas.Application.Services;

using TiendaMascotas.Business.Aggregates;
using TiendaMascotas.Business.Mascotas;
using TiendaMascotas.Business.Repositories;

/// <summary>
/// Application Service que gestiona el agendamiento de citas,
/// coordinando clientes, mascotas y el repositorio de citas.
/// </summary>
public class CitaService
{
    private readonly ICitaRepository _citaRepository;

    public CitaService(ICitaRepository citaRepository)
    {
        _citaRepository = citaRepository;
    }

    /// <summary>Agenda una cita para un cliente con su mascota y la persiste en el repositorio.</summary>
    public CitaAggregate AgendarCita(ClienteAggregate cliente, IMascota mascota, DateTime fecha, string motivo)
    {
        var cita = CitaAggregate.Agendar(cliente, mascota, fecha, motivo);
        _citaRepository.Guardar(cita);
        Console.WriteLine($"[CitaService] Cita agendada — Cliente: {cliente.Nombre} | " +
                          $"Mascota: {mascota.GetNombre()} | Fecha: {fecha:dd/MM/yyyy HH:mm} | " +
                          $"Motivo: {motivo}");
        return cita;
    }

    /// <summary>Lista todas las citas registradas en el sistema.</summary>
    public void ListarCitas()
    {
        var citas = _citaRepository.ObtenerTodas();
        Console.WriteLine($"\n[CitaService] Citas registradas ({citas.Count}):");
        if (citas.Count == 0) { Console.WriteLine("  (ninguna)"); return; }
        foreach (var c in citas)
            Console.WriteLine($"  • {c.NombreCliente} — {c.Mascota.GetNombre()} " +
                              $"| {c.Fecha.Valor:dd/MM/yyyy HH:mm} | {c.Motivo}");
    }
}
