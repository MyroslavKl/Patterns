namespace CarSharing.Strategies;

public class PerKmPricingStrategy : IPricingStrategy
{
    public double RatePerKm { get; }

    public PerKmPricingStrategy(double ratePerKm) => RatePerKm = ratePerKm;

    public double CalculateCost(double durationHours, double distanceKm)
        => Math.Round(distanceKm * RatePerKm, 2);
}
