namespace FleetEye.Api.Repositories;

using Microsoft.EntityFrameworkCore;
using FleetEye.Api.Data;
using FleetEye.Api.Models;

public class AuditLogRepository(FleetEyeDbContext context) : IAuditLogRepository
{
    public async Task AddAsync(AuditLog log)
    {
        context.AuditLogs.Add(log);
        await context.SaveChangesAsync();
    }

    public async Task<IEnumerable<AuditLog>> GetLogsAsync(Guid? userId, string? action, DateTime? date)
    {
        IQueryable<AuditLog> query = context.AuditLogs.AsNoTracking();

        if (userId.HasValue)
        {
            query = query.Where(l => l.UserId == userId.Value);
        }

        if (!string.IsNullOrEmpty(action))
        {
            query = query.Where(l => l.Action == action);
        }

        if (date.HasValue)
        {
            query = query.Where(l => l.Timestamp.Date == date.Value.Date);
        }

        return await query.OrderByDescending(l => l.Timestamp).ToListAsync();
    }
}
