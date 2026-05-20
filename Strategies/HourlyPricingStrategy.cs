namespace CarSharing.Strategies;

public class HourlyPricingStrategy : IPricingStrategy
{
    public double RatePerHour { get; }

    public HourlyPricingStrategy(double ratePerHour) => RatePerHour = ratePerHour;

    public double CalculateCost(double durationHours, double distanceKm)
        => Math.Round(durationHours * RatePerHour, 2);
}
