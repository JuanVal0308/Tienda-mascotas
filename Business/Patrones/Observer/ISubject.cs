namespace TiendaMascotas.Business.Patrones.Observer;

public interface ISubject
{
    void Attach(IObserver o);
    void Detach(IObserver o);
    void Notify();
    void NotificarEvento(string evento);
}
