namespace TiendaMascotas.Business.Entities;

public interface IGestorClientes
{
    Cliente RegistrarCliente(string nombre, string telefono);
}
