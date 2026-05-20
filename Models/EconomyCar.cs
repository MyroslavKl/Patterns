namespace CarSharing.Models;

public class EconomyCar : Car
{
    public int MaxSpeed { get; set; }
    public int Seats { get; set; }

    public EconomyCar(int id, string brand, string model, string plateNumber, double pricePerMin,
                      int maxSpeed = 180, int seats = 5)
        : base(id, brand, model, plateNumber, pricePerMin)
    {
        MaxSpeed = maxSpeed;
        Seats = seats;
    }

    public override string GetCarType() => "Economy";
}
