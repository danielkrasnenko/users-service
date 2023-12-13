using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using ScottBrady.IdentityModel.Tokens;
using SharedKernel.Exceptions.Web;
using SharedKernel.Services.AppClock;
using SharedKernel.Services.BasicJwtAuthService;
using SharedKernel.Types;
using UsersService.Core.Common.Dtos;
using UsersService.Core.RequestHandlers.Users.v1.Common.Dtos;
using UsersService.Core.RequestHandlers.Users.v1.Common.Responses;
using UsersService.Core.Resources.Users;
using UsersService.Core.Utils.JwtAuthService;
using UsersService.Infrastructure.AppSettings;

namespace UsersService.Infrastructure.Utils.JwtAuthService;

/// <summary>
/// Service for dealing with JWT in the app
/// </summary>
public class JwtAuthService : BasicJwtAuthService, IJwtAuthService
{
    private readonly JwtAuthSettings _jwtAuthSettings;

    private readonly IAppClock _appClock;

    public JwtAuthService(IOptions<JwtAuthSettings> jwtAuthOptions, IAppClock appClock) : base(jwtAuthOptions)
    {
        _jwtAuthSettings = jwtAuthOptions.Value;
        _appClock = appClock;
    }

    public (string token, DateTime expirationDate) GenerateAccessToken(Guid userId,
        List<string> userRoles, Guid deviceId)
    {
        var claims = BuildUserClaims(userId, userRoles, deviceId);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Issuer = _jwtAuthSettings.Issuer,
            Audience = _jwtAuthSettings.Audience,
            Subject = new ClaimsIdentity(claims),
            SigningCredentials = new SigningCredentials(
                new EdDsaSecurityKey(EdDsa.Create(new EdDsaParameters(Curve)
                {
                    D = _jwtAuthSettings.PrivateKey,
                    X = _jwtAuthSettings.PublicKey
                })),
                SecurityAlgorithm),
            Expires = DateTime.UtcNow.AddSeconds(_jwtAuthSettings.AccessTokenExpirationInSeconds)
        };

        var tokenHandler = new JwtSecurityTokenHandler();

        var newToken = tokenHandler.CreateToken(tokenDescriptor);

        var serializedToken = tokenHandler.WriteToken(newToken);

        return (serializedToken, newToken.ValidTo);
    }

    public CreateRefreshTokenDto GenerateRefreshToken(Guid userId, Guid deviceId, string deviceName,
        IPAddress? ipAddress)
    {
        var timestamp = _appClock.CurrentTimestamp;

        return new CreateRefreshTokenDto
        {
            Value = GenerateRefreshTokenValue(),
            ExpirationDate = _appClock.CurrentTimestamp.AddDays(_jwtAuthSettings.RefreshTokenExpirationInDays),
            DeviceId = deviceId,
            DeviceName = deviceName,
            IpAddress = ipAddress,
            UserId = userId,
            CreatedAt = timestamp,
            LastModifiedAt = timestamp
        };
    }

    public bool TryUpdateRefreshToken(RefreshTokenData refreshTokenData, out UpdateRefreshTokenDto? updateRefreshTokenDto)
    {
        var timestamp = _appClock.CurrentTimestamp;

        if (refreshTokenData.ExpirationDate < timestamp.AddDays(_jwtAuthSettings.RefreshTokenUpdateThresholdInDays))
        {
            updateRefreshTokenDto = GenerateDataForRefreshTokenUpdate();

            return true;
        }

        updateRefreshTokenDto = null;

        return false;
    }

    public UpdateRefreshTokenDto GenerateDataForRefreshTokenUpdate()
    {
        var timestamp = _appClock.CurrentTimestamp;

        return new UpdateRefreshTokenDto
        {
            Value = GenerateRefreshTokenValue(),
            ExpirationDate = timestamp.AddDays(_jwtAuthSettings.RefreshTokenExpirationInDays),
            LastModifiedAt = timestamp
        };
    }

    public ClaimsPrincipal GetPrincipalFromToken(string token)
    {
        try
        {
            var principal = ValidateToken(token, validateLifetime: false);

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