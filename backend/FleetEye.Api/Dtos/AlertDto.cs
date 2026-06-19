namespace FleetEye.Api.Dtos;

public record AlertDto(
    string Type,
    string Message,
    Guid VehicleId,
    DateTime Ts,
    string Severity);
