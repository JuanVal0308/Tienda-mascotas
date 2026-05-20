namespace TiendaMascotas.Technology.Repositories;

using TiendaMascotas.Business.Aggregates;
using TiendaMascotas.Business.Repositories;
using TiendaMascotas.Technology.ORM;

/// <summary>
/// Implementación en memoria del IVentaRepository.
/// No referencia tecnologías externas (SQL, NoSQL, APIs).
/// </summary>
public class VentaRepository : IVentaRepository
{
    private readonly List<VentaRecord> _store = new();
    private readonly VentaMapper _mapper = new();

    public void Guardar(VentaAggregate venta)
    {
        _store.RemoveAll(r => r.Id == venta.Id);
        _store.Add(_mapper.ToRecord(venta));
    }

    public IReadOnlyList<VentaAggregate> ObtenerPorCliente(Guid clienteId)
        => _store.Where(r => r.ClienteId == clienteId)
                 .Select(_mapper.ToDomain).ToList().AsReadOnly();

    public double TotalVentas()
        => _store.Where(r => r.PagoExitoso).Sum(r => r.Total);
}
