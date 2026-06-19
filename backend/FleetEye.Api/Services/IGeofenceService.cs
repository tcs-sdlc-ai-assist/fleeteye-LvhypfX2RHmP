using FleetEye.Api.Dtos;

namespace FleetEye.Api.Services;

public interface IGeofenceService
{
    Task<GeofenceResponse> CreateGeofenceAsync(GeofenceCreateRequest request, Guid fleetId);

    Task<IEnumerable<GeofenceResponse>> GetGeofencesAsync(Guid fleetId);

    Task<bool> IsInsideGeofenceAsync(double lat, double lng, Guid geofenceId);
}
