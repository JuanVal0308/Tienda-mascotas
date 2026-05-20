namespace TiendaMascotas.Presentation.Controllers;

using TiendaMascotas.Application.UseCases;
using TiendaMascotas.Business.Aggregates;
using TiendaMascotas.Business.Mascotas;
using TiendaMascotas.Presentation.DTOs;

/// <summary>
/// Controller delgado: valida DTO, invoca AgendarCitaUseCase, retorna CitaResponseDto.
/// No contiene lógica de negocio.
/// </summary>
public class CitaController
{
    private readonly AgendarCitaUseCase _agendarUC;

    public CitaController(AgendarCitaUseCase agendarUC) => _agendarUC = agendarUC;

    public CitaResponseDto Agendar(
        AgendarCitaDto dto, ClienteAggregate cliente, IMascota mascota)
    {
        // Validación en el boundary
        dto.Validar();

        try
        {
            // Invocar Use Case (commit)
            var cita = _agendarUC.Ejecutar(cliente, mascota, dto.Fecha, dto.Motivo);

            // Mapeo explícito dominio → DTO de salida
            return new CitaResponseDto
            {
                Id            = cita.Id,
                NombreCliente = cita.NombreCliente,
                NombreMascota = cita.Mascota.GetNombre(),
                Fecha         = cita.Fecha.Valor,
                Motivo        = cita.Motivo.Valor
            };
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"[CitaController] ✘ Error (rollback): {ex.Message}");
            throw;
        }
    }
}
