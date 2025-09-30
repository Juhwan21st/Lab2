namespace PolarParcels.Domain;

public interface IAssignmentStrategy
{
    // Decide on an assignment for a job given available vehicles and weather.
    Assignment Decide(Job job, IEnumerable<Vehicle> vehicles, Weather weather);
}
