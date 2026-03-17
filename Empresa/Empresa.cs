namespace TiendaMascotas.EmpresaCore;

using TiendaMascotas.SistemaCore;

/// <summary>
/// Empresa es el punto de entrada del dominio. Contiene un Sistema.
/// </summary>
public class Empresa
{
    public string Nombre { get; }
    private readonly Sistema _sistema;

    public Sistema Sistema => _sistema;

    public Empresa(string nombre, Sistema sistema)
    {
        Nombre = nombre;
        _sistema = sistema;
    }

    public void IniciarSistema()
    {
        string sep = new string('=', 50);
        Console.WriteLine($"\n{sep}");
        Console.WriteLine($"  Empresa: {Nombre}");
        Console.WriteLine(sep);
        Console.WriteLine("[Empresa] Sistema iniciado correctamente.\n");
    }
}
