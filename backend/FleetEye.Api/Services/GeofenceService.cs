using FleetEye.Api.Data;
using FleetEye.Api.Dtos;
using FleetEye.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace FleetEye.Api.Services;

public class GeofenceService(FleetEyeDbContext context, ILogger<GeofenceService> logger) : IGeofenceService
{
    public async Task<GeofenceResponse> CreateGeofenceAsync(GeofenceCreateRequest request, Guid fleetId)
    {
        var geofence = new Geofence
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Polygon = request.Polygon,
            FleetId = fleetId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        context.Geofences.Add(geofence);
        await context.SaveChangesAsync();

        logger.LogInformation(
            "Created geofence {GeofenceId} '{GeofenceName}' for fleet {FleetId}",
            geofence.Id, geofence.Name, fleetId);

        return new GeofenceResponse(
            Id: geofence.Id,
            Name: geofence.Name,
            Polygon: geofence.Polygon,
            FleetId: geofence.FleetId,
            CreatedAt: geofence.CreatedAt);
    }

    public async Task<IEnumerable<GeofenceResponse>> GetGeofencesAsync(Guid fleetId)
    {
        var geofences = await context.Geofences
            .AsNoTracking()
            .Where(g => g.FleetId == fleetId)
            .OrderByDescending(g => g.CreatedAt)
            .ToListAsync();

        return geofences.Select(g => new GeofenceResponse(
            Id: g.Id,
            Name: g.Name,
            Polygon: g.Polygon,
            FleetId: g.FleetId,
            CreatedAt: g.CreatedAt));
    }

    public async Task<bool> IsInsideGeofenceAsync(double lat, double lng, Guid geofenceId)
    {
        var geofence = await context.Geofences
            .AsNoTracking()
            .FirstOrDefaultAsync(g => g.Id == geofenceId);

        if (geofence is null)
        {
            logger.LogWarning("Geofence {GeofenceId} not found", geofenceId);
            return false;
        }

        try
        {
            var coordinates = JsonSerializer.Deserialize<double[][]>(geofence.Polygon);

            if (coordinates is null || coordinates.Length < 3)
            {
                logger.LogWarning(
                    "Geofence {GeofenceId} has invalid polygon data (fewer than 3 vertices)",
                    geofenceId);
                return false;
            }

            return IsPointInPolygon(lat, lng, coordinates);
        }
        catch (JsonException ex)
        {
            logger.LogError(ex, "Failed to parse polygon JSON for geofence {GeofenceId}", geofenceId);
            return false;
        }
    }

    /// <summary>
    /// Ray-casting algorithm to determine if a point is inside a polygon.
    /// Polygon coordinates are expected as arrays of [longitude, latitude].
    /// </summary>
    private static bool IsPointInPolygon(double lat, double lng, double[][] polygon)
    {
        var inside = false;
        var count = polygon.Length;

        for (int i = 0, j = count - 1; i < count; j = i++)
        {
            var xi = polygon[i].Length >= 2 ? polygon[i][1] : 0; // latitude
            var yi = polygon[i].Length >= 2 ? polygon[i][0] : 0; // longitude
            var xj = polygon[j].Length >= 2 ? polygon[j][1] : 0; // latitude
            var yj = polygon[j].Length >= 2 ? polygon[j][0] : 0; // longitude

            var intersect = ((yi > lng) != (yj > lng)) &&
                            (lat < (xj - xi) * (lng - yi) / (yj - yi) + xi);

            if (intersect)
            {
                inside = !inside;
            }
        }

        return inside;
    }
}
