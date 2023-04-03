using MediatR;
using UsersService.Core.Services.AppleAuthService;

namespace UsersService.Core.RequestHandlers.Users.v1.Queries.GetAppleUserInfo;

public class GetAppleUserInfoQuery : IRequest<IAppleUserInfo>
{
    public string AuthenticationCode { get; set; } = string.Empty;
}