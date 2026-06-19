using FleetEye.Api.Dtos;

namespace FleetEye.Api.Services;

public interface IEventService
{
    Task DetectIdleEventAsync(Guid vehicleId, Guid fleetId, double speed);

    Task DetectSpeedingEventAsync(Guid vehicleId, Guid fleetId, double speed, double threshold = 120.0);

    Task<IEnumerable<AlertDto>> GetRecentEventsAsync(Guid fleetId);
}
