using UsersService.Core.Services.ExternalAuthServicesManager;

namespace UsersService.Core.Services.GoogleAuthService;

/// <summary>
/// Service for working with Google external auth service
/// </summary>
public interface IGoogleAuthService
{
    Task<IExternalAuthServiceUserInfo> GetUserInfoAsync(string accessToken);
}