using UsersService.Core.Utils.AppleAuthService;

namespace UsersService.Infrastructure.Utils.AppleAuthService;

public class AppleUserInfo : IAppleUserInfo
{
    public string Id { get; set; } = string.Empty;
    
    public string? Email { get; set; }
}