namespace TiendaMascotas.Technology.ORM;

/// <summary>
/// Registros planos (simula filas de tabla) — solo en infraestructura.
/// El dominio nunca los ve.
/// </summary>
public record ClienteRecord(Guid Id, string Nombre, string Telefono);

public record CitaRecord(
    Guid Id, Guid ClienteId, string NombreCliente,
    string NombreMascota, string TipoMascota,
    DateTime Fecha, string Motivo);

public record VentaRecord(
    Guid Id, Guid ClienteId, string NombreCliente,
    string NombreServicio, double Total,
    string MetodoPago, bool PagoExitoso, DateTime FechaVenta);
