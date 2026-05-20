namespace TiendaMascotas.Business.Entities;

using TiendaMascotas.Business.Productos;
using TiendaMascotas.Business.Servicios;

public class Tienda
{
    private readonly IGestorClientes _gestorClientes;
    private readonly IGestorServicios _gestorServicios;
    private readonly List<Producto> _productos = new();

    public IGestorClientes GestorClientes => _gestorClientes;
    public IGestorServicios GestorServicios => _gestorServicios;
    public IReadOnlyList<Producto> Productos => _productos.AsReadOnly();

    public Tienda(IGestorClientes gestorClientes, IGestorServicios gestorServicios)
    {
        _gestorClientes = gestorClientes;
        _gestorServicios = gestorServicios;
    }

    public Cliente RegistrarCliente(string nombre, string telefono)
    {
        var cliente = _gestorClientes.RegistrarCliente(nombre, telefono);
        // Suscribir automáticamente al cliente al gestor de servicios (Observer)
        _gestorServicios.Attach(cliente);
        return cliente;
    }

    public void SolicitarServicio(IServicio servicio)
    {
        _gestorServicios.CrearServicio(servicio);
    }

    public void AgregarProducto(Producto producto)
    {
        _productos.Add(producto);
        Console.WriteLine($"[Tienda] Producto agregado: {producto}");
    }

    public void MostrarProductos()
    {
        Console.WriteLine("\n=== Catálogo de Productos ===");
        if (_productos.Count == 0)
        {
            Console.WriteLine("  (no hay productos)");
            return;
        }
        foreach (var p in _productos)
            Console.WriteLine($"  {p}");
    }
}
