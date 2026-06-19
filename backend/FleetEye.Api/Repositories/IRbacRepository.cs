namespace FleetEye.Api.Repositories;

using FleetEye.Api.Models;

public interface IRbacRepository
{
    Task<RbacPermission?> GetPermissionAsync(string roleName, string resource, string action);
    Task<IEnumerable<RbacPermission>> GetPermissionsByRoleAsync(string roleName);
}
