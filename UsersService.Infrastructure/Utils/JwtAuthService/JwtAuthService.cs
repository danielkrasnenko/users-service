using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SharedKernel.AppSettings;
using SharedKernel.Exceptions.Base;
using SharedKernel.Services.AppClock;
using SharedKernel.Services.BasicJwtAuthService;
using UsersService.Core.Common.Dtos;
using UsersService.Core.RequestHandlers.Users.v1.Common.Dtos;
using UsersService.Core.Utils.JwtAuthService;
using UsersService.Domain.Entities;

namespace UsersService.Infrastructure.Utils.JwtAuthService;

/// <summary>
/// Service for dealing with JWT in the app
/// </summary>
public class JwtAuthService : IJwtAuthService
{
    private readonly JwtAuthSettings _authSettings;

    private readonly IAppClock _appClock;

    public JwtAuthService(IOptions<JwtAuthSettings> jwtAuthOptions, IAppClock appClock)
    {
        _authSettings = jwtAuthOptions.Value;
        _appClock = appClock;
    }

    /// <summary>
    /// Generates an access token for a user and his/her role
    /// </summary>
    /// <param name="user">The user to generate access token for</param>
    /// <returns>The Task that represents the asynchronous operation,
    /// containing a Tuple of new encrypted access token and its expiration date</returns>
    /// <exception cref="BaseArgumentException">User does not have a role</exception>
    public (string token, DateTime expirationDate) GenerateAccessToken(UserDto user)
    {
        var claims = BuildUserClaims(user);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            SigningCredentials = SigningCredentials,
            Issuer = _authSettings.Issuer,
            Audience = _authSettings.Audience,
            Expires = _appClock.CurrentTimestamp.AddMinutes(_authSettings.AccessTokenExpirationInMin)
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var newToken = tokenHandler.CreateToken(tokenDescriptor);
        var serializedToken = tokenHandler.WriteToken(newToken);
        
        return (serializedToken, newToken.ValidTo);
    }

    /// <summary>
    /// Generates a refresh token for a user and device ID
    /// </summary>
    /// <param name="userId">The user ID to generate access token for</param>
    /// <param name="deviceId">A device ID</param>
    /// <param name="deviceName">A Device name</param>
    /// <param name="locationName">User location name</param>
    /// <param name="ipAddress">User IP address</param>
    /// <returns>New refresh token</returns>
    public CreateRefreshTokenDto GenerateRefreshToken(Guid userId, Guid deviceId, string deviceName,
        string locationName, IPAddress ipAddress)
    {
        var timestamp = _appClock.CurrentTimestamp;

        return new CreateRefreshTokenDto
        {
            Value = GenerateRefreshTokenValue(),
            ExpirationDate = _appClock.CurrentTimestamp.AddMinutes(_authSettings.RefreshTokenExpirationInMin),
            DeviceId = deviceId,
            DeviceName = deviceName,
            LocationName = locationName,
            IpAddress = ipAddress,
            UserId = userId,
            CreatedAt = timestamp,
            LastModifiedAt = timestamp
        };
    }

    /// <summary>
    /// Generates an update refresh token DTO
    /// </summary>
    /// <returns>Update Refresh Token DTO</returns>
    public UpdateRefreshTokenDto GenerateDataForRefreshTokenUpdate()
    {
        var timestamp = _appClock.CurrentTimestamp;

        return new UpdateRefreshTokenDto
        {
            Value = GenerateRefreshTokenValue(),
            ExpirationDate = timestamp.AddMinutes(_authSettings.RefreshTokenExpirationInMin),
            LastModifiedAt = timestamp
        };
    }

    /// <summary>
    /// Gets a claims principal based on provided access token
    /// </summary>
    /// <param name="token">Access token to extract claims principal from</param>
    /// <returns>Claims principal of an access token</returns>
    /// <exception cref="BaseArgumentException">Access token is invalid</exception>
    public ClaimsPrincipal GetPrincipalFromToken(string token)
    {
        var tokenHandler = new JwtSecurityTokenHandler();

        var parameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = false,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = BasicJwtAuthService.GetSymmetricSecurityKey(_authSettings.Secret)
        };

        try
        {
            var principal = tokenHandler.ValidateToken(token, parameters, out var securityToken);
            ValidateSecurityToken(securityToken);

            return principal;
        }
        catch (Exception e)
        {
            throw new BaseArgumentException($"JWT validation failed: {e.Message}");
        }
    }

    private string GenerateRefreshTokenValue()
    {
        var randomNumber = new byte[30];

        using var randomNumberGenerator = RandomNumberGenerator.Create();

        randomNumberGenerator.GetBytes(randomNumber);
        return Convert.ToBase64String(randomNumber);
    }

    private SigningCredentials SigningCredentials => new (BasicJwtAuthService.GetSymmetricSecurityKey(_authSettings.Secret), JwtAuthSettings.SecurityAlgorithm);

    private List<Claim> BuildUserClaims(UserDto user)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(JwtRegisteredClaimNames.AuthTime, _appClock.CurrentTimestamp.ToString(CultureInfo.InvariantCulture)),
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Name, user.Name)
        };
        
        foreach (var role in user.Roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        return claims;
    }

    private void ValidateSecurityToken(SecurityToken? securityToken)
    {
        if (securityToken is not JwtSecurityToken jwtSecurityToken
            || !jwtSecurityToken.Header.Alg.Equals(JwtAuthSettings.SecurityAlgorithm, StringComparison.InvariantCultureIgnoreCase))
        {
            throw new BaseArgumentException("JWT validation failed");
        }
    }
}