using UsersService.Core.Services.ExternalAuthServicesManager;

namespace UsersService.Core.Services.GoogleAuthService;

public interface IGoogleUserInfo : IExternalAuthServiceUserInfo
{
    public string Name { get; set; }
    
    public new string Email { get; set; }
}