using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using AuthService.Application.Common.Interfaces;
using AuthService.Application.DTOs;
using AuthService.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using StackExchange.Redis;

namespace AuthService.Infrastructure.Security;

public class RefreshTokenSession
{
    public string Token { get; set; } = string.Empty;
    public string PublicKeyXml { get; set; } = string.Empty;
    public string DeviceId { get; set; } = string.Empty;
    public string UserAgent { get; set; } = string.Empty;
}

public class TokenService : ITokenService
{
    private readonly IConfiguration _configuration;
    private readonly IConnectionMultiplexer? _redis;
    private readonly ILogger<TokenService> _logger;

    // In-memory fallback when Redis is unavailable
    private static readonly ConcurrentDictionary<string, string> _inMemoryRefreshTokens = new();

    public TokenService(
        IConfiguration configuration,
        ILogger<TokenService> logger,
        IConnectionMultiplexer? redis = null)
    {
        _configuration = configuration;
        _logger = logger;
        _redis = redis;
    }

    public AuthResponse GenerateTokens(User user, List<string> roles, List<string> permissions, string publicKeyXml, string deviceId, string userAgent)
    {
        var secretKey = _configuration["JwtSettings:SecretKey"]!;
        var issuer = _configuration["JwtSettings:Issuer"]!;
        var audience = _configuration["JwtSettings:Audience"]!;
        var expirationMinutes = int.Parse(_configuration["JwtSettings:AccessTokenExpirationMinutes"]!);
        var refreshTokenExpirationDays = int.Parse(_configuration["JwtSettings:RefreshTokenExpirationDays"]!);

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        // Core claims
        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Name, user.Username),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            // Technique A: Embed client's public key inside claims for stateless verification
            new Claim("client_public_key", publicKeyXml),
            new Claim("device_id", deviceId),
            new Claim("user_agent", userAgent)
        };

        // Add Role claims
        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        // Add Permission claims
        foreach (var permission in permissions)
        {
            claims.Add(new Claim("permission", permission));
        }

        var expiresAt = DateTime.UtcNow.AddMinutes(expirationMinutes);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: expiresAt,
            signingCredentials: credentials);

        var accessToken = new JwtSecurityTokenHandler().WriteToken(token);

        // Generate refresh token
        var refreshTokenBytes = new byte[64];
        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(refreshTokenBytes);
        }
        var refreshToken = Convert.ToBase64String(refreshTokenBytes);

        // Store refresh token and device metadata inside Redis for auditing (Technique B)
        var refreshExpiry = TimeSpan.FromDays(refreshTokenExpirationDays);
        StoreRefreshToken(user.Id.ToString(), refreshToken, publicKeyXml, deviceId, userAgent, refreshExpiry);

        return new AuthResponse
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpiresAt = expiresAt,
            UserId = user.Id.ToString(),
            UserName = user.Username,
            Role = string.Join(",", roles)
        };
    }

    public async Task<AuthResponse?> RefreshTokenAsync(string accessToken, string refreshToken, string publicKeyXml, string deviceId, string userAgent)
    {
        var secretKey = _configuration["JwtSettings:SecretKey"]!;
        var issuer = _configuration["JwtSettings:Issuer"]!;
        var audience = _configuration["JwtSettings:Audience"]!;

        var tokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = issuer,
            ValidateAudience = true,
            ValidAudience = audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
            ValidateLifetime = false // Expired access token validation
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        ClaimsPrincipal principal;

        try
        {
            principal = tokenHandler.ValidateToken(accessToken, tokenValidationParameters, out _);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to validate access token during refresh");
            return null;
        }

        var userId = principal.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
                     ?? principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userId))
        {
            _logger.LogWarning("Could not extract userId from access token");
            return null;
        }

        var sessionJson = await GetStoredRefreshTokenAsync(userId);

        if (sessionJson is null)
        {
            _logger.LogWarning("No active refresh token session found for user {UserId}", userId);
            return null;
        }

        try
        {
            var session = JsonSerializer.Deserialize<RefreshTokenSession>(sessionJson);
            if (session is null || session.Token != refreshToken || session.PublicKeyXml != publicKeyXml)
            {
                _logger.LogWarning("Refresh token verification failed for user {UserId}. Mismatched Token or Public Key.", userId);
                return null;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to deserialize refresh token session for user {UserId}", userId);
            return null;
        }

        await DeleteRefreshTokenAsync(userId);

        // Get user info and claims from the principal
        var userName = principal.FindFirst(JwtRegisteredClaimNames.Name)?.Value
                       ?? principal.FindFirst(ClaimTypes.Name)?.Value
                       ?? string.Empty;
        var email = principal.FindFirst(JwtRegisteredClaimNames.Email)?.Value ?? string.Empty;

        var roles = principal.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
        var permissions = principal.FindAll("permission").Select(c => c.Value).ToList();

        var user = new User
        {
            Id = Guid.Parse(userId),
            Username = userName,
            Email = email
        };

        return GenerateTokens(user, roles, permissions, publicKeyXml, deviceId, userAgent);
    }

    private void StoreRefreshToken(string userId, string refreshToken, string publicKeyXml, string deviceId, string userAgent, TimeSpan expiry)
    {
        var redisKey = $"refresh:{userId}";
        var session = new RefreshTokenSession
        {
            Token = refreshToken,
            PublicKeyXml = publicKeyXml,
            DeviceId = deviceId,
            UserAgent = userAgent
        };
        var sessionJson = JsonSerializer.Serialize(session);

        try
        {
            if (_redis is not null && _redis.IsConnected)
            {
                var db = _redis.GetDatabase();
                db.StringSet(redisKey, sessionJson, expiry);
                return;
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Redis unavailable, falling back to in-memory store for refresh tokens");
        }

        _inMemoryRefreshTokens[redisKey] = sessionJson;
    }

    private async Task<string?> GetStoredRefreshTokenAsync(string userId)
    {
        var redisKey = $"refresh:{userId}";

        try
        {
            if (_redis is not null && _redis.IsConnected)
            {
                var db = _redis.GetDatabase();
                var value = await db.StringGetAsync(redisKey);
                return value.HasValue ? value.ToString() : null;
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Redis unavailable, falling back to in-memory store for refresh token lookup");
        }

        return _inMemoryRefreshTokens.TryGetValue(redisKey, out var tokenJson) ? tokenJson : null;
    }

    private async Task DeleteRefreshTokenAsync(string userId)
    {
        var redisKey = $"refresh:{userId}";

        try
        {
            if (_redis is not null && _redis.IsConnected)
            {
                var db = _redis.GetDatabase();
                await db.KeyDeleteAsync(redisKey);
                return;
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Redis unavailable, falling back to in-memory store for refresh token deletion");
        }

        _inMemoryRefreshTokens.TryRemove(redisKey, out _);
    }

    private static readonly ConcurrentDictionary<string, string> _inMemoryResets = new();

    public async Task StoreResetTokenAsync(string email, string token, TimeSpan expiry)
    {
        var redisKey = $"reset:{email}";
        try
        {
            if (_redis is not null && _redis.IsConnected)
            {
                var db = _redis.GetDatabase();
                await db.StringSetAsync(redisKey, token, expiry);
                return;
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Redis unavailable, falling back to in-memory store for password reset tokens");
        }

        _inMemoryResets[redisKey] = token;
    }

    public async Task<string?> GetResetTokenAsync(string email)
    {
        var redisKey = $"reset:{email}";
        try
        {
            if (_redis is not null && _redis.IsConnected)
            {
                var db = _redis.GetDatabase();
                var value = await db.StringGetAsync(redisKey);
                return value.HasValue ? value.ToString() : null;
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Redis unavailable, falling back to in-memory store for password reset token lookup");
        }

        return _inMemoryResets.TryGetValue(redisKey, out var token) ? token : null;
    }

    public async Task DeleteResetTokenAsync(string email)
    {
        var redisKey = $"reset:{email}";
        try
        {
            if (_redis is not null && _redis.IsConnected)
            {
                var db = _redis.GetDatabase();
                await db.KeyDeleteAsync(redisKey);
                return;
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Redis unavailable, falling back to in-memory store for password reset token deletion");
        }

        _inMemoryResets.TryRemove(redisKey, out _);
    }

    public async Task RevokeRefreshTokenAsync(string userId)
    {
        await DeleteRefreshTokenAsync(userId);
    }
}
