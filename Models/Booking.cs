using CarSharing.Strategies;
using CarSharing.Payments;

namespace CarSharing.Models;

public class Booking
{
    private static int _idSeed = 0;

    public int Id { get; private set; }
    public int UserId { get; private set; }
    public int CarId { get; private set; }
    public Payment? Payment { get; set; }
    public IPricingStrategy? PricingStrategy { get; private set; }
    public DateTime StartTime { get; private set; }
    public DateTime? EndTime { get; private set; }
    public string Status { get; private set; } = "pending";
    public double TotalCost { get; private set; }
    public double DistanceKm { get; private set; }

    public Booking(int userId, int carId)
    {
        // Thread-safe ID generation
        Id = Interlocked.Increment(ref _idSeed);
        UserId = userId;
        CarId = carId;
    }

    public void Start()
    {
        if (Status != "pending")
            throw new InvalidOperationException($"Cannot start a booking in '{Status}' state.");
        Status = "active";
        StartTime = DateTime.Now;
    }

    public void Finish(double distanceKm = 60)
    {
        if (Status != "active")
            throw new InvalidOperationException($"Cannot finish a booking in '{Status}' state.");
        Status = "finished";
        EndTime = DateTime.Now;
        DistanceKm = distanceKm;
        TotalCost = CalculateTotalCost();
    }

    public void Cancel()
    {
        if (Status == "finished" || Status == "cancelled")
            throw new InvalidOperationException($"Cannot cancel a booking in '{Status}' state.");
        Status = "cancelled";
    }

    public void SetStrategy(IPricingStrategy strategy) => PricingStrategy = strategy;

    public double CalculateTotalCost()
    {
        if (PricingStrategy == null || EndTime == null) return 0;
        // Minimum billable unit: 6 minutes (0.1 h) — realistic for car-sharing apps
        double hours = Math.Max((EndTime.Value - StartTime).TotalHours, 0.1);
        return PricingStrategy.CalculateCost(hours, DistanceKm);
    }

    public override string ToString() =>
        $"Booking#{Id} [User={UserId}, Car={CarId}, Status={Status}, Cost={TotalCost:F2} UAH]";
}
