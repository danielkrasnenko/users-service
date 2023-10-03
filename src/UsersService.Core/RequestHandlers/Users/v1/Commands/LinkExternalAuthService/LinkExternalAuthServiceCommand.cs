using MediatR;
using UsersService.Domain.Enums;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.LinkExternalAuthService;

public class LinkExternalAuthServiceCommand : IRequest
{
    public ExternalAuthService ExternalAuthService { get; set; }

    public string AuthorizationCode { get; set; } = string.Empty;
}