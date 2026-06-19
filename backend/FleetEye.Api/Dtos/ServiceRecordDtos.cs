using System.ComponentModel.DataAnnotations;

namespace FleetEye.Api.Dtos;

public record ServiceRecordCreateRequest(
    [Required] Guid VehicleId,
    [Required] DateTime ServiceDate,
    [Required][StringLength(500)] string Description,
    [Range(0, double.MaxValue)] double OdometerAtService);

public record ServiceRecordResponse(
    Guid Id,
    Guid VehicleId,
    DateTime ServiceDate,
    string Description,
    double OdometerAtService,
    DateTime CreatedAt);
