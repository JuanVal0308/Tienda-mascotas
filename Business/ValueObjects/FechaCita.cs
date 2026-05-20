namespace TiendaMascotas.Business.ValueObjects;

/// <summary>Value Object inmutable: fecha de una cita. Lanza excepción si es en el pasado.</summary>
public sealed class FechaCita
{
    public DateTime Valor { get; }

    public FechaCita(DateTime valor)
    {
        if (valor <= DateTime.Now)
            throw new ArgumentException("La fecha de la cita debe ser en el futuro.", nameof(valor));
        Valor = valor;
    }

    public override string ToString() => Valor.ToString("dd/MM/yyyy HH:mm");
    public override bool Equals(object? obj) => obj is FechaCita o && Valor == o.Valor;
    public override int GetHashCode() => Valor.GetHashCode();
}
