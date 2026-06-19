namespace FleetEye.Api.Authorization;

using Microsoft.AspNetCore.Authorization;

public class FleetEyeAuthorizationRequirement(string resource, string action) : IAuthorizationRequirement
{
    public string Resource { get; } = resource;
    public string Action { get; } = action;
}
