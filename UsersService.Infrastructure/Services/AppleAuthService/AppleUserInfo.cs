using UsersService.Core.Services.AppleAuthService;

namespace UsersService.Infrastructure.Services.AppleAuthService;

public class AppleUserInfo : IAppleUserInfo
{
    public string Id { get; set; } = string.Empty;
    
    public string? Email { get; set; }
}