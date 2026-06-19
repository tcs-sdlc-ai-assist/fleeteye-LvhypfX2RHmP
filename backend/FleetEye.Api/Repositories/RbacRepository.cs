namespace FleetEye.Api.Repositories;

using Microsoft.EntityFrameworkCore;
using FleetEye.Api.Data;
using FleetEye.Api.Models;

public class RbacRepository(FleetEyeDbContext context) : IRbacRepository
{
    public async Task<RbacPermission?> GetPermissionAsync(string roleName, string resource, string action)
    {
        return await context.RbacPermissions
            .Include(p => p.Role)
            .FirstOrDefaultAsync(p =>
                p.Role!.Name == roleName &&
                p.Resource == resource &&
                p.Action == action);
    }

    public async Task<IEnumerable<RbacPermission>> GetPermissionsByRoleAsync(string roleName)
    {
        return await context.RbacPermissions
            .Include(p => p.Role)
            .Where(p => p.Role!.Name == roleName)
            .AsNoTracking()
            .ToListAsync();
    }
}
