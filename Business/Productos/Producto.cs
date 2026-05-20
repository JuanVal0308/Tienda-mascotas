namespace TiendaMascotas.Business.Productos;

public abstract class Producto
{
    public string Nombre { get; protected set; }
    public double Precio { get; protected set; }

    protected Producto(string nombre, double precio)
    {
        Nombre = nombre;
        Precio = precio;
    }

    public override string ToString() => $"[{GetType().Name}] {Nombre} — ${Precio:F2}";
}
