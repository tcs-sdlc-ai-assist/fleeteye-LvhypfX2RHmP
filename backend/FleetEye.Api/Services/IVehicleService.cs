using FleetEye.Api.Dtos;

namespace FleetEye.Api.Services;

public interface IVehicleService
{
    Task<IEnumerable<VehicleResponse>> GetVehiclesAsync(Guid fleetId, string? status = null);
    Task<VehicleResponse?> GetVehicleByIdAsync(Guid id, Guid fleetId);
    Task UpdateOdometerAsync(Guid vehicleId, double odometer);
}
