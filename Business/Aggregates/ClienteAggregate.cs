namespace TiendaMascotas.Business.Aggregates;

using TiendaMascotas.Business.Events;
using TiendaMascotas.Business.Mascotas;
using TiendaMascotas.Business.Patrones.Observer;
using TiendaMascotas.Business.Servicios;
using TiendaMascotas.Business.ValueObjects;

/// <summary>
/// Aggregate Root: Cliente.
/// Único punto de acceso para operaciones sobre el cliente y sus mascotas.
/// Emite Domain Events al ser creado.
/// </summary>
public class ClienteAggregate : AggregateRoot, IObserver
{
    public NombreCliente Nombre { get; private set; } = null!;
    public Telefono Telefono { get; private set; } = null!;

    private readonly List<IMascota> _mascotas = new();
    public IReadOnlyList<IMascota> Mascotas => _mascotas.AsReadOnly();

    private ClienteAggregate() { } // para ORM

    /// <summary>Factory method: único punto de creación del agregado.</summary>
    public static ClienteAggregate Crear(string nombre, string telefono)
    {
        var cliente = new ClienteAggregate
        {
            Nombre   = new NombreCliente(nombre),
            Telefono = new Telefono(telefono)
        };
        cliente.RaiseDomainEvent(new ClienteRegistradoEvent(cliente.Id, nombre, telefono));
        Console.WriteLine($"[ClienteAggregate] Creado: {cliente.Nombre} | Tel: {cliente.Telefono}");
        return cliente;
    }

    /// <summary>Agrega una mascota al cliente (solo a través del agregado raíz).</summary>
    public void AgregarMascota(IMascota mascota)
    {
        if (mascota is null) throw new ArgumentNullException(nameof(mascota));
        _mascotas.Add(mascota);
        Console.WriteLine($"[ClienteAggregate] {Nombre} agregó mascota: {mascota}");
    }

    /// <summary>Solicita un servicio (comportamiento rico de la entidad).</summary>
    public void SolicitarServicio(IServicio servicio)
    {
        if (servicio is null) throw new ArgumentNullException(nameof(servicio));
        Console.WriteLine($"[ClienteAggregate] {Nombre} solicitó: {servicio.GetType().Name}");
        servicio.EjecutarServicio();
    }

    // IObserver — recibe notificaciones del GestorServicios (patrón Observer)
    public void Update(string evento) =>
        Console.WriteLine($"[Observer] Notificación a '{Nombre}': {evento}");

    public override string ToString() => $"Cliente: {Nombre} (Tel: {Telefono})";
}
