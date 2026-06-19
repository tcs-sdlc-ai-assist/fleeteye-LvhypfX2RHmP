using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FleetEye.Api.Dtos;
using FleetEye.Api.Services;

namespace FleetEye.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class VehiclesController(IVehicleService vehicleService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<VehicleResponse>>> GetVehicles([FromQuery] string? status = null)
    {
        try
        {
            var fleetId = GetFleetId();
            var vehicles = await vehicleService.GetVehiclesAsync(fleetId, status);
            return Ok(vehicles);
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized(new ErrorResponse(401, "Missing or invalid fleet claim."));
        }
        catch (Exception)
        {
            return StatusCode(500, new ErrorResponse(500, "An unexpected error occurred while retrieving vehicles."));
        }
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<VehicleResponse>> GetVehicleById(Guid id)
    {
        try
        {
            var fleetId = GetFleetId();
            var vehicle = await vehicleService.GetVehicleByIdAsync(id, fleetId);

            if (vehicle is null)
            {
                return NotFound(new ErrorResponse(404, $"Vehicle with id '{id}' not found."));
            }

            return Ok(vehicle);
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized(new ErrorResponse(401, "Missing or invalid fleet claim."));
        }
        catch (Exception)
        {
            return StatusCode(500, new ErrorResponse(500, "An unexpected error occurred while retrieving the vehicle."));
        }
    }

    private Guid GetFleetId() =>
        Guid.Parse(User.FindFirstValue("fleet_id") ?? throw new UnauthorizedAccessException());

    private Guid GetUserId() =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new UnauthorizedAccessException());
}
