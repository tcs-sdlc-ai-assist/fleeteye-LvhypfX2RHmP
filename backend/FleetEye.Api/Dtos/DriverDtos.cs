namespace FleetEye.Api.Dtos;

public record DriverResponse(
    Guid Id,
    string Name,
    string Phone,
    string License,
    Guid? CurrentVehicleId,
    Guid FleetId);

public record DriverTripsResponse(
    Guid DriverId,
    IEnumerable<TripResponse> Trips);
