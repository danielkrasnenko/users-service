using UsersService.Core.Mappings;
using UsersService.Domain.Entities;
using UsersService.Domain.Enums;

namespace UsersService.Core.RequestHandlers.Users.v1.Common.Responses;

public class GetExternalAuthServiceResponse : IMapFrom<AppUserLogin>
{
    public ExternalAuthService ExternalAuthService { get; set; }
    
    public string ProviderDisplayName { get; set; } = string.Empty;
}