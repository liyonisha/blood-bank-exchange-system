using BloodBank.Application.Features.Auth.Commands;
using Microsoft.AspNetCore.Mvc;

namespace BloodBank.API.Controllers;

/// <summary>Authentication endpoints</summary>
[Route("api/auth")]
public class AuthController : BaseApiController
{
    /// <summary>Register a new user</summary>
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterCommand command)
        => Ok(await Mediator.Send(command));

    /// <summary>Login and get JWT tokens</summary>
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginCommand command)
        => Ok(await Mediator.Send(command));

    /// <summary>Refresh access token</summary>
    [HttpPost("refresh-token")]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenCommand command)
        => Ok(await Mediator.Send(command));
}
