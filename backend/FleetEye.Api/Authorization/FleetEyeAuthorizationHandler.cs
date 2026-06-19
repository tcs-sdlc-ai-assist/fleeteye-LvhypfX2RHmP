namespace FleetEye.Api.Authorization;

using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using FleetEye.Api.Services;

public class FleetEyeAuthorizationHandler(IRbacPolicyProvider rbacPolicyProvider)
    : AuthorizationHandler<FleetEyeAuthorizationRequirement>
{
    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        FleetEyeAuthorizationRequirement requirement)
    {
        var role = context.User.FindFirstValue(ClaimTypes.Role);

        if (role is null)
        {
            return;
        }

        var allowed = await rbacPolicyProvider.IsAllowedAsync(role, requirement.Resource, requirement.Action);

        if (allowed)
        {
            context.Succeed(requirement);
        }
    }
}
