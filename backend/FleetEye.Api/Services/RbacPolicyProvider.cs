namespace FleetEye.Api.Services;

using FleetEye.Api.Repositories;

public class RbacPolicyProvider(IRbacRepository rbacRepository) : IRbacPolicyProvider
{
    public async Task<bool> IsAllowedAsync(string role, string resource, string action)
    {
        var permission = await rbacRepository.GetPermissionAsync(role, resource, action);
        return permission?.Allowed ?? false;
    }

    public async Task<string> GetReasonAsync(string role, string resource, string action)
    {
        var permission = await rbacRepository.GetPermissionAsync(role, resource, action);

        if (permission is not null && permission.Allowed)
        {
            return "Permission granted";
        }

        if (permission is not null && !permission.Allowed)
        {
            return "Permission explicitly denied";
        }

        return "No permission configured";
    }
}
