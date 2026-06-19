using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FleetEye.Api.Dtos;
using FleetEye.Api.Services;

namespace FleetEye.Api.Controllers;

[ApiController]
[Route("api/v1/maintenance")]
[Authorize]
public class MaintenanceController(IMaintenanceService maintenanceService) : ControllerBase
{
    [HttpPost("plans")]
    public async Task<ActionResult<MaintenancePlanResponse>> CreatePlan([FromBody] MaintenancePlanCreateRequest request)
    {
        try
        {
            var fleetId = GetFleetId();
            var plan = await maintenanceService.CreatePlanAsync(request, fleetId);
            return CreatedAtAction(nameof(GetPlans), null, plan);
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
            return StatusCode(500, new ErrorResponse(500, "An unexpected error occurred while creating the maintenance plan."));
        }
    }

    [HttpGet("plans")]
    public async Task<ActionResult<IEnumerable<MaintenancePlanResponse>>> GetPlans([FromQuery] Guid? vehicleId = null)
    {
        try
        {
            var fleetId = GetFleetId();
            var plans = await maintenanceService.GetPlansAsync(fleetId, vehicleId);
            return Ok(plans);
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized(new ErrorResponse(401, "Missing or invalid fleet claim."));
        }
        catch (Exception)
        {
            return StatusCode(500, new ErrorResponse(500, "An unexpected error occurred while retrieving maintenance plans."));
        }
    }

    [HttpPost("service-records")]
    public async Task<ActionResult<ServiceRecordResponse>> CreateServiceRecord([FromBody] ServiceRecordCreateRequest request)
    {
        try
        {
            var fleetId = GetFleetId();
            var record = await maintenanceService.CreateServiceRecordAsync(request, fleetId);
            return CreatedAtAction(nameof(GetPlans), null, record);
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
            return StatusCode(500, new ErrorResponse(500, "An unexpected error occurred while creating the service record."));
        }
    }

    private Guid GetFleetId() =>
        Guid.Parse(User.FindFirstValue("fleet_id") ?? throw new UnauthorizedAccessException());

    private Guid GetUserId() =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new UnauthorizedAccessException());
}
