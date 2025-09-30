namespace PolarParcels.Domain.Pricing;

using PolarParcels.Domain;

public class BasePricingEngine
{
    private readonly IEnumerable<IPriceRule> _rules;

    public BasePricingEngine(IEnumerable<IPriceRule> rules)
    {
        _rules = rules;
    }

    public decimal Quote(Job job, Vehicle v, Weather w)
    {
        // TODO: Start from 0 or base fee and fold rules.
        // return _rules.Aggregate(start, (acc, r) => r.Apply(job, v, w, acc));
        return 0m; // placeholder
    }
}
