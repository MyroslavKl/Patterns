using CarSharing.Models;

namespace CarSharing.Factories;

public class EconomyCarFactory : CarFactory
{
    public override Car CreateCar(string brand, string model, string plateNumber, double pricePerMin)
        => new EconomyCar(NextId(), brand, model, plateNumber, pricePerMin);
}
