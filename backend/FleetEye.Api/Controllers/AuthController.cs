using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FleetEye.Api.Dtos;
using FleetEye.Api.Services;

namespace FleetEye.Api.Controllers;

[ApiController]
[Route("api/v1/auth")]
[AllowAnonymous]
public class AuthController(IAuthService authService, ITokenService tokenService) : ControllerBase
{
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
    {
        try
        {
            var user = await authService.ValidateCredentialsAsync(request.Email, request.Password);

            if (user is null)
            {
                return Unauthorized(new ErrorResponse(401, "Invalid email or password."));
            }

            var token = tokenService.CreateToken(user);
            return Ok(new LoginResponse(token));
        }
        catch (Exception)
        {
            return StatusCode(500, new ErrorResponse(500, "An unexpected error occurred during authentication."));
        }
    }
}
