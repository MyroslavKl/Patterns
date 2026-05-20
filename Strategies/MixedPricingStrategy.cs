namespace CarSharing.Strategies;

public class MixedPricingStrategy : IPricingStrategy
{
    public double RatePerHour { get; }
    public double RatePerKm { get; }

    public MixedPricingStrategy(double ratePerHour, double ratePerKm)
    {
        RatePerHour = ratePerHour;
        RatePerKm = ratePerKm;
    }

    public double CalculateCost(double durationHours, double distanceKm)
        => Math.Round(durationHours * RatePerHour + distanceKm * RatePerKm, 2);
}
