using FleetEye.Api.Dtos;

namespace FleetEye.Api.Services;

public interface IAlertService
{
    Task BroadcastAlertAsync(AlertDto alert, Guid fleetId);
}
