namespace GameBeta.Model.Events;

public class EventManager : ISender
{
    private List<IObserver> _observers = new List<IObserver>();
    
    public void Subscribe(IObserver observer) => _observers.Add(observer);
    public void Unsubscribe(IObserver observer) => _observers.Remove(observer);
    
    public void Notify()
    {
        foreach(var observer in _observers)
            observer.Update();
    }
}