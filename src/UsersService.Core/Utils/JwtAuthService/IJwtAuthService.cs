using System.Net;
using System.Security.Claims;
using UsersService.Core.Common.Dtos;
using UsersService.Core.RequestHandlers.Users.v1.Common.Dtos;
using UsersService.Core.RequestHandlers.Users.v1.Common.Responses;

namespace UsersService.Core.Utils.JwtAuthService;

/// <summary>
/// Service for working with JWT Authentication and Authorization
/// </summary>
public interface IJwtAuthService
{
    /// <summary>
    /// Generates an access token for a user and his/her role
    /// </summary>
    /// <param name="userId">The user ID to generate access token for</param>
    /// <param name="userRoles">User roles in the app</param>
    /// <param name="deviceId">User's device ID</param>
    /// <returns>The Task that represents the asynchronous operation,
    /// containing a Tuple of new encrypted access token and its expiration date</returns>
    public (string token, DateTime expirationDate) GenerateAccessToken(Guid userId, List<string> userRoles,
        Guid deviceId);

    /// <summary>
    /// Generates a refresh token for a user and device ID
    /// </summary>
    /// <param name="userId">The user ID to generate access token for</param>
    /// <param name="deviceId">A device ID</param>
    /// <param name="deviceName">A Device name</param>
    /// <param name="ipAddress">User IP address</param>
    /// <returns>New refresh token</returns>
    public CreateRefreshTokenDto GenerateRefreshToken(Guid userId, Guid deviceId, string deviceName,
        IPAddress? ipAddress);

    /// <summary>
    /// Tries to update refresh token if close to expiration data
    /// </summary>
    /// <returns>Indicator if a refresh token was updated</returns>
    public bool TryUpdateRefreshToken(RefreshTokenData refreshTokenData,
        out UpdateRefreshTokenDto? updateRefreshTokenDto);

    /// <summary>
    /// Generates an update refresh token DTO
    /// </summary>
    /// <returns>Update Refresh Token DTO</returns>
    public UpdateRefreshTokenDto GenerateDataForRefreshTokenUpdate();

    /// <summary>
    /// Gets a claims principal based on provided access token
    /// </summary>
    /// <param name="token">Access token to extract claims principal from</param>
    /// <returns>Claims principal of an access token</returns>
    /// <exception cref="ArgumentException">Access token is invalid</exception>
    public ClaimsPrincipal GetPrincipalFromToken(string token);
}