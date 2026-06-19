using FleetEye.Api.Models;

namespace FleetEye.Api.Services;

public interface IAuthService
{
    Task<AppUser?> ValidateCredentialsAsync(string email, string password);
}
