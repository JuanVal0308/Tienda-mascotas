namespace TiendaMascotas.Clientes;

public interface IFactoryCliente
{
    Cliente CrearCliente(string nombre, string telefono);
}
