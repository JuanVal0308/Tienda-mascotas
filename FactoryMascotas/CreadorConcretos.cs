namespace TiendaMascotas.FactoryMascotas;

using TiendaMascotas.Mascotas;

public class CreadorPerro : CreadorMascota
{
    private string nombre;
    private int edad;

    public CreadorPerro(string nombre, int edad)
    {
        this.nombre = nombre;
        this.edad = edad;
    }

    public override IMascota CrearMascota() => new Perro(nombre, edad);
}

public class CreadorGato : CreadorMascota
{
    private string nombre;
    private int edad;

    public CreadorGato(string nombre, int edad)
    {
        this.nombre = nombre;
        this.edad = edad;
    }

    public override IMascota CrearMascota() => new Gato(nombre, edad);
}

public class CreadorAve : CreadorMascota
{
    private string nombre;
    private int edad;

    public CreadorAve(string nombre, int edad)
    {
        this.nombre = nombre;
        this.edad = edad;
    }

    public override IMascota CrearMascota() => new Ave(nombre, edad);
}

public class CreadorTortuga : CreadorMascota
{
    private string nombre;
    private int edad;

    public CreadorTortuga(string nombre, int edad)
    {
        this.nombre = nombre;
        this.edad = edad;
    }

    public override IMascota CrearMascota() => new Tortuga(nombre, edad);
}

public class CreadorHuron : CreadorMascota
{
    private string nombre;
    private int edad;

    public CreadorHuron(string nombre, int edad)
    {
        this.nombre = nombre;
        this.edad = edad;
    }

    public override IMascota CrearMascota() => new Huron(nombre, edad);
}
