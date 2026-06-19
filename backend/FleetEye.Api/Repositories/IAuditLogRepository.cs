namespace FleetEye.Api.Repositories;

using FleetEye.Api.Models;

public interface IAuditLogRepository
{
    Task AddAsync(AuditLog log);
    Task<IEnumerable<AuditLog>> GetLogsAsync(Guid? userId, string? action, DateTime? date);
}
