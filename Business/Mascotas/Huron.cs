namespace TiendaMascotas.Business.Mascotas;

public class Huron : IMascota
{
    private string nombre;
    private int edad;

    public Huron(string nombre, int edad)
    {
        this.nombre = nombre;
        this.edad = edad;
    }

    public string GetNombre() => nombre;
    public int GetEdad() => edad;
    public string GetTipo() => "Hurón";

    public override string ToString() => $"Hurón: {nombre}, {edad} años";
}
