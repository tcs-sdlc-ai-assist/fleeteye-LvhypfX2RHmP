using FleetEye.Api.Data;
using FleetEye.Api.Dtos;
using FleetEye.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace FleetEye.Api.Services;

public class MaintenanceService(FleetEyeDbContext context, ILogger<MaintenanceService> logger) : IMaintenanceService
{
    public async Task<MaintenancePlanResponse> CreatePlanAsync(MaintenancePlanCreateRequest request, Guid fleetId)
    {
        var plan = new MaintenancePlan
        {
            Id = Guid.NewGuid(),
            VehicleId = request.VehicleId,
            FleetId = fleetId,
            IntervalKm = request.IntervalKm,
            IntervalDays = request.IntervalDays,
            LastServiceDate = request.LastServiceDate,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        context.MaintenancePlans.Add(plan);
        await context.SaveChangesAsync();

        logger.LogInformation(
            "Created maintenance plan {PlanId} for vehicle {VehicleId} in fleet {FleetId}",
            plan.Id, plan.VehicleId, fleetId);

        return MapToResponse(plan);
    }

    public async Task<IEnumerable<MaintenancePlanResponse>> GetPlansAsync(Guid fleetId, Guid? vehicleId = null)
    {
        var query = context.MaintenancePlans
            .AsNoTracking()
            .Where(p => p.FleetId == fleetId);

        if (vehicleId.HasValue)
        {
            query = query.Where(p => p.VehicleId == vehicleId.Value);
        }

        var plans = await query
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

        return plans.Select(MapToResponse);
    }

    public async Task<ServiceRecordResponse> CreateServiceRecordAsync(ServiceRecordCreateRequest request, Guid fleetId)
    {
        var record = new ServiceRecord
        {
            Id = Guid.NewGuid(),
            VehicleId = request.VehicleId,
            FleetId = fleetId,
            ServiceDate = request.ServiceDate,
            Description = request.Description,
            OdometerAtService = request.OdometerAtService,
            CreatedAt = DateTime.UtcNow
        };

        context.ServiceRecords.Add(record);

        // Update the LastServiceDate on all matching maintenance plans for this vehicle
        var plans = await context.MaintenancePlans
            .Where(p => p.VehicleId == request.VehicleId && p.FleetId == fleetId)
            .ToListAsync();

        foreach (var plan in plans)
        {
            plan.LastServiceDate = request.ServiceDate;
            plan.UpdatedAt = DateTime.UtcNow;
        }

        await context.SaveChangesAsync();

        logger.LogInformation(
            "Created service record {RecordId} for vehicle {VehicleId} in fleet {FleetId}. Updated {PlanCount} maintenance plans.",
            record.Id, record.VehicleId, fleetId, plans.Count);

        return new ServiceRecordResponse(
            Id: record.Id,
            VehicleId: record.VehicleId,
            ServiceDate: record.ServiceDate,
            Description: record.Description,
            OdometerAtService: record.OdometerAtService,
            CreatedAt: record.CreatedAt);
    }

    public async Task<IEnumerable<MaintenancePlanResponse>> GetOverduePlansAsync(Guid fleetId)
    {
        var now = DateTime.UtcNow;

        var plans = await context.MaintenancePlans
            .AsNoTracking()
            .Include(p => p.Vehicle)
            .Where(p => p.FleetId == fleetId)
            .ToListAsync();

        var overduePlans = plans.Where(p =>
        {
            var overdueByTime = p.LastServiceDate.HasValue &&
                                p.LastServiceDate.Value.AddDays(p.IntervalDays) < now;

            var overdueByKm = p.Vehicle is not null &&
                              p.LastServiceDate.HasValue &&
                              p.Vehicle.Odometer > p.IntervalKm;

            // A plan with no LastServiceDate is considered overdue (never serviced)
            var neverServiced = !p.LastServiceDate.HasValue;

            return overdueByTime || overdueByKm || neverServiced;
        });

        return overduePlans.Select(MapToResponse);
    }

    private static MaintenancePlanResponse MapToResponse(MaintenancePlan plan)
    {
        return new MaintenancePlanResponse(
            Id: plan.Id,
            VehicleId: plan.VehicleId,
            IntervalKm: plan.IntervalKm,
            IntervalDays: plan.IntervalDays,
            LastServiceDate: plan.LastServiceDate,
            CreatedAt: plan.CreatedAt);
    }
}
