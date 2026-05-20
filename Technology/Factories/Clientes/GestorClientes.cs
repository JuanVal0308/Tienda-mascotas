namespace TiendaMascotas.Technology.Factories.Clientes;

using TiendaMascotas.Business.Entities;

public class GestorClientes : IGestorClientes
{
    private readonly IFactoryCliente _factory;
    private readonly List<Cliente> _clientes = new();

    public GestorClientes(IFactoryCliente factory)
    {
        _factory = factory;
    }

    public Cliente RegistrarCliente(string nombre, string telefono)
    {
        var cliente = _factory.CrearCliente(nombre, telefono);
        _clientes.Add(cliente);
        Console.WriteLine($"[GestorClientes] Cliente registrado: {cliente}");
        return cliente;
    }

    public IReadOnlyList<Cliente> GetClientes() => _clientes.AsReadOnly();
}
