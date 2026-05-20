namespace TiendaMascotas.Business.Aggregates;

using TiendaMascotas.Business.Events;
using TiendaMascotas.Business.Mascotas;
using TiendaMascotas.Business.ValueObjects;

/// <summary>
/// Aggregate Root: Cita.
/// Encapsula lógica de agendamiento con Value Objects y emite eventos.
/// </summary>
public class CitaAggregate : AggregateRoot
{
    public Guid ClienteId { get; private set; }
    public string NombreCliente { get; private set; } = string.Empty;
    public IMascota Mascota { get; private set; } = null!;
    public FechaCita Fecha { get; private set; } = null!;
    public Motivo Motivo { get; private set; } = null!;

    private CitaAggregate() { } // para ORM

    /// <summary>Factory method: única forma de crear una cita válida.</summary>
    public static CitaAggregate Agendar(
        ClienteAggregate cliente, IMascota mascota, DateTime fecha, string motivo)
    {
        if (cliente is null) throw new ArgumentNullException(nameof(cliente));
        if (mascota is null) throw new ArgumentNullException(nameof(mascota));

        var cita = new CitaAggregate
        {
            ClienteId     = cliente.Id,
            NombreCliente = cliente.Nombre.Valor,
            Mascota       = mascota,
            Fecha         = new FechaCita(fecha),
            Motivo        = new Motivo(motivo)
        };
        cita.RaiseDomainEvent(new CitaAgendadaEvent(cita.Id, cliente.Nombre.Valor, fecha));
        Console.WriteLine($"[CitaAggregate] Cita agendada — {cliente.Nombre} | " +
                          $"{mascota.GetNombre()} | {cita.Fecha} | {cita.Motivo}");
        return cita;
    }

    public override string ToString() =>
        $"Cita [{Id}] — {NombreCliente} | {Mascota.GetNombre()} | {Fecha} | {Motivo}";

    /// <summary>Reconstituye el agregado desde persistencia (sin emitir eventos).</summary>
    public static CitaAggregate Reconstituir(
        Guid id, Guid clienteId, string nombreCliente,
        string nombreMascota, string tipoMascota,
        DateTime fecha, string motivo)
    {
        return new CitaAggregate
        {
            Id            = id,
            ClienteId     = clienteId,
            NombreCliente = nombreCliente,
            Mascota       = new MascotaStub(nombreMascota, tipoMascota),
            Fecha         = new FechaCita(fecha),
            Motivo        = new Motivo(motivo)
        };
    }

    // Stub interno para reconstruir desde registro sin entidad completa
    private class MascotaStub : IMascota
    {
        private readonly string _nombre;
        private readonly string _tipo;
        public MascotaStub(string nombre, string tipo) { _nombre = nombre; _tipo = tipo; }
        public string GetNombre() => _nombre;
        public int GetEdad() => 0;
        public string GetTipo() => _tipo;
    }
}
