using System.ComponentModel.DataAnnotations;
using FleetEye.Api.Models;

namespace FleetEye.Api.Dtos;

public record TripCreateRequest(
    [Required] string Origin,
    [Required] string Destination,
    [Required] Guid VehicleId,
    [Required] Guid DriverId);

public record TripStatusUpdateRequest(
    [Required] string Status);

public record TripResponse(
    Guid Id,
    Guid VehicleId,
    Guid DriverId,
    Guid FleetId,
    string Origin,
    string Destination,
    TripStatus Status,
    DateTime? Eta,
    DateTime? StartedAt,
    DateTime? CompletedAt,
    DateTime CreatedAt);
