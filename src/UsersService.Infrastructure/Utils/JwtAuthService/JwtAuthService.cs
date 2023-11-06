using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SharedKernel.AppSettings;
using SharedKernel.Exceptions.Web;
using SharedKernel.Services.AppClock;
using SharedKernel.Services.BasicJwtAuthService;
using SharedKernel.Types;
using UsersService.Core.Common.Dtos;
using UsersService.Core.RequestHandlers.Users.v1.Common.Dtos;
using UsersService.Core.Resources.Users;
using UsersService.Core.Utils.JwtAuthService;

namespace UsersService.Infrastructure.Utils.JwtAuthService;

/// <summary>
/// Service for dealing with JWT in the app
/// </summary>
public class JwtAuthService : BasicJwtAuthService, IJwtAuthService
{
    private readonly JwtAuthSettings _authSettings;

    private readonly IAppClock _appClock;

    public JwtAuthService(IOptions<JwtAuthSettings> jwtAuthOptions, IAppClock appClock) : base(jwtAuthOptions)
    {
        _authSettings = jwtAuthOptions.Value;
        _appClock = appClock;
    }

    public (string token, DateTime expirationDate) GenerateAccessToken(Guid userId,
        List<string> userRoles, Guid deviceId)
    {
        var claims = BuildUserClaims(userId, userRoles, deviceId);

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

    public CreateRefreshTokenDto GenerateRefreshToken(Guid userId, Guid deviceId, string deviceName,
        string locationName, IPAddress? ipAddress)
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

    public ClaimsPrincipal GetPrincipalFromToken(string token)
    {
        var tokenHandler = new JwtSecurityTokenHandler();

        var parameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = _authSettings.Issuer,
            ValidateAudience = true,
            ValidAudience = _authSettings.Audience,
            ValidateLifetime = false,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = BasicJwtAuthService.GetSymmetricSecurityKey(_authSettings.Secret)
        };

        try
        {
            var principal = tokenHandler.ValidateToken(token, parameters, out _);

            return principal;
        }
        catch (Exception)
        {
            throw new BadRequestException(UserResources.JwtValidationFailed);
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

    private IEnumerable<Claim> BuildUserClaims(Guid userId, List<string> userRoles, Guid deviceId)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(JwtRegisteredClaimNames.AuthTime, _appClock.CurrentTimestamp.ToString(CultureInfo.InvariantCulture)),
            new(ClaimTypes.NameIdentifier, userId.ToString()),
            new(JwtCustomClaimName.DeviceIdClaimName, deviceId.ToString())
        };

        foreach (var role in userRoles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        return claims;
    }
}