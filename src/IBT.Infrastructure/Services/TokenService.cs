using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using IBT.Application.Common.Interfaces;
using IBT.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace IBT.Infrastructure.Services;

public class TokenService : ITokenService
{
    private readonly IConfiguration _config;
    private readonly SymmetricSecurityKey _key;

    public TokenService(IConfiguration config)
    {
        _config = config;
        var secret = config["Jwt:Secret"] ?? "super-secret-key-that-is-at-least-32-chars!!";
        _key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
    }

    public string GenerateAccessToken(User user)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Email, user.Email),
            new("firstName", user.FirstName),
            new("lastName", user.LastName),
            new("roles", ((int)user.Roles).ToString()),
            new("isActive", user.IsActive.ToString())
        };

        var credentials = new SigningCredentials(_key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"] ?? "IBT-System",
            audience: _config["Jwt:Audience"] ?? "IBT-Users",
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(15),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public string GenerateRefreshToken()
    {
        var bytes = new byte[64];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(bytes);
        return Convert.ToBase64String(bytes);
    }

    public string GenerateMagicLinkToken(string email, Guid userId)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.Email, email),
            new(ClaimTypes.NameIdentifier, userId.ToString()),
            new("purpose", "magic-link")
        };

        var credentials = new SigningCredentials(_key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"] ?? "IBT-System",
            audience: _config["Jwt:Audience"] ?? "IBT-Users",
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(15),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public (bool IsValid, string? Email, Guid? UserId) ValidateMagicLinkToken(string token)
    {
        try
        {
            var handler = new JwtSecurityTokenHandler();
            var principal = handler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = _config["Jwt:Issuer"] ?? "IBT-System",
                ValidateAudience = true,
                ValidAudience = _config["Jwt:Audience"] ?? "IBT-Users",
                ValidateLifetime = true,
                IssuerSigningKey = _key,
                ClockSkew = TimeSpan.Zero
            }, out _);

            var purposeClaim = principal.FindFirst("purpose")?.Value;
            if (purposeClaim != "magic-link")
                return (false, null, null);

            var email = principal.FindFirst(ClaimTypes.Email)?.Value;
            var userIdStr = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (email is null || !Guid.TryParse(userIdStr, out var userId))
                return (false, null, null);

            return (true, email, userId);
        }
        catch
        {
            return (false, null, null);
        }
    }

    public (bool IsValid, Guid? UserId) ValidateAccessToken(string token)
    {
        try
        {
            var handler = new JwtSecurityTokenHandler();
            var principal = handler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = _config["Jwt:Issuer"] ?? "IBT-System",
                ValidateAudience = true,
                ValidAudience = _config["Jwt:Audience"] ?? "IBT-Users",
                ValidateLifetime = true,
                IssuerSigningKey = _key,
                ClockSkew = TimeSpan.Zero
            }, out _);

            var userIdStr = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (Guid.TryParse(userIdStr, out var userId))
                return (true, userId);

            return (false, null);
        }
        catch
        {
            return (false, null);
        }
    }
}
