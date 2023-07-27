namespace UsersService.Core.Utils.FacebookAuthService;

/// <summary>
/// Service for working with Facebook's external auth service
/// </summary>
public interface IFacebookAuthService
{
    Task<IFacebookUserInfo> GetUserInfoAsync(string code);
}