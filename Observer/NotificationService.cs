using CarSharing.Models;

namespace CarSharing.Observer;

public class NotificationService : ICarObserver
{
    private readonly int _userId;
    private readonly string _deviceToken;
    private readonly List<string> _history = new();

    public NotificationService(int userId, string deviceToken)
    {
        _userId = userId;
        _deviceToken = deviceToken;
    }

    public void Update(Car car, string eventType)
    {
        string msg = $"[{eventType}] {car.Brand} {car.Model} ({car.PlateNumber}) is now {car.Status}";
        SendPush(msg);
    }

    public void SendPush(string message)
    {
        _history.Add(message);
        Console.WriteLine($"Push to {_deviceToken}] {message}");
    }
    public IReadOnlyList<string> GetHistory() => _history.AsReadOnly();
}
