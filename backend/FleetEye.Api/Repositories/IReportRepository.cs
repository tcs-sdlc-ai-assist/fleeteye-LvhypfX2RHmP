using FleetEye.Api.Models;

namespace FleetEye.Api.Repositories;

public interface IReportRepository
{
    Task<UtilizationReport?> GetByFleetAndDateAsync(Guid fleetId, DateTime date);

    Task AddAsync(UtilizationReport report);
}
