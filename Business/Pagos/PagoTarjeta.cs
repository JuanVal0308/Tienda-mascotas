namespace TiendaMascotas.Business.Pagos;

public class PagoTarjeta : IMetodoPago
{
    private double total;
    private string nombreTarjeta;
    private string numeroTarjeta;

    public PagoTarjeta(double total, string nombreTarjeta, string numeroTarjeta)
    {
        this.total = total;
        this.nombreTarjeta = nombreTarjeta;
        this.numeroTarjeta = numeroTarjeta;
    }

    public bool Procesar(double total)
    {
        Console.WriteLine($"[Pago] Procesando tarjeta de '{nombreTarjeta}' terminada en " +
                          $"{numeroTarjeta[^4..]} — Total: ${total:F2}");
        return true;
    }
}
