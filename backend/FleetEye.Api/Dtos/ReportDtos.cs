namespace FleetEye.Api.Dtos;

public record UtilizationReportResponse(
    Guid Id,
    Guid FleetId,
    DateTime Date,
    int TotalTrips,
    int CompletedTrips,
    double UtilizationPercent,
    int IncidentCount,
    int IdleEvents,
    int SpeedingEvents,
    DateTime GeneratedAt);
