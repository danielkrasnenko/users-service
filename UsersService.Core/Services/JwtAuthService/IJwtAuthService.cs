using System.Security.Claims;
using UsersService.Core.RequestHandlers.Users.Common.Dtos;
using UsersService.Domain.Entities;

namespace UsersService.Core.Services.JwtAuthService;

/// <summary>
/// Service for working with JWT Authentication and Authorization
/// </summary>
public interface IJwtAuthService
{
    public Task<(string, DateTime)> GenerateAccessTokenAsync(AppUser user, string? userRole = null);

    public RefreshToken GenerateRefreshToken(AppUser user, Guid deviceId);

    public UpdateRefreshTokenDto GenerateDataForRefreshTokenUpdate();

    public ClaimsPrincipal GetPrincipalFromToken(string token);
}