using DriveClone.Interface;
using DriveClone.Models;
using DriveClone.Models.Response;
using DriveClone.Models.UserRequest;
using Microsoft.AspNetCore.Mvc;

namespace DriveClone.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController(IAuthService authService) : ControllerBase
{

    [HttpPost("register")]
    public async Task<ActionResult<User>> RegisterAsync(UserRequest request)
    {
        var user = await authService.RegisterAsync(request);
        if (user is null)
            return BadRequest("User name already exist");

        return Ok(user);
    }

    [HttpPost("login")]
    public async Task<ActionResult<TokenResponse>> Login(UserRequest request)
    {
        var result = await authService.LoginAsync(request);

        if (result is null)
            return BadRequest("Name or password are incorrect");

        return Ok(result);
    }

    [HttpPost("refresh-token")]
    public async Task<ActionResult<TokenResponse>> RefreshToken(RefreshTokenRequest request)
    {
        var result = await authService.RefreshTokenAsync(request);
        if (result is null || result.AccessToken is null || result.RefreshToken is null)
            return Unauthorized("Invalid refresh token");

        return Ok(result);
    }
}
