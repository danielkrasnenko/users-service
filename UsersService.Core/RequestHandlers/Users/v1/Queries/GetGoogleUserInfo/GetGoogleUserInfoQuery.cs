using MediatR;
using UsersService.Core.Services.GoogleAuthService;

namespace UsersService.Core.RequestHandlers.Users.v1.Queries.GetGoogleUserInfo;

public class GetGoogleUserInfoQuery : IRequest<IGoogleUserInfo>
{
    public string AuthenticationCode { get; set; } = string.Empty;
}