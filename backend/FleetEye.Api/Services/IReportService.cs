using FleetEye.Api.Dtos;

namespace FleetEye.Api.Services;

public interface IReportService
{
    Task<UtilizationReportResponse?> GetUtilizationReportAsync(Guid fleetId, DateTime date);

    Task<UtilizationReportResponse> GenerateUtilizationReportAsync(Guid fleetId, DateTime date);
}
