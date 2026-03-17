namespace TiendaMascotas.Servicios;

using TiendaMascotas.Estado;
using TiendaMascotas.Mascotas;

/// <summary>
/// Clase base concreta para servicios con soporte de estado (patrón State).
/// </summary>
public class ServicioBase : IServicio
{
    public string Nombre { get; set; }
    public double Costo { get; set; }
    public IMascota? Mascota { get; set; }

    private IEstadoServicio _estado;

    public ServicioBase(string nombre, double costo)
    {
        Nombre = nombre;
        Costo = costo;
        _estado = new EstadoPendiente();
    }

    public IEstadoServicio Estado => _estado;

    public void SetEstado(IEstadoServicio nuevoEstado) => _estado = nuevoEstado;

    public virtual void EjecutarServicio()
    {
        Console.WriteLine($"[Servicio] Ejecutando: {Nombre}" +
                          (Mascota is not null ? $" para {Mascota.GetNombre()}" : ""));
        _estado.Avanzar(this);
        // Avance automático del estado
        if (_estado is EstadoPendiente)
            _estado = new EstadoEnProceso();
        else if (_estado is EstadoEnProceso)
            _estado = new EstadoFinalizado();
    }

    public virtual double GetCosto() => Costo;

    public override string ToString() => $"{Nombre} (${Costo:F2}) — Estado: {_estado.GetNombre()}";
}

public class ServicioVeterinario : ServicioBase
{
    public ServicioVeterinario() : base("Consulta Veterinaria", 50.00) { }
}

public class ServicioVacunacion : ServicioBase
{
    public ServicioVacunacion() : base("Vacunación", 35.00) { }
}

public class ServicioBano : ServicioBase
{
    public ServicioBano() : base("Baño", 20.00) { }
}

public class ServicioGuarderia : ServicioBase
{
    public ServicioGuarderia() : base("Guardería", 45.00) { }
}
