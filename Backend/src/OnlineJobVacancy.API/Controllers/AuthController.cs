using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineJobVacancy.API.Extensions;
using OnlineJobVacancy.Application.DTOs;
using OnlineJobVacancy.Application.Interfaces;

namespace OnlineJobVacancy.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>Register a new Job Seeker account (SRS US-07).</summary>
    [HttpPost("register/seeker")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthResponse>> RegisterSeeker([FromBody] RegisterSeekerRequest request, CancellationToken ct)
    {
        var response = await _authService.RegisterSeekerAsync(request, ct);
        return StatusCode(StatusCodes.Status201Created, response);
    }

    /// <summary>Register a new Employer account and organization profile (SRS US-03).</summary>
    [HttpPost("register/employer")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthResponse>> RegisterEmployer([FromBody] RegisterEmployerRequest request, CancellationToken ct)
    {
        var response = await _authService.RegisterEmployerAsync(request, ct);
        return StatusCode(StatusCodes.Status201Created, response);
    }

    /// <summary>Authenticate any user (Admin, Employer, Job Seeker) and return a JWT token.</summary>
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest request, CancellationToken ct)
    {
        var response = await _authService.LoginAsync(request, ct);
        return Ok(response);
    }

    /// <summary>Return the currently authenticated user profile.</summary>
    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult<AuthUserDto>> Me(CancellationToken ct)
    {
        var user = await _authService.GetCurrentUserAsync(User.GetUserId(), ct);
        return Ok(user);
    }
}
