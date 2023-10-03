using UsersService.Core.Utils.ExternalAuthServicesManager;

namespace UsersService.Core.Utils.FacebookAuthService;

public interface IFacebookUserInfo : IExternalAuthServiceUserInfo
{
    public string Name { get; set; }
    
    public new string Email { get; set; }
}