using System.ComponentModel.DataAnnotations;

namespace FleetEye.Api.Dtos;

public record GeofenceCreateRequest(
    [Required][StringLength(100)] string Name,
    [Required] string Polygon);

public record GeofenceResponse(
    Guid Id,
    string Name,
    string Polygon,
    Guid FleetId,
    DateTime CreatedAt);
