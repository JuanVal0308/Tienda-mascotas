namespace TiendaMascotas.Business.Mascotas;

public class Perro : IMascota
{
    private string nombre;
    private int edad;

    public Perro(string nombre, int edad)
    {
        this.nombre = nombre;
        this.edad = edad;
    }

    public string GetNombre() => nombre;
    public int GetEdad() => edad;
    public string GetTipo() => "Perro";

    public override string ToString() => $"Perro: {nombre}, {edad} años";
}
