using UsersService.Core.Utils.ExternalAuthServicesManager;

namespace UsersService.Core.Utils.GoogleAuthService;

public interface IGoogleUserInfo : IExternalAuthServiceUserInfo
{
    public string Name { get; set; }
    
    public new string Email { get; set; }
}