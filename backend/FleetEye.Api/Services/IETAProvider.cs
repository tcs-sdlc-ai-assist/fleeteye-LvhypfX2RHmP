namespace FleetEye.Api.Services;

public interface IETAProvider
{
    Task<DateTime?> CalculateETAAsync(string origin, string destination, double currentLat, double currentLng);
}
