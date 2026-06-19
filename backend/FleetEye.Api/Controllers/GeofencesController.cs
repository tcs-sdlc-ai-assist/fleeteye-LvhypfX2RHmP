using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FleetEye.Api.Dtos;
using FleetEye.Api.Services;

namespace FleetEye.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class GeofencesController(IGeofenceService geofenceService) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<GeofenceResponse>> CreateGeofence([FromBody] GeofenceCreateRequest request)
    {
        try
        {
            var fleetId = GetFleetId();
            var geofence = await geofenceService.CreateGeofenceAsync(request, fleetId);
            return CreatedAtAction(nameof(GetGeofences), null, geofence);
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized(new ErrorResponse(401, "Missing or invalid fleet claim."));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ErrorResponse(400, ex.Message));
        }
        catch (Exception)
        {
            return StatusCode(500, new ErrorResponse(500, "An unexpected error occurred while creating the geofence."));
        }
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<GeofenceResponse>>> GetGeofences()
    {
        try
        {
            var fleetId = GetFleetId();
            var geofences = await geofenceService.GetGeofencesAsync(fleetId);
            return Ok(geofences);
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized(new ErrorResponse(401, "Missing or invalid fleet claim."));
        }
        catch (Exception)
        {
            return StatusCode(500, new ErrorResponse(500, "An unexpected error occurred while retrieving geofences."));
        }
    }

    private Guid GetFleetId() =>
        Guid.Parse(User.FindFirstValue("fleet_id") ?? throw new UnauthorizedAccessException());

    private Guid GetUserId() =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new UnauthorizedAccessException());
}
