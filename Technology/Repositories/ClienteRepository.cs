namespace TiendaMascotas.Technology.Repositories;

using TiendaMascotas.Business.Aggregates;
using TiendaMascotas.Business.Repositories;
using TiendaMascotas.Technology.ORM;

/// <summary>
/// Implementación en memoria del IClienteRepository.
/// Usa ClienteMapper (ORM simulado) para persistir y recuperar agregados.
/// No referencia tecnologías externas (SQL, NoSQL, APIs).
/// </summary>
public class ClienteRepository : IClienteRepository
{
    private readonly List<ClienteRecord> _store = new();
    private readonly ClienteMapper _mapper = new();

    public void Guardar(ClienteAggregate cliente)
    {
        _store.RemoveAll(r => r.Id == cliente.Id);
        _store.Add(_mapper.ToRecord(cliente));
    }

    public ClienteAggregate? ObtenerPorId(Guid id)
    {
        var record = _store.FirstOrDefault(r => r.Id == id);
        return record is null ? null : _mapper.ToDomain(record);
    }

    public ClienteAggregate? ObtenerPorNombre(string nombre)
    {
        var record = _store.FirstOrDefault(r =>
            r.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase));
        return record is null ? null : _mapper.ToDomain(record);
    }

    public IReadOnlyList<ClienteAggregate> ObtenerTodos()
        => _store.Select(_mapper.ToDomain).ToList().AsReadOnly();
}
