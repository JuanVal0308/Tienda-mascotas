namespace TiendaMascotas.Presentation.DTOs;

/// <summary>DTO de entrada para agendar una cita. Valida en el boundary.</summary>
public class AgendarCitaDto
{
    public Guid ClienteId { get; set; }
    public string NombreMascota { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
    public string Motivo { get; set; } = string.Empty;

    public void Validar()
    {
        if (ClienteId == Guid.Empty)
            throw new ArgumentException("[DTO] El ClienteId es obligatorio.");
        if (Fecha <= DateTime.Now)
            throw new ArgumentException("[DTO] La fecha debe ser en el futuro.");
        if (string.IsNullOrWhiteSpace(Motivo))
            throw new ArgumentException("[DTO] El motivo es obligatorio.");
    }
}

/// <summary>DTO de salida para una cita registrada.</summary>
public class CitaResponseDto
{
    public Guid Id { get; set; }
    public string NombreCliente { get; set; } = string.Empty;
    public string NombreMascota { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
    public string Motivo { get; set; } = string.Empty;
}
