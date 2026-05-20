namespace TiendaMascotas.Business.Pagos;

public class PagoTransferencia : IMetodoPago
{
    private double total;
    private string numeroCuenta;

    public PagoTransferencia(double total, string numeroCuenta)
    {
        this.total = total;
        this.numeroCuenta = numeroCuenta;
    }

    public bool Procesar(double total)
    {
        Console.WriteLine($"[Pago] Procesando transferencia a cuenta {numeroCuenta} — Total: ${total:F2}");
        return true;
    }
}
