namespace CarSharing.Observer;

public interface ICarSubject
{
    void AddObserver(ICarObserver observer);
    void RemoveObserver(ICarObserver observer);
    void NotifyObservers(string eventType);
}
