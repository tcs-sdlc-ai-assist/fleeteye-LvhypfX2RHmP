namespace FleetEye.Api.Services;

using FleetEye.Api.Models;
using FleetEye.Api.Repositories;

public class AuditLogger(IAuditLogRepository auditLogRepository) : IAuditLogger
{
    public async Task LogActionAsync(Guid userId, string action, string resource, string details, Guid fleetId)
    {
        var log = new AuditLog
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Action = action,
            Resource = resource,
            Timestamp = DateTime.UtcNow,
            Details = details,
            FleetId = fleetId
        };

        await auditLogRepository.AddAsync(log);
    }

    public async Task<IEnumerable<AuditLog>> GetLogsAsync(Guid? userId = null, string? action = null, DateTime? date = null)
    {
        return await auditLogRepository.GetLogsAsync(userId, action, date);
    }
}
