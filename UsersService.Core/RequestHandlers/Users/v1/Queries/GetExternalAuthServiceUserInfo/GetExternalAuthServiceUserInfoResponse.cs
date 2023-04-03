using UsersService.Core.Mappings;
using UsersService.Core.Services.ExternalAuthServicesManager;

namespace UsersService.Core.RequestHandlers.Users.v1.Queries.GetExternalAuthServiceUserInfo;

public class GetExternalAuthServiceUserInfoResponse : IMapFrom<IExternalAuthServiceUserInfo>
{
    public string Id { get; set; } = string.Empty;

    public string? Email { get; set; } = string.Empty;
}