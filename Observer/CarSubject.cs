using CarSharing.Models;

namespace CarSharing.Observer;

public class CarSubject : ICarSubject, IDisposable
{
    private readonly Car _car;
    private readonly List<ICarObserver> _observers = new();

    public CarSubject(Car car)
    {
        _car = car;
        _car.StatusChanged += OnCarStatusChanged;
    }

    public void AddObserver(ICarObserver o) => _observers.Add(o);

    public void RemoveObserver(ICarObserver o) => _observers.Remove(o);

    public void NotifyObservers(string eventType)
    {
        foreach (var o in _observers)
        {
            o.Update(_car, eventType);
        }
    }

    public void UpdateCarStatus(string status) => _car.SetStatus(status);

    private void OnCarStatusChanged(Car car, string newStatus)
        => NotifyObservers($"CAR_{newStatus.ToUpper()}");

    public void Dispose() => _car.StatusChanged -= OnCarStatusChanged;
}
