using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FleetEye.Api.Dtos;
using FleetEye.Api.Services;

namespace FleetEye.Api.Controllers;

[ApiController]
[Route("api/v1/audit")]
[Authorize]
public class AuditController(IAuditLogger auditLogger) : ControllerBase
{
    [HttpGet("logs")]
    public async Task<ActionResult<AuditLogListResponse>> GetAuditLogs(
        [FromQuery] Guid? userId = null,
        [FromQuery] string? action = null,
        [FromQuery] DateTime? date = null)
    {
        try
        {
            var logs = await auditLogger.GetLogsAsync(userId, action, date);

            var response = new AuditLogListResponse(
                logs.Select(l => new AuditLogResponse(
                    l.Id,
                    l.UserId,
                    l.Action,
                    l.Resource,
                    l.Timestamp,
                    l.Details)));

            return Ok(response);
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized(new ErrorResponse(401, "Missing or invalid fleet claim."));
        }
        catch (Exception)
        {
            return StatusCode(500, new ErrorResponse(500, "An unexpected error occurred while retrieving audit logs."));
        }
    }

    private Guid GetFleetId() =>
        Guid.Parse(User.FindFirstValue("fleet_id") ?? throw new UnauthorizedAccessException());

    private Guid GetUserId() =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new UnauthorizedAccessException());
}
