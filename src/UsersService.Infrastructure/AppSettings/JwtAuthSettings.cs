using SharedKernel.Services.BasicJwtAuthService.AppSettings;
using SharedKernel.Utils.Extensions;

namespace UsersService.Infrastructure.AppSettings;

/// <summary>
/// JWT settings for Authentication and Authorization
/// </summary>
public class JwtAuthSettings : BasicJwtAuthSettings
{
    private string _privateKeyHexStr = null!;
    public string PrivateKeyHexStr
    {
        get => _privateKeyHexStr;
        init
        {
            PrivateKey = value.ConvertHexToBytes();
            _privateKeyHexStr = value;
        }
    }

    public byte[] PrivateKey { get; init; } = null!;

    public int AccessTokenExpirationInSeconds { get; init; }

    public int RefreshTokenExpirationInDays { get; init; }

    public int RefreshTokenUpdateThresholdInDays { get; init; }
}