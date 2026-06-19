using System.ComponentModel.DataAnnotations;

namespace FleetEye.Api.Dtos;

public record LoginRequest(
    [Required][EmailAddress] string Email,
    [Required] string Password);
