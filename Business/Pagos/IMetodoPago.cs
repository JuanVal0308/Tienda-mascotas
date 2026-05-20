namespace TiendaMascotas.Business.Pagos;

public interface IMetodoPago
{
    bool Procesar(double total);
}
