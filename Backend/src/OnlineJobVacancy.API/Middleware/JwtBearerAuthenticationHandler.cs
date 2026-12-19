using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using OnlineJobVacancy.Application.Interfaces;
using OnlineJobVacancy.Infrastructure.Persistence;

namespace OnlineJobVacancy.API.Middleware;

/// <summary>
/// Validates HS256 Bearer tokens and enforces IsActive directly against the database
/// so disabled accounts immediately lose access (SRS US-01 AC-3).
/// </summary>
public class JwtBearerAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public const string SchemeName = "Bearer";

    private readonly ITokenService _tokenService;
    private readonly ApplicationDbContext _db;

    public JwtBearerAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        ITokenService tokenService,
        ApplicationDbContext db)
        : base(options, logger, encoder)
    {
        _tokenService = tokenService;
        _db = db;
    }

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var authHeader = Request.Headers.Authorization.ToString();
        if (string.IsNullOrWhiteSpace(authHeader) || !authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            return AuthenticateResult.NoResult();
        }

        var token = authHeader["Bearer ".Length..].Trim();
        var userId = _tokenService.ValidateTokenAndGetUserId(token);
        if (userId is null)
        {
            return AuthenticateResult.Fail("Invalid or expired token.");
        }

        var user = await _db.Users
            .AsNoTracking()
            .Where(u => u.Id == userId.Value)
            .Select(u => new { u.Id, u.Email, u.FirstName, u.LastName, u.UserRole, u.IsActive, u.CompanyId })
            .FirstOrDefaultAsync();

        if (user is null)
        {
            return AuthenticateResult.Fail("User account no longer exists.");
        }

        if (!user.IsActive)
        {
            return AuthenticateResult.Fail("This account has been disabled by an administrator.");
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Name, $"{user.FirstName} {user.LastName}".Trim()),
            new(ClaimTypes.Role, user.UserRole.ToString())
        };

        if (user.CompanyId.HasValue)
        {
            claims.Add(new Claim("company_id", user.CompanyId.Value.ToString()));
        }

        var identity = new ClaimsIdentity(claims, SchemeName);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, SchemeName);

        return AuthenticateResult.Success(ticket);
    }
}
