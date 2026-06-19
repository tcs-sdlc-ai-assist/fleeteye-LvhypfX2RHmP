using Microsoft.EntityFrameworkCore;
using FleetEye.Api.Data;
using FleetEye.Api.Models;

namespace FleetEye.Api.Services;

public class AuthService(FleetEyeDbContext context) : IAuthService
{
    public async Task<AppUser?> ValidateCredentialsAsync(string email, string password)
    {
        var user = await context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());

        if (user is null)
        {
            return null;
        }

        var isValid = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);

        return isValid ? user : null;
    }
}
