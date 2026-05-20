using CarSharing.Models;

namespace CarSharing.Observer;

public interface ICarObserver
{
    void Update(Car car, string eventType);
}
