using UsersService.Core.Mappings;
using UsersService.Domain.Entities;
using UsersService.Domain.Enums;

namespace UsersService.Core.RequestHandlers.Users.v1.Common.Dtos;

public class UserLoginDto : IMapFrom<AppUserLogin>
{
    public ExternalAuthService ExternalAuthService { get; set; }
    
    public string LoginProvider { get; set; } = string.Empty;
    
    public string ProviderKey { get; set; } = string.Empty;
    
    public string ProviderDisplayName { get; set; } = string.Empty;
}