using UsersService.Core.Services.GoogleAuthService;

namespace UsersService.Infrastructure.Services.GoogleAuthService;

/// <summary>
/// User information from Google
/// </summary>
public class GoogleUserInfo : IGoogleUserInfo
{
    public string Id { get; set; } = string.Empty;
    
    public string Name { get; set; } = string.Empty;
    
    public string Email { get; set; } = string.Empty;
}