namespace TiendaMascotas.Business.ValueObjects;

/// <summary>Value Object inmutable: precio monetario. Lanza excepción si negativo.</summary>
public sealed class Precio
{
    public double Valor { get; }

    public Precio(double valor)
    {
        if (valor < 0)
            throw new ArgumentException("El precio no puede ser negativo.", nameof(valor));
        Valor = valor;
    }

    public override string ToString() => $"${Valor:F2}";
    public override bool Equals(object? obj) => obj is Precio o && Valor == o.Valor;
    public override int GetHashCode() => Valor.GetHashCode();
}
