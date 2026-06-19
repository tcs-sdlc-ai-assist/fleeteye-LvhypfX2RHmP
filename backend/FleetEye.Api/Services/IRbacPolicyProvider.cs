namespace FleetEye.Api.Services;

public interface IRbacPolicyProvider
{
    Task<bool> IsAllowedAsync(string role, string resource, string action);
    Task<string> GetReasonAsync(string role, string resource, string action);
}
