using System.ComponentModel.DataAnnotations;

namespace FleetEye.Api.Dtos;

public record AccessCheckRequest(
    [Required] Guid UserId,
    [Required] string Role,
    [Required] string Resource,
    [Required] string Action);

public record AccessCheckResponse(
    bool Allowed,
    string Reason);
