namespace TiendaMascotas.Presentation.DTOs;

/// <summary>DTO de entrada para realizar una venta. Valida en el boundary.</summary>
public class RealizarVentaDto
{
    public Guid ClienteId { get; set; }
    public string NombreServicio { get; set; } = string.Empty;
    public string MetodoPago { get; set; } = string.Empty;

    public void Validar()
    {
        if (ClienteId == Guid.Empty)
            throw new ArgumentException("[DTO] El ClienteId es obligatorio.");
        if (string.IsNullOrWhiteSpace(NombreServicio))
            throw new ArgumentException("[DTO] El nombre del servicio es obligatorio.");
        if (string.IsNullOrWhiteSpace(MetodoPago))
            throw new ArgumentException("[DTO] El método de pago es obligatorio.");
    }
}

/// <summary>DTO de salida para la factura de un cliente.</summary>
public class FacturaResponseDto
{
    public string NombreCliente { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public List<string> Servicios { get; set; } = new();
    public double Total { get; set; }
    public List<string> Pagos { get; set; } = new();
}
