using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using FleetEye.Api.Data;
using FleetEye.Api.Dtos;
using FleetEye.Api.Models;

namespace FleetEye.Api.Services;

public class VehicleService(FleetEyeDbContext context, ILogger<VehicleService> logger) : IVehicleService
{
    public async Task<IEnumerable<VehicleResponse>> GetVehiclesAsync(Guid fleetId, string? status = null)
    {
        logger.LogInformation("Fetching vehicles for fleet {FleetId} with status filter {Status}", fleetId, status);

        var query = context.Vehicles
            .AsNoTracking()
            .Where(v => v.FleetId == fleetId);

        if (!string.IsNullOrWhiteSpace(status))
        {
            if (!Enum.TryParse<VehicleStatus>(status, ignoreCase: true, out var parsedStatus))
            {
                logger.LogWarning("Invalid vehicle status filter: {Status}", status);
                return Enumerable.Empty<VehicleResponse>();
            }

            query = query.Where(v => v.Status == parsedStatus);
        }

        var vehicles = await query
            .OrderBy(v => v.Plate)
            .Select(v => new VehicleResponse(
                v.Id,
                v.Plate,
                v.Type,
                v.Odometer,
                v.Status,
                v.FleetId,
                v.CreatedAt))
            .ToListAsync();

        logger.LogInformation("Found {Count} vehicles for fleet {FleetId}", vehicles.Count, fleetId);
        return vehicles;
    }

    public async Task<VehicleResponse?> GetVehicleByIdAsync(Guid id, Guid fleetId)
    {
        logger.LogInformation("Fetching vehicle {VehicleId} for fleet {FleetId}", id, fleetId);

        var vehicle = await context.Vehicles
            .AsNoTracking()
            .Where(v => v.Id == id && v.FleetId == fleetId)
            .Select(v => new VehicleResponse(
                v.Id,
                v.Plate,
                v.Type,
                v.Odometer,
                v.Status,
                v.FleetId,
                v.CreatedAt))
            .FirstOrDefaultAsync();

        if (vehicle is null)
        {
            logger.LogWarning("Vehicle {VehicleId} not found in fleet {FleetId}", id, fleetId);
        }

        return vehicle;
    }

    public async Task UpdateOdometerAsync(Guid vehicleId, double odometer)
    {
        logger.LogInformation("Updating odometer for vehicle {VehicleId} to {Odometer}", vehicleId, odometer);

        var vehicle = await context.Vehicles.FindAsync(vehicleId);
        if (vehicle is null)
        {
            logger.LogWarning("Vehicle {VehicleId} not found for odometer update", vehicleId);
            throw new KeyNotFoundException($"Vehicle with id '{vehicleId}' was not found.");
        }

        vehicle.Odometer = odometer;
        vehicle.UpdatedAt = DateTime.UtcNow;
        await context.SaveChangesAsync();

        logger.LogInformation("Odometer updated for vehicle {VehicleId}", vehicleId);
    }
}
