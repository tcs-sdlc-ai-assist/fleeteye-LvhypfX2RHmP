using FleetEye.Api.Data;
using FleetEye.Api.Dtos;
using FleetEye.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace FleetEye.Api.Services;

public class EventService(FleetEyeDbContext context, IAlertService alertService, ILogger<EventService> logger) : IEventService
{
    public async Task DetectIdleEventAsync(Guid vehicleId, Guid fleetId, double speed)
    {
        if (speed >= 1.0)
        {
            return;
        }

        var vehicleEvent = new VehicleEvent
        {
            Id = Guid.NewGuid(),
            VehicleId = vehicleId,
            FleetId = fleetId,
            EventType = VehicleEventType.Idle,
            Value = speed,
            Ts = DateTime.UtcNow
        };

        context.VehicleEvents.Add(vehicleEvent);
        await context.SaveChangesAsync();

        logger.LogInformation(
            "Idle event detected for vehicle {VehicleId} in fleet {FleetId} with speed {Speed}",
            vehicleId, fleetId, speed);

        var alert = new AlertDto(
            Type: "Idle",
            Message: $"Vehicle {vehicleId} is idle (speed: {speed:F1} km/h)",
            VehicleId: vehicleId,
            Ts: vehicleEvent.Ts,
            Severity: "Warning");

        await alertService.BroadcastAlertAsync(alert, fleetId);
    }

    public async Task DetectSpeedingEventAsync(Guid vehicleId, Guid fleetId, double speed, double threshold = 120.0)
    {
        if (speed <= threshold)
        {
            return;
        }

        var vehicleEvent = new VehicleEvent
        {
            Id = Guid.NewGuid(),
            VehicleId = vehicleId,
            FleetId = fleetId,
            EventType = VehicleEventType.Speeding,
            Value = speed,
            Ts = DateTime.UtcNow
        };

        context.VehicleEvents.Add(vehicleEvent);
        await context.SaveChangesAsync();

        logger.LogInformation(
            "Speeding event detected for vehicle {VehicleId} in fleet {FleetId} with speed {Speed} (threshold: {Threshold})",
            vehicleId, fleetId, speed, threshold);

        var alert = new AlertDto(
            Type: "Speeding",
            Message: $"Vehicle {vehicleId} is speeding at {speed:F1} km/h (limit: {threshold:F1} km/h)",
            VehicleId: vehicleId,
            Ts: vehicleEvent.Ts,
            Severity: "Critical");

        await alertService.BroadcastAlertAsync(alert, fleetId);
    }

    public async Task<IEnumerable<AlertDto>> GetRecentEventsAsync(Guid fleetId)
    {
        var cutoff = DateTime.UtcNow.AddHours(-24);

        var events = await context.VehicleEvents
            .AsNoTracking()
            .Where(e => e.FleetId == fleetId && e.Ts >= cutoff)
            .OrderByDescending(e => e.Ts)
            .ToListAsync();

        var alerts = events.Select(e => new AlertDto(
            Type: e.EventType.ToString(),
            Message: e.EventType == VehicleEventType.Idle
                ? $"Vehicle {e.VehicleId} was idle (speed: {e.Value:F1} km/h)"
                : $"Vehicle {e.VehicleId} was speeding at {e.Value:F1} km/h",
            VehicleId: e.VehicleId,
            Ts: e.Ts,
            Severity: e.EventType == VehicleEventType.Speeding ? "Critical" : "Warning"));

        return alerts;
    }
}
