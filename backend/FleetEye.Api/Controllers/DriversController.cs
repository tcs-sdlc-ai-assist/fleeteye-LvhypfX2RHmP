using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FleetEye.Api.Dtos;
using FleetEye.Api.Services;

namespace FleetEye.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class DriversController(IDriverService driverService, ITripService tripService) : ControllerBase
{
    [HttpGet("{id:guid}/trips")]
    public async Task<ActionResult<IEnumerable<TripResponse>>> GetDriverTrips(Guid id)
    {
        try
        {
            var fleetId = GetFleetId();
            var trips = await driverService.GetDriverTripsAsync(id, fleetId);
            return Ok(trips);
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized(new ErrorResponse(401, "Missing or invalid fleet claim."));
        }
        catch (Exception)
        {
            return StatusCode(500, new ErrorResponse(500, "An unexpected error occurred while retrieving driver trips."));
        }
    }

    [HttpPatch("{id:guid}/trips/{tripId:guid}/status")]
    public async Task<ActionResult<TripResponse>> UpdateDriverTripStatus(
        Guid id,
        Guid tripId,
        [FromBody] TripStatusUpdateRequest request)
    {
        try
        {
            var fleetId = GetFleetId();
            var trip = await tripService.UpdateTripStatusAsync(tripId, request.Status, fleetId);

            if (trip is null)
            {
                return NotFound(new ErrorResponse(404, $"Trip with id '{tripId}' not found for driver '{id}'."));
            }

            return Ok(trip);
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
            return StatusCode(500, new ErrorResponse(500, "An unexpected error occurred while updating trip status."));
        }
    }

    private Guid GetFleetId() =>
        Guid.Parse(User.FindFirstValue("fleet_id") ?? throw new UnauthorizedAccessException());

    private Guid GetUserId() =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new UnauthorizedAccessException());
}
