namespace FleetEye.Api.Services;

public interface IAuditLogger
{
    Task LogActionAsync(Guid userId, string action, string resource, string details, Guid fleetId);
    Task<IEnumerable<Models.AuditLog>> GetLogsAsync(Guid? userId = null, string? action = null, DateTime? date = null);
}
