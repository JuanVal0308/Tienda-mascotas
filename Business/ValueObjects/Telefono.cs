namespace TiendaMascotas.Business.ValueObjects;

/// <summary>Value Object inmutable: teléfono de contacto. Lanza excepción si inválido.</summary>
public sealed class Telefono
{
    public string Valor { get; }

    public Telefono(string valor)
    {
        if (string.IsNullOrWhiteSpace(valor))
            throw new ArgumentException("El teléfono no puede ser vacío.", nameof(valor));
        if (valor.Trim().Length < 7 || valor.Trim().Length > 20)
            throw new ArgumentException("El teléfono debe tener entre 7 y 20 caracteres.", nameof(valor));
        Valor = valor.Trim();
    }

    public override string ToString() => Valor;
    public override bool Equals(object? obj) => obj is Telefono o && Valor == o.Valor;
    public override int GetHashCode() => Valor.GetHashCode();
}
