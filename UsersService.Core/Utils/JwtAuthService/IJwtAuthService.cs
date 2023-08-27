using System.Net;
using System.Security.Claims;
using UsersService.Core.Common.Dtos;
using UsersService.Core.RequestHandlers.Users.v1.Common.Dtos;

namespace UsersService.Core.Utils.JwtAuthService;

/// <summary>
/// Service for working with JWT Authentication and Authorization
/// </summary>
public interface IJwtAuthService
{
    public (string token, DateTime expirationDate) GenerateAccessToken(Guid userId, List<string> userRoles);

    public CreateRefreshTokenDto GenerateRefreshToken(Guid userId, Guid deviceId, string deviceName, string locationName,
        IPAddress ipAddress);

    public UpdateRefreshTokenDto GenerateDataForRefreshTokenUpdate();

    public ClaimsPrincipal GetPrincipalFromToken(string token);
}