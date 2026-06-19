using FleetEye.Api.Dtos;

namespace FleetEye.Api.Services;

public interface IMaintenanceService
{
    Task<MaintenancePlanResponse> CreatePlanAsync(MaintenancePlanCreateRequest request, Guid fleetId);

    Task<IEnumerable<MaintenancePlanResponse>> GetPlansAsync(Guid fleetId, Guid? vehicleId = null);

    Task<ServiceRecordResponse> CreateServiceRecordAsync(ServiceRecordCreateRequest request, Guid fleetId);

    Task<IEnumerable<MaintenancePlanResponse>> GetOverduePlansAsync(Guid fleetId);
}
