using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using FleetEye.Api.Data;
using FleetEye.Api.Dtos;
using FleetEye.Api.Models;

namespace FleetEye.Api.Services;

public class DriverService(FleetEyeDbContext context, ILogger<DriverService> logger) : IDriverService
{
    public async Task<IEnumerable<DriverResponse>> GetDriversAsync(Guid fleetId)
    {
        logger.LogInformation("Fetching drivers for fleet {FleetId}", fleetId);

        var drivers = await context.Drivers
            .AsNoTracking()
            .Where(d => d.FleetId == fleetId)
            .OrderBy(d => d.Name)
            .Select(d => new DriverResponse(
                d.Id,
                d.Name,
                d.Phone,
                d.License,
                d.CurrentVehicleId,
                d.FleetId))
            .ToListAsync();

        logger.LogInformation("Found {Count} drivers for fleet {FleetId}", drivers.Count, fleetId);
        return drivers;
    }

    public async Task<DriverResponse?> GetDriverByIdAsync(Guid id, Guid fleetId)
    {
        logger.LogInformation("Fetching driver {DriverId} for fleet {FleetId}", id, fleetId);

        var driver = await context.Drivers
            .AsNoTracking()
            .Where(d => d.Id == id && d.FleetId == fleetId)
            .Select(d => new DriverResponse(
                d.Id,
                d.Name,
                d.Phone,
                d.License,
                d.CurrentVehicleId,
                d.FleetId))
            .FirstOrDefaultAsync();

        if (driver is null)
        {
            logger.LogWarning("Driver {DriverId} not found in fleet {FleetId}", id, fleetId);
        }

        return driver;
    }

    public async Task<IEnumerable<TripResponse>> GetDriverTripsAsync(Guid driverId, Guid fleetId)
    {
        logger.LogInformation("Fetching trips for driver {DriverId} in fleet {FleetId}", driverId, fleetId);

        var trips = await context.Trips
            .AsNoTracking()
            .Where(t => t.DriverId == driverId && t.FleetId == fleetId)
            .OrderByDescending(t => t.CreatedAt)
            .Select(t => new TripResponse(
                t.Id,
                t.VehicleId,
                t.DriverId,
                t.FleetId,
                t.Origin,
                t.Destination,
                t.Status,
                t.Eta,
                t.StartedAt,
                t.CompletedAt,
                t.CreatedAt))
            .ToListAsync();

        logger.LogInformation("Found {Count} trips for driver {DriverId} in fleet {FleetId}", trips.Count, driverId, fleetId);
        return trips;
    }
}
