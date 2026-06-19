using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;
using FleetEye.Api.Dtos;

namespace FleetEye.Api.Hubs;

[Authorize]
public class FleetHub : Hub
{
    public static class ClientMethods
    {
        public const string ReceivePosition = "ReceivePosition";
        public const string ReceiveTripUpdate = "ReceiveTripUpdate";
        public const string ReceiveAlert = "ReceiveAlert";
    }

    public override async Task OnConnectedAsync()
    {
        var fleetId = Context.User?.FindFirst("fleet_id")?.Value
                      ?? Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (fleetId is not null)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"fleet_{fleetId}");
        }

        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var fleetId = Context.User?.FindFirst("fleet_id")?.Value
                      ?? Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (fleetId is not null)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"fleet_{fleetId}");
        }

        await base.OnDisconnectedAsync(exception);
    }
}
