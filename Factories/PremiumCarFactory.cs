using CarSharing.Models;

namespace CarSharing.Factories;

public class PremiumCarFactory : CarFactory
{
    public override Car CreateCar(string brand, string model, string plateNumber, double pricePerMin)
        => new PremiumCar(NextId(), brand, model, plateNumber, pricePerMin);
}
