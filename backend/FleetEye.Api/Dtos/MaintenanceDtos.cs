using System.ComponentModel.DataAnnotations;

namespace FleetEye.Api.Dtos;

public record MaintenancePlanCreateRequest(
    [Required] Guid VehicleId,
    [Range(1, int.MaxValue)] int IntervalKm,
    [Range(1, int.MaxValue)] int IntervalDays,
    DateTime? LastServiceDate);

public record MaintenancePlanResponse(
    Guid Id,
    Guid VehicleId,
    int IntervalKm,
    int IntervalDays,
    DateTime? LastServiceDate,
    DateTime CreatedAt);
