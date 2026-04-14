using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Products.API.Authentication;

namespace Products.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AuthController : ControllerBase
{
    private readonly ITokenService _tokenService;

    public AuthController(ITokenService tokenService)
    {
        _tokenService = tokenService;
    }

    /// <summary>
    /// Issues a JWT for demonstration purposes.
    /// In production this would validate credentials against an identity store.
    /// </summary>
    [AllowAnonymous]
    [HttpPost("token")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult GetToken([FromBody] LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
            return BadRequest(new { Message = "Username and password are required." });

        var token = _tokenService.GenerateToken(Guid.NewGuid().ToString(), request.Username);
        return Ok(new { Token = token });
    }
}

/// <summary>Credentials for obtaining a JWT token.</summary>
/// <param name="Username">The username to authenticate with.</param>
/// <param name="Password">The password to authenticate with.</param>
public sealed record LoginRequest(string Username, string Password);
