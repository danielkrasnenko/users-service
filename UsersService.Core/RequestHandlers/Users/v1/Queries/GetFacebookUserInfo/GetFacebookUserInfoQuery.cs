using MediatR;
using UsersService.Core.Utils.FacebookAuthService;

namespace UsersService.Core.RequestHandlers.Users.v1.Queries.GetFacebookUserInfo;

public class GetFacebookUserInfoQuery : IRequest<IFacebookUserInfo>
{
    public string AuthorizationCode { get; set; } = string.Empty;
}