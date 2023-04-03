namespace UsersService.Core.Services.GoogleAuthService;

/// <summary>
/// Service for working with Google's external auth service
/// </summary>
public interface IGoogleAuthService
{
    Task<IGoogleUserInfo> GetUserInfoAsync(string code);
}