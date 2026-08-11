using Microsoft.AspNetCore.Mvc;
using SIGEBI.Application.Interfaces;
using SIGEBI.Application.DTOs;
using SIGEBI.Model.Entities;

namespace SIGEBI.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    public class LoginRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginRequest request)
    {
        var auth = await _authService.LoginAsync(request.Email, request.Password);

        if (auth == null)
            return Unauthorized();

        return Ok(auth);
    }

    [HttpPost("register")]
    public async Task<ActionResult> Register([FromBody] SIGEBI.Application.DTOs.RegisterRequestDto request)
    {
        var created = await _authService.RegisterAsync(request);

        // Return location of the created user using existing User controller GetUser action
        return CreatedAtAction("GetUser", "User", new { id = created.Id }, null);
    }
}
