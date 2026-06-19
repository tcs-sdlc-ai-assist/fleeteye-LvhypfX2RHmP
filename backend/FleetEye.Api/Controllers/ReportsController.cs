using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FleetEye.Api.Dtos;
using FleetEye.Api.Services;

namespace FleetEye.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class ReportsController(IReportService reportService) : ControllerBase
{
    [HttpGet("utilization")]
    public async Task<ActionResult<UtilizationReportResponse>> GetUtilizationReport([FromQuery] DateTime? date = null)
    {
        try
        {
            var fleetId = GetFleetId();
            var reportDate = date ?? DateTime.UtcNow.Date;

            var report = await reportService.GetUtilizationReportAsync(fleetId, reportDate);

            if (report is null)
            {
                report = await reportService.GenerateUtilizationReportAsync(fleetId, reportDate);
            }

            return Ok(report);
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized(new ErrorResponse(401, "Missing or invalid fleet claim."));
        }
        catch (Exception)
        {
            return StatusCode(500, new ErrorResponse(500, "An unexpected error occurred while retrieving the utilization report."));
        }
    }

    private Guid GetFleetId() =>
        Guid.Parse(User.FindFirstValue("fleet_id") ?? throw new UnauthorizedAccessException());

    private Guid GetUserId() =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new UnauthorizedAccessException());
}
