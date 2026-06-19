using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using FleetEye.Api.Dtos;
using FleetEye.Api.Hubs;
using FleetEye.Api.Services;

namespace FleetEye.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class TripsController(ITripService tripService, IHubContext<FleetHub> hubContext) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<TripResponse>> CreateTrip([FromBody] TripCreateRequest request)
    {
        try
        {
            var fleetId = GetFleetId();
            var trip = await tripService.CreateTripAsync(request, fleetId);
            return CreatedAtAction(nameof(GetTrips), null, trip);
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
            return StatusCode(500, new ErrorResponse(500, "An unexpected error occurred while creating the trip."));
        }
    }

    [HttpPatch("{id:guid}/status")]
    public async Task<ActionResult<TripResponse>> UpdateTripStatus(Guid id, [FromBody] TripStatusUpdateRequest request)
    {
        try
        {
            var fleetId = GetFleetId();
            var trip = await tripService.UpdateTripStatusAsync(id, request.Status, fleetId);

            if (trip is null)
            {
                return NotFound(new ErrorResponse(404, $"Trip with id '{id}' not found."));
            }

            var update = new TripUpdateDto(trip.Id, trip.Status, trip.Eta, DateTime.UtcNow);
            await hubContext.Clients.Group($"fleet_{fleetId}")
                .SendAsync(FleetHub.ClientMethods.ReceiveTripUpdate, update);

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

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TripResponse>>> GetTrips()
    {
        try
        {
            var fleetId = GetFleetId();
            var trips = await tripService.GetTripsByFleetAsync(fleetId);
            return Ok(trips);
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized(new ErrorResponse(401, "Missing or invalid fleet claim."));
        }
        catch (Exception)
        {
            return StatusCode(500, new ErrorResponse(500, "An unexpected error occurred while retrieving trips."));
        }
    }

    private Guid GetFleetId() =>
        Guid.Parse(User.FindFirstValue("fleet_id") ?? throw new UnauthorizedAccessException());

    private Guid GetUserId() =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new UnauthorizedAccessException());
}
