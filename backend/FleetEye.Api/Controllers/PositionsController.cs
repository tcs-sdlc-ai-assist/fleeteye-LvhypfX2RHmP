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
public class PositionsController(
    IPositionService positionService,
    IEventService eventService,
    IHubContext<FleetHub> hubContext) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<PositionResponse>> IngestPosition([FromBody] PositionCreateRequest request)
    {
        try
        {
            var fleetId = GetFleetId();
            var position = await positionService.IngestPositionAsync(request, fleetId);

            await hubContext.Clients.Group($"fleet_{fleetId}")
                .SendAsync(FleetHub.ClientMethods.ReceivePosition, position);

            await eventService.DetectIdleEventAsync(request.VehicleId, fleetId, request.Speed);
            await eventService.DetectSpeedingEventAsync(request.VehicleId, fleetId, request.Speed);

            return Ok(position);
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
            return StatusCode(500, new ErrorResponse(500, "An unexpected error occurred while ingesting position."));
        }
    }

    private Guid GetFleetId() =>
        Guid.Parse(User.FindFirstValue("fleet_id") ?? throw new UnauthorizedAccessException());

    private Guid GetUserId() =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new UnauthorizedAccessException());
}
