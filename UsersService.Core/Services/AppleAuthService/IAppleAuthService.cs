namespace UsersService.Core.Services.AppleAuthService;

/// <summary>
/// Service for working with Apple's external auth service
/// </summary>
public interface IAppleAuthService
{
    Task<IAppleUserInfo> GetUserInfoAsync(string code);
}