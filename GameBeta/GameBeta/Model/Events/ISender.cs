namespace GameBeta.Model.Events;

public interface ISender
{
    void Subscribe(IObserver observer);
    void Unsubscribe(IObserver observer);
    void Notify();
}