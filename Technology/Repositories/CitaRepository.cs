namespace TiendaMascotas.Technology.Repositories;

using TiendaMascotas.Business.Aggregates;
using TiendaMascotas.Business.Repositories;
using TiendaMascotas.Technology.ORM;

/// <summary>
/// Implementación en memoria del ICitaRepository.
/// No referencia tecnologías externas (SQL, NoSQL, APIs).
/// </summary>
public class CitaRepository : ICitaRepository
{
    private readonly List<CitaRecord> _store = new();
    private readonly CitaMapper _mapper = new();

    public void Guardar(CitaAggregate cita)
    {
        _store.RemoveAll(r => r.Id == cita.Id);
        _store.Add(_mapper.ToRecord(cita));
    }

    public IReadOnlyList<CitaAggregate> ObtenerPorCliente(Guid clienteId)
        => _store.Where(r => r.ClienteId == clienteId)
                 .Select(_mapper.ToDomain).ToList().AsReadOnly();

    public IReadOnlyList<CitaAggregate> ObtenerTodas()
        => _store.Select(_mapper.ToDomain).ToList().AsReadOnly();
}
