using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using FleetEye.Api.Data;
using FleetEye.Api.Dtos;
using FleetEye.Api.Exceptions;
using FleetEye.Api.Models;

namespace FleetEye.Api.Services;

public class TripService(FleetEyeDbContext context, IETAProvider etaProvider, ILogger<TripService> logger) : ITripService
{
    private static readonly Dictionary<TripStatus, TripStatus> ValidTransitions = new()
    {
        { TripStatus.Assigned, TripStatus.Started },
        { TripStatus.Started, TripStatus.InProgress },
        { TripStatus.InProgress, TripStatus.Completed }
    };

    public async Task<TripResponse> CreateTripAsync(TripCreateRequest request, Guid fleetId)
    {
        logger.LogInformation("Creating trip for fleet {FleetId} from {Origin} to {Destination}", fleetId, request.Origin, request.Destination);

        var vehicle = await context.Vehicles
            .AsNoTracking()
            .FirstOrDefaultAsync(v => v.Id == request.VehicleId && v.FleetId == fleetId);

        if (vehicle is null)
        {
            throw new KeyNotFoundException($"Vehicle '{request.VehicleId}' not found in fleet '{fleetId}'.");
        }

        var driver = await context.Drivers
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == request.DriverId && d.FleetId == fleetId);

        if (driver is null)
        {
            throw new KeyNotFoundException($"Driver '{request.DriverId}' not found in fleet '{fleetId}'.");
        }

        var eta = await etaProvider.CalculateETAAsync(request.Origin, request.Destination, 0, 0);

        var now = DateTime.UtcNow;
        var trip = new Trip
        {
            Id = Guid.NewGuid(),
            VehicleId = request.VehicleId,
            DriverId = request.DriverId,
            FleetId = fleetId,
            Origin = request.Origin,
            Destination = request.Destination,
            Status = TripStatus.Assigned,
            Eta = eta,
            CreatedAt = now,
            UpdatedAt = now
        };

        context.Trips.Add(trip);
        await context.SaveChangesAsync();

        logger.LogInformation("Trip {TripId} created for fleet {FleetId}", trip.Id, fleetId);

        return MapToResponse(trip);
    }

    public async Task<TripResponse?> UpdateTripStatusAsync(Guid tripId, string status, Guid fleetId)
    {
        logger.LogInformation("Updating trip {TripId} status to {Status} in fleet {FleetId}", tripId, status, fleetId);

        if (!Enum.TryParse<TripStatus>(status, ignoreCase: true, out var newStatus))
        {
            throw new TripStatusException($"Invalid trip status: '{status}'.");
        }

        var trip = await context.Trips
            .FirstOrDefaultAsync(t => t.Id == tripId && t.FleetId == fleetId);

        if (trip is null)
        {
            logger.LogWarning("Trip {TripId} not found in fleet {FleetId}", tripId, fleetId);
            return null;
        }

        if (!ValidTransitions.TryGetValue(trip.Status, out var expectedNext) || expectedNext != newStatus)
        {
            throw new TripStatusException(
                $"Invalid status transition from '{trip.Status}' to '{newStatus}'. Expected next status: '{expectedNext}'.");
        }

        trip.Status = newStatus;
        trip.UpdatedAt = DateTime.UtcNow;

        switch (newStatus)
        {
            case TripStatus.Started:
                trip.StartedAt = DateTime.UtcNow;
                break;
            case TripStatus.InProgress:
                trip.Eta = await etaProvider.CalculateETAAsync(trip.Origin, trip.Destination, 0, 0);
                break;
            case TripStatus.Completed:
                trip.CompletedAt = DateTime.UtcNow;
                trip.Eta = null;
                break;
        }

        await context.SaveChangesAsync();

        logger.LogInformation("Trip {TripId} status updated to {Status}", tripId, newStatus);

        return MapToResponse(trip);
    }

    public async Task<IEnumerable<TripResponse>> GetTripsByFleetAsync(Guid fleetId)
    {
        logger.LogInformation("Fetching trips for fleet {FleetId}", fleetId);

        var trips = await context.Trips
            .AsNoTracking()
            .Where(t => t.FleetId == fleetId)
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

        logger.LogInformation("Found {Count} trips for fleet {FleetId}", trips.Count, fleetId);
        return trips;
    }

    private static TripResponse MapToResponse(Trip trip)
    {
        return new TripResponse(
            trip.Id,
            trip.VehicleId,
            trip.DriverId,
            trip.FleetId,
            trip.Origin,
            trip.Destination,
            trip.Status,
            trip.Eta,
            trip.StartedAt,
            trip.CompletedAt,
            trip.CreatedAt);
    }
}
