using FleetEye.Api.Dtos;

namespace FleetEye.Api.Services;

public interface IDriverService
{
    Task<IEnumerable<DriverResponse>> GetDriversAsync(Guid fleetId);
    Task<DriverResponse?> GetDriverByIdAsync(Guid id, Guid fleetId);
    Task<IEnumerable<TripResponse>> GetDriverTripsAsync(Guid driverId, Guid fleetId);
}
