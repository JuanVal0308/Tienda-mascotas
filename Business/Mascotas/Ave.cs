namespace TiendaMascotas.Business.Mascotas;

public class Ave : IMascota
{
    private string nombre;
    private int edad;

    public Ave(string nombre, int edad)
    {
        this.nombre = nombre;
        this.edad = edad;
    }

    public string GetNombre() => nombre;
    public int GetEdad() => edad;
    public string GetTipo() => "Ave";

    public override string ToString() => $"Ave: {nombre}, {edad} años";
}
