namespace TiendaMascotas.Business.ValueObjects;

/// <summary>Value Object inmutable: motivo de una cita. Lanza excepción si vacío.</summary>
public sealed class Motivo
{
    public string Valor { get; }

    public Motivo(string valor)
    {
        if (string.IsNullOrWhiteSpace(valor))
            throw new ArgumentException("El motivo no puede ser vacío.", nameof(valor));
        Valor = valor.Trim();
    }

    public override string ToString() => Valor;
    public override bool Equals(object? obj) => obj is Motivo o && Valor == o.Valor;
    public override int GetHashCode() => Valor.GetHashCode();
}
