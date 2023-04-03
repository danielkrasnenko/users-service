using MediatR;
using UsersService.Domain.Enums;

namespace UsersService.Core.RequestHandlers.Users.v1.Queries.GetExternalAuthServiceUserInfo;

public class GetExternalAuthServiceUserInfoQuery : IRequest<GetExternalAuthServiceUserInfoResponse>
{
    public ExternalAuthService ExternalAuthService { get; set; }

    public string AuthorizationCode { get; set; } = string.Empty;
}