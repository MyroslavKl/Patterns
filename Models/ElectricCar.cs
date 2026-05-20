namespace CarSharing.Models;

public class ElectricCar : Car
{
    public int BatteryRange { get; set; }
    public double ChargeLevel { get; set; }

    public ElectricCar(int id, string brand, string model, string plateNumber, double pricePerMin,
                       int batteryRange = 400, double chargeLevel = 100.0)
        : base(id, brand, model, plateNumber, pricePerMin)
    {
        BatteryRange = batteryRange;
        ChargeLevel = chargeLevel;
    }

    public override string GetCarType() => "Electric";
}
