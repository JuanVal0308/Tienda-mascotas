namespace TiendaMascotas.Application.UseCases;

using TiendaMascotas.Business.Aggregates;
using TiendaMascotas.Business.Repositories;

/// <summary>
/// Use Case: registrar un nuevo cliente.
/// Una sola acción de negocio: validar, crear agregado y persistir.
/// </summary>
public class RegistrarClienteUseCase
{
    private readonly IClienteRepository _clienteRepo;

    public RegistrarClienteUseCase(IClienteRepository clienteRepo)
        => _clienteRepo = clienteRepo;

    public ClienteAggregate Ejecutar(string nombre, string telefono)
    {
        // Validación delegada a los Value Objects (lanza excepción si inválido)
        var cliente = ClienteAggregate.Crear(nombre, telefono);
        _clienteRepo.Guardar(cliente);
        return cliente;
    }
}
