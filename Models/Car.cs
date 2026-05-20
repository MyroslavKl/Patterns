namespace CarSharing.Models;

public abstract class Car
{
    public int Id { get; set; }
    public string Brand { get; set; } = "";
    public string Model { get; set; } = "";
    public string PlateNumber { get; set; } = "";
    public double PricePerMin { get; set; }


    public string Status { get; private set; } = "available";

    public List<Booking> Bookings { get; } = new();

    public event Action<Car, string>? StatusChanged;

    protected Car(int id, string brand, string model, string plateNumber, double pricePerMin)
    {
        Id = id; Brand = brand; Model = model;
        PlateNumber = plateNumber; PricePerMin = pricePerMin;
    }

    public bool IsAvailable() => Status == "available";

    public abstract string GetCarType();

    public void SetStatus(string newStatus)
    {
        if (Status == newStatus) return;
        Status = newStatus;
        StatusChanged?.Invoke(this, newStatus);
    }

    public override string ToString() =>
        $"{Brand} {Model} [{PlateNumber}] ({GetCarType()}) — {Status}";
}
