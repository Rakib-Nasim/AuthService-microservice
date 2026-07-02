using System.Collections.Generic;
using System.Threading.Tasks;
using AuthService.Application.DTOs;
using AuthService.Domain.Entities;

namespace AuthService.Application.Common.Interfaces;

public interface ITokenService
{
    AuthResponse GenerateTokens(User user, List<string> roles, List<string> permissions, string publicKeyXml, string deviceId, string userAgent);
    Task<AuthResponse?> RefreshTokenAsync(string accessToken, string refreshToken, string publicKeyXml, string deviceId, string userAgent);
    Task StoreResetTokenAsync(string email, string token, System.TimeSpan expiry);
    Task<string?> GetResetTokenAsync(string email);
    Task DeleteResetTokenAsync(string email);
    Task RevokeRefreshTokenAsync(string userId);
}
