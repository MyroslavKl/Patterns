using CarSharing.Models;

namespace CarSharing.Factories;

public abstract class CarFactory
{
    private static int _idCounter = 0;
    protected static int NextId() => Interlocked.Increment(ref _idCounter);
    public abstract Car CreateCar(string brand, string model, string plateNumber, double pricePerMin);
    public Car RegisterCar(string brand, string model, string plateNumber, double pricePerMin)
    {
        var car = CreateCar(brand, model, plateNumber, pricePerMin);
        Console.WriteLine($"[CarFactory] Registered {car.GetCarType()}: {car}");
        return car;
    }
}
