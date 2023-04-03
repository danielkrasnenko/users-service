using Google.Apis.Auth.OAuth2;
using Google.Apis.Auth.OAuth2.Flows;
using Google.Apis.Auth.OAuth2.Responses;
using Google.Apis.Oauth2.v2;
using Google.Apis.Services;
using Microsoft.Extensions.Options;
using UsersService.Core.Services.GoogleAuthService;
using UsersService.Infrastructure.AppSettings;

namespace UsersService.Infrastructure.Services.GoogleAuthService;

/// <summary>
/// A service for authentication via Google
/// </summary>
public class GoogleAuthService : IGoogleAuthService
{
    private const string User = "user";
    
    private readonly GoogleSettings _googleSettings;

    public GoogleAuthService(IOptions<GoogleSettings> googleSettings)
    {
        _googleSettings = googleSettings.Value;
    }
    
    public async Task<IGoogleUserInfo> GetUserInfoAsync(string code)
    {
        var flow = CreateGoogleAuthorizationCodeFlow();

        var response = await flow.ExchangeCodeForTokenAsync(User, code, _googleSettings.RedirectUri, CancellationToken.None);

        var userInfo = await GetOAuthUserInfoAsync(response.AccessToken);

        return new GoogleUserInfo
        {
            Id = userInfo.Id,
            Name = userInfo.Name,
            Email = userInfo.Email
        };
    }

    private Task<Google.Apis.Oauth2.v2.Data.Userinfo> GetOAuthUserInfoAsync(string accessToken)
    {
        var token = new TokenResponse { AccessToken = accessToken };

        var cred = new UserCredential(CreateGoogleAuthorizationCodeFlow(), User, token);

        var oauth2Service = new Oauth2Service(new BaseClientService.Initializer { HttpClientInitializer = cred });
        var request = oauth2Service.Userinfo.Get();
        request.Fields = "*";

        return request.ExecuteAsync();
    }

    private GoogleAuthorizationCodeFlow CreateGoogleAuthorizationCodeFlow()
    {
        return new GoogleAuthorizationCodeFlow(new GoogleAuthorizationCodeFlow.Initializer
        {
            ClientSecrets = new ClientSecrets
            {
                ClientId = _googleSettings.ClientId,
                ClientSecret = _googleSettings.ClientSecret
            }
        });
    }
}