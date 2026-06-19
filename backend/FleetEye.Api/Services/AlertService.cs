using FleetEye.Api.Dtos;
using FleetEye.Api.Exceptions;
using FleetEye.Api.Hubs;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;

namespace FleetEye.Api.Services;

public class AlertService(IHubContext<FleetHub> hubContext, ILogger<AlertService> logger) : IAlertService
{
    public async Task BroadcastAlertAsync(AlertDto alert, Guid fleetId)
    {
        try
        {
            logger.LogInformation(
                "Broadcasting {AlertType} alert for vehicle {VehicleId} to fleet {FleetId}",
                alert.Type, alert.VehicleId, fleetId);

            await hubContext.Clients
                .Group($"fleet_{fleetId}")
                .SendAsync(FleetHub.ClientMethods.ReceiveAlert, alert);

            logger.LogDebug("Alert broadcast completed for fleet {FleetId}", fleetId);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to broadcast alert to fleet {FleetId}", fleetId);
            throw new AlertBroadcastException(
                $"Failed to broadcast alert to fleet {fleetId}", ex);
        }
    }
}
