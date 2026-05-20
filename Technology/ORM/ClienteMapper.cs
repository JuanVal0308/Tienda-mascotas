namespace TiendaMascotas.Technology.ORM;

using TiendaMascotas.Business.Aggregates;
using TiendaMascotas.Business.ValueObjects;

/// <summary>
/// Mapper ORM: convierte entre ClienteAggregate (dominio) y ClienteRecord (persistencia).
/// Solo existe en la capa de Infraestructura.
/// </summary>
public class ClienteMapper
{
    public ClienteRecord ToRecord(ClienteAggregate cliente) =>
        new(cliente.Id, cliente.Nombre.Valor, cliente.Telefono.Valor);

    public ClienteAggregate ToDomain(ClienteRecord record) =>
        ClienteAggregate.Crear(record.Nombre, record.Telefono);
}
