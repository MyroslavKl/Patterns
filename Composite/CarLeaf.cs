using CarSharing.Models;

namespace CarSharing.Composite;

public class CarLeaf : IFleetComponent
{
    private readonly Car _car;

    public CarLeaf(Car car) => _car = car;

    public string Name => $"{_car.Brand} {_car.Model} [{_car.PlateNumber}]";

    public void Display(int depth = 0)
    {
        string indent = new(' ', depth * 3);
        string avail = _car.IsAvailable() ? "✓ available" : "✗ " + _car.Status;
        Console.WriteLine($"{indent}└─ [{_car.GetCarType()}] {Name} — {avail}");
    }

    public int GetTotalCars() => 1;
    public int GetAvailableCars() => _car.IsAvailable() ? 1 : 0;
}
