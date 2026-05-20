namespace TiendaMascotas.Technology.Factories.Clientes;

using TiendaMascotas.Business.Entities;

public class FactoryClienteImpl : IFactoryCliente
{
    public Cliente CrearCliente(string nombre, string telefono)
    {
        Console.WriteLine($"[Factory] Creando cliente: {nombre}");
        return new Cliente(nombre, telefono);
    }
}
