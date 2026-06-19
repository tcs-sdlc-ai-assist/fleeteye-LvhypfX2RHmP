using FleetEye.Api.Models;

namespace FleetEye.Api.Dtos;

public record TripUpdateDto(
    Guid TripId,
    TripStatus Status,
    DateTime? Eta,
    DateTime UpdatedAt);
