using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using UsersService.Core.Services.AppleAuthService;
using UsersService.Core.Services.HttpService;
using UsersService.Infrastructure.AppSettings;

namespace UsersService.Infrastructure.Services.AppleAuthService;

public class AppleAuthService : IAppleAuthService
{
    private const string AuthorizationUrl = "https://appleid.apple.com/auth/token";
    
    private static ECDsa SecurityKey => ECDsa.Create(ECCurve.NamedCurves.nistP256);

    private readonly IHttpService _httpService;

    private readonly AppleSettings _appleSettings;

    public AppleAuthService(IHttpService httpService, IOptions<AppleSettings> appleSettings)
    {
        _httpService = httpService;
        _appleSettings = appleSettings.Value;
    }
    
    public async Task<IAppleUserInfo> GetUserInfoAsync(string code)
    {
        var body = new List<KeyValuePair<string, string>>
        {
            new("client_id", _appleSettings.ClientId),
            new("client_secret", _appleSettings.ClientSecret),
            new("code", code),
            new("grant_type", "authorization_code"),
            new("redirect_uri", _appleSettings.RedirectUri)
        };

        var content = new FormUrlEncodedContent(body);

        var token = BuildToken();
        
        _httpService.SetBearerToken(token);
        
        var response = await _httpService.PostAsync<AppleCodeValidationResultDto>(AuthorizationUrl, content);

        return DecodeIdToken(response.IdToken);
    }

    private string BuildToken()
    {
        var claims = new Claim[] { new(JwtRegisteredClaimNames.Sub, _appleSettings.ClientId) };
        
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            SigningCredentials = SigningCredentials,
            Issuer = _appleSettings.Issuer,
            Audience = _appleSettings.Audience,
            IssuedAt = new DateTime(_appleSettings.IssuedAt),
            Expires = new DateTime(_appleSettings.Expires)
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var newToken = tokenHandler.CreateJwtSecurityToken(tokenDescriptor);
        return tokenHandler.WriteToken(newToken);
    }

    private SigningCredentials SigningCredentials =>
        new(new ECDsaSecurityKey(SecurityKey)
        {
            KeyId = _appleSettings.ClientSecret
        }, SecurityAlgorithms.EcdsaSha256);

    private static IAppleUserInfo DecodeIdToken(string idToken)
    {
        var handler = new JwtSecurityTokenHandler();
        var token = handler.ReadJwtToken(idToken);

        var userInfo = new AppleUserInfo
        {
            Id = token.Claims.First(c => c.Type == JwtRegisteredClaimNames.Sub).Value,
            Email = token.Claims.First(c => c.Type == JwtRegisteredClaimNames.Email).Value
        };

        if (string.IsNullOrWhiteSpace(userInfo.Email) || (bool.TryParse(token.Claims.First(c => c.Type == "email_verified").Value, out var emailVerified) &&
             !emailVerified))
        {
            userInfo.Email = null;
        }

        return userInfo;
    }
}