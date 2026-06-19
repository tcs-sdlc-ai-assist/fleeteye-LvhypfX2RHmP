using Microsoft.Extensions.Logging;

namespace FleetEye.Api.Services;

public class MockETAProvider(ILogger<MockETAProvider> logger) : IETAProvider
{
    public Task<DateTime?> CalculateETAAsync(string origin, string destination, double currentLat, double currentLng)
    {
        logger.LogWarning(
            "Using mock ETA provider. Origin: {Origin}, Destination: {Destination}, Lat: {Lat}, Lng: {Lng}. Replace with a real provider for production.",
            origin, destination, currentLat, currentLng);

        DateTime? eta = DateTime.UtcNow.AddMinutes(30);
        return Task.FromResult(eta);
    }
}
