using CarSharing.Models;

namespace CarSharing.Factories;

public class ElectricCarFactory : CarFactory
{
    public override Car CreateCar(string brand, string model, string plateNumber, double pricePerMin)
        => new ElectricCar(NextId(), brand, model, plateNumber, pricePerMin);
}
