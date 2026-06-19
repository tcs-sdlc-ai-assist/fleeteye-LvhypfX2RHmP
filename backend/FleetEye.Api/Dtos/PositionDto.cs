using System.ComponentModel.DataAnnotations;

namespace FleetEye.Api.Dtos;

public record PositionCreateRequest(
    [Required] Guid VehicleId,
    [Range(-90, 90)] double Lat,
    [Range(-180, 180)] double Lng,
    [Range(0, double.MaxValue)] double Speed,
    [Range(0, 360)] double Heading,
    [Required] DateTime Ts);

public record PositionResponse(
    Guid Id,
    Guid VehicleId,
    double Lat,
    double Lng,
    double Speed,
    double Heading,
    DateTime Ts);
