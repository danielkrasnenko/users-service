using MediatR;
using UsersService.Core.Utils.GoogleAuthService;

namespace UsersService.Core.RequestHandlers.Users.v1.Queries.GetGoogleUserInfo;

public class GetGoogleUserInfoQuery : IRequest<IGoogleUserInfo>
{
    public string AuthorizationCode { get; set; } = string.Empty;
}