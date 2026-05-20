namespace TiendaMascotas.Business.ValueObjects;

/// <summary>Value Object inmutable: nombre de un cliente. Lanza excepción si inválido.</summary>
public sealed class NombreCliente
{
    public string Valor { get; }

    public NombreCliente(string valor)
    {
        if (string.IsNullOrWhiteSpace(valor))
            throw new ArgumentException("El nombre del cliente no puede ser vacío.", nameof(valor));
        if (valor.Trim().Length > 100)
            throw new ArgumentException("El nombre no puede exceder 100 caracteres.", nameof(valor));
        Valor = valor.Trim();
    }

    public override string ToString() => Valor;
    public override bool Equals(object? obj) => obj is NombreCliente o && Valor == o.Valor;
    public override int GetHashCode() => Valor.GetHashCode();
}
