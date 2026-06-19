using FleetEye.Api.Dtos;

namespace FleetEye.Api.Services;

public interface ITripService
{
    Task<TripResponse> CreateTripAsync(TripCreateRequest request, Guid fleetId);
    Task<TripResponse?> UpdateTripStatusAsync(Guid tripId, string status, Guid fleetId);
    Task<IEnumerable<TripResponse>> GetTripsByFleetAsync(Guid fleetId);
}
