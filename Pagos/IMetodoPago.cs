namespace TiendaMascotas.Pagos;

public interface IMetodoPago
{
    bool Procesar(double total);
}
