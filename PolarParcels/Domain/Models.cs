namespace PolarParcels.Domain;

// Keep models small and immutable where reasonable.
public record Job(string Id, double DistanceKm, double Kg, string Priority, string Terrain);
public record Vehicle(string Id, string Type, double CapacityKg, double RangeKm);
public record Driver(string Id, string Name);
public record Weather(string Region, string Conditions, double TempC, double WindKph);

public record Assignment(string JobId, string VehicleId, string DriverId);
