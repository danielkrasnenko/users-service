using Microsoft.Extensions.Options;
using SharedKernel.Services.HttpService;
using UsersService.Core.Utils.FacebookAuthService;
using UsersService.Infrastructure.AppSettings;

namespace UsersService.Infrastructure.Utils.FacebookAuthService;

/// <summary>
/// A service for authentication via Facebook
/// </summary>
public class FacebookAuthService : IFacebookAuthService
{
    private const string UserInfoUrl = "https://graph.facebook.com/v9.0/me?fields=id,first_name,last_name,email";
    
    private readonly IHttpService _httpService;

    private readonly FacebookSettings _facebookSettings;

    public FacebookAuthService(IHttpService httpService, IOptions<FacebookSettings> facebookSettings)
    {
        _httpService = httpService;
        _facebookSettings = facebookSettings.Value;
    }
    
    public async Task<IFacebookUserInfo> GetUserInfoAsync(string code)
    {
        var authData = await _httpService.GetAsync<FacebookAuthData>(new Uri(ExchangeCodeForTokenUrl(code)));

        _httpService.SetBearerToken(authData.AccessToken);

        return await _httpService.GetAsync<FacebookUserInfo>(new Uri(UserInfoUrl));
    }
    
    private string ExchangeCodeForTokenUrl(string code) =>
        $"https://graph.facebook.com/v3.2/oauth/access_token?client_id={_facebookSettings.AppId}&redirect_uri={_facebookSettings.RedirectUri}&client_secret={_facebookSettings.AppSecret}&code={code}";
}