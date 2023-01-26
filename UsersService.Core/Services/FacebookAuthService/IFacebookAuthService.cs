using UsersService.Core.Services.ExternalAuthServicesManager;

namespace UsersService.Core.Services.FacebookAuthService;

/// <summary>
/// Service for working with Facebook external auth service
/// </summary>
public interface IFacebookAuthService
{
    Task<IExternalAuthServiceUserInfo> GetUserInfoAsync(string accessToken);
}