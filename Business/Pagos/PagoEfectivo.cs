namespace TiendaMascotas.Business.Pagos;

public class PagoEfectivo : IMetodoPago
{
    private double total;

    public PagoEfectivo(double total)
    {
        this.total = total;
    }

    public bool Procesar(double total)
    {
        Console.WriteLine($"[Pago] Procesando pago en efectivo — Total: ${total:F2}");
        return true;
    }
}
