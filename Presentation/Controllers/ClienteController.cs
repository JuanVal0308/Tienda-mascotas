namespace TiendaMascotas.Presentation.Controllers;

using TiendaMascotas.Application.UseCases;
using TiendaMascotas.Business.Aggregates;
using TiendaMascotas.Technology.Cache;
using TiendaMascotas.Presentation.DTOs;

/// <summary>
/// Controller delgado: recibe DTOs, valida, invoca el Use Case y retorna DTO de salida.
/// No contiene lógica de negocio. Maneja consistencia (commit/rollback simulado).
/// </summary>
public class ClienteController
{
    private readonly RegistrarClienteUseCase _registrarUC;
    private readonly ICacheService _cache;

    public ClienteController(RegistrarClienteUseCase registrarUC, ICacheService cache)
    {
        _registrarUC = registrarUC;
        _cache       = cache;
    }

    public ClienteResponseDto Registrar(RegistrarClienteDto dto)
    {
        // Validación en el boundary (punto de recepción)
        dto.Validar();

        // Verificar caché
        var cacheKey = $"cliente:{dto.Nombre}:{dto.Telefono}";
        var cached = _cache.Get<ClienteResponseDto>(cacheKey);
        if (cached is not null)
        {
            Console.WriteLine($"[ClienteController] Retornando desde caché.");
            return cached;
        }

        try
        {
            // Invocar Use Case (commit)
            var cliente = _registrarUC.Ejecutar(dto.Nombre, dto.Telefono);

            // Mapeo explícito de dominio → DTO de salida
            var response = MapToDto(cliente);
            _cache.Set(cacheKey, response, TimeSpan.FromMinutes(5));
            return response;
        }
        catch (ArgumentException ex)
        {
            // Rollback: loguear y re-lanzar
            Console.WriteLine($"[ClienteController] ✘ Error (rollback): {ex.Message}");
            throw;
        }
    }

    private static ClienteResponseDto MapToDto(ClienteAggregate c) => new()
    {
        Id       = c.Id,
        Nombre   = c.Nombre.Valor,
        Telefono = c.Telefono.Valor,
        Mascotas = c.Mascotas.Select(m => m.ToString()!).ToList()
    };
}
