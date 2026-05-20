namespace TiendaMascotas.Technology.Factories.Clientes;

using TiendaMascotas.Business.Entities;

public interface IFactoryCliente
{
    Cliente CrearCliente(string nombre, string telefono);
}
