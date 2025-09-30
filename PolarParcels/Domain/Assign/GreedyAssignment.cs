namespace PolarParcels.Domain.Assign;

using PolarParcels.Domain;

public class GreedyAssignment : IAssignmentStrategy
{
    public Assignment Decide(Job job, IEnumerable<Vehicle> vehicles, Weather weather)
    {
        // TODO: pick a simple heuristic (first that fits), return Assignment
        return new Assignment(job.Id, vehicleId: "TODO", driverId: "TODO");
    }
}
