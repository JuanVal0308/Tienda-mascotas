namespace TiendaMascotas.Presentation.DTOs;

/// <summary>DTO de entrada para registrar un cliente. Valida en el boundary.</summary>
public class RegistrarClienteDto
{
    public string Nombre { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;

    public void Validar()
    {
        if (string.IsNullOrWhiteSpace(Nombre))
            throw new ArgumentException("[DTO] El nombre es obligatorio.");
        if (string.IsNullOrWhiteSpace(Telefono))
            throw new ArgumentException("[DTO] El teléfono es obligatorio.");
    }
}

/// <summary>DTO de salida para información del cliente.</summary>
public class ClienteResponseDto
{
    public Guid Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public List<string> Mascotas { get; set; } = new();
}
