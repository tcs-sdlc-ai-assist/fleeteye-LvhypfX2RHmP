using FleetEye.Api.Dtos;

namespace FleetEye.Api.Services;

public interface IPositionService
{
    Task<PositionResponse> IngestPositionAsync(PositionCreateRequest request, Guid fleetId);
    Task<PositionResponse?> GetLastPositionAsync(Guid vehicleId, Guid fleetId);
}
