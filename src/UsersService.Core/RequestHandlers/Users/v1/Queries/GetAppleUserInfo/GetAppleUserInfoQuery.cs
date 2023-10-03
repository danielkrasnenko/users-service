using MediatR;
using UsersService.Core.Utils.AppleAuthService;

namespace UsersService.Core.RequestHandlers.Users.v1.Queries.GetAppleUserInfo;

public class GetAppleUserInfoQuery : IRequest<IAppleUserInfo>
{
    public string AuthorizationCode { get; set; } = string.Empty;
}