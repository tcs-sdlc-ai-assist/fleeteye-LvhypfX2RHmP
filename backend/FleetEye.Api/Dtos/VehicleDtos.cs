using FleetEye.Api.Models;

namespace FleetEye.Api.Dtos;

public record VehicleResponse(
    Guid Id,
    string Plate,
    string Type,
    double Odometer,
    VehicleStatus Status,
    Guid FleetId,
    DateTime CreatedAt);
