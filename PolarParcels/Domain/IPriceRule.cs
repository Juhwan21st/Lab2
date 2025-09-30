namespace PolarParcels.Domain;

public interface IPriceRule
{
    // Apply a pricing contribution and return the new total.
    // Keep rules small and composable.
    decimal Apply(Job job, Vehicle vehicle, Weather weather, decimal current);
}
