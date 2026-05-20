namespace CarSharing.Models;

public class PremiumCar : Car
{
    public int LuxuryLevel { get; set; }
    public bool HasDriver { get; set; }

    public PremiumCar(int id, string brand, string model, string plateNumber, double pricePerMin,
                      int luxuryLevel = 3, bool hasDriver = false)
        : base(id, brand, model, plateNumber, pricePerMin)
    {
        LuxuryLevel = luxuryLevel;
        HasDriver = hasDriver;
    }

    public override string GetCarType() => "Premium";
}
