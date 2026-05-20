namespace TiendaMascotas.Technology.ORM;

using TiendaMascotas.Business.Aggregates;
using TiendaMascotas.Business.Mascotas;
using TiendaMascotas.Business.ValueObjects;

/// <summary>
/// Mapper ORM: convierte entre CitaAggregate (dominio) y CitaRecord (persistencia).
/// Solo existe en la capa de Infraestructura.
/// </summary>
public class CitaMapper
{
    public CitaRecord ToRecord(CitaAggregate cita) =>
        new(cita.Id, cita.ClienteId, cita.NombreCliente,
            cita.Mascota.GetNombre(), cita.Mascota.GetTipo(),
            cita.Fecha.Valor, cita.Motivo.Valor);

    public CitaAggregate ToDomain(CitaRecord r)
        => CitaAggregate.Reconstituir(
            r.Id, r.ClienteId, r.NombreCliente,
            r.NombreMascota, r.TipoMascota,
            r.Fecha, r.Motivo);
}
