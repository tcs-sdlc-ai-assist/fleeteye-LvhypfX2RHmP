using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using FleetEye.Api.Data;
using FleetEye.Api.Dtos;
using FleetEye.Api.Exceptions;
using FleetEye.Api.Models;

namespace FleetEye.Api.Services;

public class PositionService(FleetEyeDbContext context, ILogger<PositionService> logger) : IPositionService
{
    public async Task<PositionResponse> IngestPositionAsync(PositionCreateRequest request, Guid fleetId)
    {
        logger.LogInformation("Ingesting position for vehicle {VehicleId} in fleet {FleetId}", request.VehicleId, fleetId);

        if (request.Lat < -90 || request.Lat > 90)
        {
            throw new PositionValidationException($"Latitude must be between -90 and 90. Received: {request.Lat}");
        }

        if (request.Lng < -180 || request.Lng > 180)
        {
            throw new PositionValidationException($"Longitude must be between -180 and 180. Received: {request.Lng}");
        }

        if (request.Speed < 0)
        {
            throw new PositionValidationException($"Speed must be >= 0. Received: {request.Speed}");
        }

        var vehicle = await context.Vehicles
            .FirstOrDefaultAsync(v => v.Id == request.VehicleId && v.FleetId == fleetId);

        if (vehicle is null)
        {
            throw new KeyNotFoundException($"Vehicle '{request.VehicleId}' not found in fleet '{fleetId}'.");
        }

        var position = new Position
        {
            Id = Guid.NewGuid(),
            VehicleId = request.VehicleId,
            FleetId = fleetId,
            Lat = request.Lat,
            Lng = request.Lng,
            Speed = request.Speed,
            Heading = request.Heading,
            Ts = request.Ts,
            CreatedAt = DateTime.UtcNow
        };

        context.Positions.Add(position);

        vehicle.LastPositionId = position.Id;
        vehicle.UpdatedAt = DateTime.UtcNow;

        await context.SaveChangesAsync();

        logger.LogInformation("Position {PositionId} ingested for vehicle {VehicleId}", position.Id, request.VehicleId);

        return new PositionResponse(
            position.Id,
            position.VehicleId,
            position.Lat,
            position.Lng,
            position.Speed,
            position.Heading,
            position.Ts);
    }

    public async Task<PositionResponse?> GetLastPositionAsync(Guid vehicleId, Guid fleetId)
    {
        logger.LogInformation("Fetching last position for vehicle {VehicleId} in fleet {FleetId}", vehicleId, fleetId);

        var position = await context.Positions
            .AsNoTracking()
            .Where(p => p.VehicleId == vehicleId && p.FleetId == fleetId)
            .OrderByDescending(p => p.Ts)
            .Select(p => new PositionResponse(
                p.Id,
                p.VehicleId,
                p.Lat,
                p.Lng,
                p.Speed,
                p.Heading,
                p.Ts))
            .FirstOrDefaultAsync();

        if (position is null)
        {
            logger.LogWarning("No position found for vehicle {VehicleId} in fleet {FleetId}", vehicleId, fleetId);
        }

        return position;
    }
}
