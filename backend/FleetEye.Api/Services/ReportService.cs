using FleetEye.Api.Data;
using FleetEye.Api.Dtos;
using FleetEye.Api.Models;
using FleetEye.Api.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace FleetEye.Api.Services;

public class ReportService(FleetEyeDbContext context, IReportRepository reportRepository, ILogger<ReportService> logger) : IReportService
{
    public async Task<UtilizationReportResponse?> GetUtilizationReportAsync(Guid fleetId, DateTime date)
    {
        var report = await reportRepository.GetByFleetAndDateAsync(fleetId, date);

        if (report is null)
        {
            return null;
        }

        return MapToResponse(report);
    }

    public async Task<UtilizationReportResponse> GenerateUtilizationReportAsync(Guid fleetId, DateTime date)
    {
        var targetDate = date.Date;
        var nextDate = targetDate.AddDays(1);

        // Aggregate trip data for the given date
        var trips = await context.Trips
            .AsNoTracking()
            .Where(t => t.FleetId == fleetId && t.CreatedAt >= targetDate && t.CreatedAt < nextDate)
            .ToListAsync();

        var totalTrips = trips.Count;
        var completedTrips = trips.Count(t => t.Status == TripStatus.Completed);

        // Aggregate vehicle events for the given date
        var events = await context.VehicleEvents
            .AsNoTracking()
            .Where(e => e.FleetId == fleetId && e.Ts >= targetDate && e.Ts < nextDate)
            .ToListAsync();

        var idleEvents = events.Count(e => e.EventType == VehicleEventType.Idle);
        var speedingEvents = events.Count(e => e.EventType == VehicleEventType.Speeding);
        var incidentCount = idleEvents + speedingEvents;

        // Calculate utilization percentage
        var utilizationPercent = totalTrips > 0
            ? Math.Round((double)completedTrips / totalTrips * 100.0, 2)
            : 0.0;

        var report = new UtilizationReport
        {
            Id = Guid.NewGuid(),
            FleetId = fleetId,
            Date = targetDate,
            TotalTrips = totalTrips,
            CompletedTrips = completedTrips,
            UtilizationPercent = utilizationPercent,
            IncidentCount = incidentCount,
            IdleEvents = idleEvents,
            SpeedingEvents = speedingEvents,
            GeneratedAt = DateTime.UtcNow
        };

        await reportRepository.AddAsync(report);

        logger.LogInformation(
            "Generated utilization report {ReportId} for fleet {FleetId} on {Date}: {TotalTrips} trips, {UtilizationPercent}% utilization",
            report.Id, fleetId, targetDate.ToString("yyyy-MM-dd"), totalTrips, utilizationPercent);

        return MapToResponse(report);
    }

    private static UtilizationReportResponse MapToResponse(UtilizationReport report)
    {
        return new UtilizationReportResponse(
            Id: report.Id,
            FleetId: report.FleetId,
            Date: report.Date,
            TotalTrips: report.TotalTrips,
            CompletedTrips: report.CompletedTrips,
            UtilizationPercent: report.UtilizationPercent,
            IncidentCount: report.IncidentCount,
            IdleEvents: report.IdleEvents,
            SpeedingEvents: report.SpeedingEvents,
            GeneratedAt: report.GeneratedAt);
    }
}
