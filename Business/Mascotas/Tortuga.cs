namespace TiendaMascotas.Business.Mascotas;

public class Tortuga : IMascota
{
    private string nombre;
    private int edad;

    public Tortuga(string nombre, int edad)
    {
        this.nombre = nombre;
        this.edad = edad;
    }

    public string GetNombre() => nombre;
    public int GetEdad() => edad;
    public string GetTipo() => "Tortuga";

    public override string ToString() => $"Tortuga: {nombre}, {edad} años";
}
