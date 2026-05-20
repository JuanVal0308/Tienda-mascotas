namespace TiendaMascotas.Business.Entities;

using TiendaMascotas.Business.Mascotas;
using TiendaMascotas.Business.Patrones.Observer;
using TiendaMascotas.Business.Servicios;

/// <summary>
/// Cliente implementa IObserver para recibir notificaciones del GestorServicios.
/// </summary>
public class Cliente : IObserver
{
    public string Nombre { get; }
    public string Telefono { get; }
    public List<IMascota> Mascotas { get; } = new();

    public Cliente(string nombre, string telefono)
    {
        Nombre = nombre;
        Telefono = telefono;
    }

    public void AgregarMascota(IMascota m)
    {
        Mascotas.Add(m);
        Console.WriteLine($"[Cliente] {Nombre} agregó mascota: {m}");
    }

    public void SolicitarServicio(IServicio servicio)
    {
        Console.WriteLine($"[Cliente] {Nombre} solicitó: {servicio.GetType().Name}");
        servicio.EjecutarServicio();
    }

    public void Update(string evento)
    {
        Console.WriteLine($"[Observer] Notificación a '{Nombre}': {evento}");
    }

    public override string ToString() => $"Cliente: {Nombre} (Tel: {Telefono})";
}
