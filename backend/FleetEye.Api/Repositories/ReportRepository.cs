using FleetEye.Api.Data;
using FleetEye.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FleetEye.Api.Repositories;

public class ReportRepository(FleetEyeDbContext context) : IReportRepository
{
    public async Task<UtilizationReport?> GetByFleetAndDateAsync(Guid fleetId, DateTime date)
    {
        var targetDate = date.Date;

        return await context.UtilizationReports
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.FleetId == fleetId && r.Date.Date == targetDate);
    }

    public async Task AddAsync(UtilizationReport report)
    {
        context.UtilizationReports.Add(report);
        await context.SaveChangesAsync();
    }
}
