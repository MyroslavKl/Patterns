namespace CarSharing.Strategies;

public interface IPricingStrategy
{
    double CalculateCost(double durationHours, double distanceKm);
}
