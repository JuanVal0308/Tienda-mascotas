namespace TiendaMascotas.Business.Productos;

public class Juguete : Producto
{
    public Juguete(string nombre, double precio) : base(nombre, precio) { }
}

public class Alimento : Producto
{
    public Alimento(string nombre, double precio) : base(nombre, precio) { }
}

public class Accesorio : Producto
{
    public Accesorio(string nombre, double precio) : base(nombre, precio) { }
}

public class Medicamento : Producto
{
    public Medicamento(string nombre, double precio) : base(nombre, precio) { }
}
