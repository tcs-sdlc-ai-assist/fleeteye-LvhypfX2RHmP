using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FleetEye.Api.Dtos;
using FleetEye.Api.Services;

namespace FleetEye.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class AccessController(IRbacPolicyProvider rbacPolicyProvider) : ControllerBase
{
    [HttpPost("check")]
    public async Task<ActionResult<AccessCheckResponse>> CheckAccess([FromBody] AccessCheckRequest request)
    {
        try
        {
            var allowed = await rbacPolicyProvider.IsAllowedAsync(request.Role, request.Resource, request.Action);
            var reason = await rbacPolicyProvider.GetReasonAsync(request.Role, request.Resource, request.Action);

            return Ok(new AccessCheckResponse(allowed, reason));
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized(new ErrorResponse(401, "Missing or invalid claims."));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ErrorResponse(400, ex.Message));
        }
        catch (Exception)
        {
            return StatusCode(500, new ErrorResponse(500, "An unexpected error occurred while checking access."));
        }
    }

    private Guid GetFleetId() =>
        Guid.Parse(User.FindFirstValue("fleet_id") ?? throw new UnauthorizedAccessException());

    private Guid GetUserId() =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new UnauthorizedAccessException());
}
