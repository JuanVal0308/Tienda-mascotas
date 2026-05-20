namespace TiendaMascotas.Business.Mascotas;

public class Gato : IMascota
{
    private string nombre;
    private int edad;

    public Gato(string nombre, int edad)
    {
        this.nombre = nombre;
        this.edad = edad;
    }

    public string GetNombre() => nombre;
    public int GetEdad() => edad;
    public string GetTipo() => "Gato";

    public override string ToString() => $"Gato: {nombre}, {edad} años";
}
