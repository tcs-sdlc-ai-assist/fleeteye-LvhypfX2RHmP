namespace FleetEye.Api.Dtos;

public record AuditLogResponse(
    Guid Id,
    Guid UserId,
    string Action,
    string Resource,
    DateTime Timestamp,
    string Details);

public record AuditLogListResponse(
    IEnumerable<AuditLogResponse> Logs);
