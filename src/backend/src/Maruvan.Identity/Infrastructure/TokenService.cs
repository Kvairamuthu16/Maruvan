using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Maruvan.Identity.Domain;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using StackExchange.Redis;

namespace Maruvan.Identity.Infrastructure;

public sealed class TokenService(IConfiguration config, IConnectionMultiplexer redis) : ITokenService
{
    public async Task<(string AccessToken, string RefreshToken)> GenerateTokenPairAsync(Player player)
    {
        var accessToken = GenerateJwt(player);
        var refreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));

        // Store raw refresh token in Redis — TTL 30 days
        var db = redis.GetDatabase();
        await db.StringSetAsync($"rt:{player.Id}", refreshToken, TimeSpan.FromDays(30));

        return (accessToken, refreshToken);
    }

    public async Task<bool> ValidateRefreshTokenAsync(string refreshToken, Guid playerId)
    {
        var db = redis.GetDatabase();
        var stored = await db.StringGetAsync($"rt:{playerId}");
        return stored.HasValue && stored == refreshToken;
    }

    private string GenerateJwt(Player player)
    {
        var key = config["Jwt:SecretKey"] ?? throw new InvalidOperationException("Jwt:SecretKey not configured");
        var expiryMinutes = config.GetValue("Jwt:AccessTokenExpiryMinutes", 60);

        var token = new JwtSecurityToken(
            issuer: config["Jwt:Issuer"],
            audience: config["Jwt:Audience"],
            claims: [
                new Claim("sub", player.Id.ToString()),
                new Claim("username", player.Username),
                new Claim("displayName", player.DisplayName),
                new Claim("region", player.Region),
                new Claim("role", player.Role.ToString())
            ],
            expires: DateTime.UtcNow.AddMinutes(expiryMinutes),
            signingCredentials: new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
                SecurityAlgorithms.HmacSha256));

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
