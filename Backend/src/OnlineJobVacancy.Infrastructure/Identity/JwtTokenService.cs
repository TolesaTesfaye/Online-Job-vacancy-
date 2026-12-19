using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using OnlineJobVacancy.Application.Interfaces;
using OnlineJobVacancy.Domain.Entities;

namespace OnlineJobVacancy.Infrastructure.Identity;

/// <summary>
/// Minimal RFC 7519 HS256 JWT token generator and validator using built-in BCL cryptography.
/// </summary>
public class JwtTokenService : ITokenService
{
    private readonly byte[] _key;
    private readonly string _issuer;
    private readonly string _audience;
    private readonly int _expiryMinutes;

    public JwtTokenService(IConfiguration configuration)
    {
        var section = configuration.GetSection("Jwt");
        var secret = section["SecretKey"];
        if (string.IsNullOrWhiteSpace(secret) || secret.Length < 32)
        {
            // Fallback ephemeral dev secret so startup never crashes without user-secrets,
            // while production deployments should always configure Jwt:SecretKey.
            secret = "JobConnect-Dev-Only-Change-In-Production-Secret-Key-2026!";
        }

        _key = Encoding.UTF8.GetBytes(secret);
        _issuer = section["Issuer"] ?? "JobConnect.API";
        _audience = section["Audience"] ?? "JobConnect.Client";
        _expiryMinutes = int.TryParse(section["ExpiryMinutes"], out var mins) && mins > 0 ? mins : 480;
    }

    public (string Token, DateTime ExpiresAt) GenerateToken(User user)
    {
        var now = DateTime.UtcNow;
        var expiresAt = now.AddMinutes(_expiryMinutes);

        var header = new Dictionary<string, object>
        {
            ["alg"] = "HS256",
            ["typ"] = "JWT"
        };

        var payload = new Dictionary<string, object>
        {
            ["sub"] = user.Id.ToString(),
            ["email"] = user.Email,
            ["role"] = user.UserRole.ToString(),
            ["name"] = $"{user.FirstName} {user.LastName}".Trim(),
            ["iss"] = _issuer,
            ["aud"] = _audience,
            ["iat"] = new DateTimeOffset(now).ToUnixTimeSeconds(),
            ["exp"] = new DateTimeOffset(expiresAt).ToUnixTimeSeconds()
        };

        var headerSegment = Base64UrlEncode(JsonSerializer.SerializeToUtf8Bytes(header));
        var payloadSegment = Base64UrlEncode(JsonSerializer.SerializeToUtf8Bytes(payload));
        var unsigned = $"{headerSegment}.{payloadSegment}";
        var signature = Sign(unsigned);

        return ($"{unsigned}.{signature}", expiresAt);
    }

    public Guid? ValidateTokenAndGetUserId(string token)
    {
        try
        {
            var parts = token.Split('.');
            if (parts.Length != 3) return null;

            var unsigned = $"{parts[0]}.{parts[1]}";
            var expectedSig = Sign(unsigned);
            if (!CryptographicOperations.FixedTimeEquals(
                    Encoding.UTF8.GetBytes(expectedSig),
                    Encoding.UTF8.GetBytes(parts[2])))
            {
                return null;
            }

            var payloadBytes = Base64UrlDecode(parts[1]);
            using var doc = JsonDocument.Parse(payloadBytes);
            var root = doc.RootElement;

            if (root.TryGetProperty("iss", out var iss) && iss.GetString() != _issuer) return null;
            if (root.TryGetProperty("aud", out var aud) && aud.GetString() != _audience) return null;

            if (!root.TryGetProperty("exp", out var exp)) return null;
            var expTime = DateTimeOffset.FromUnixTimeSeconds(exp.GetInt64()).UtcDateTime;
            if (expTime <= DateTime.UtcNow) return null;

            if (!root.TryGetProperty("sub", out var sub)) return null;
            return Guid.TryParse(sub.GetString(), out var userId) ? userId : null;
        }
        catch
        {
            return null;
        }
    }

    private string Sign(string data)
    {
        using var hmac = new HMACSHA256(_key);
        return Base64UrlEncode(hmac.ComputeHash(Encoding.UTF8.GetBytes(data)));
    }

    private static string Base64UrlEncode(byte[] bytes) =>
        Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');

    private static byte[] Base64UrlDecode(string input)
    {
        var padded = input.Replace('-', '+').Replace('_', '/');
        padded += (padded.Length % 4) switch
        {
            2 => "==",
            3 => "=",
            _ => string.Empty
        };
        return Convert.FromBase64String(padded);
    }
}
