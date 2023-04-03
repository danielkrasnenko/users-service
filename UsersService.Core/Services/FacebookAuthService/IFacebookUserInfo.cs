using UsersService.Core.Services.ExternalAuthServicesManager;

namespace UsersService.Core.Services.FacebookAuthService;

public interface IFacebookUserInfo : IExternalAuthServiceUserInfo
{
    public string Name { get; set; }
    
    public new string Email { get; set; }
}