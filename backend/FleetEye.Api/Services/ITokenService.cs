using FleetEye.Api.Models;

namespace FleetEye.Api.Services;

public interface ITokenService
{
    string CreateToken(AppUser user);
}
