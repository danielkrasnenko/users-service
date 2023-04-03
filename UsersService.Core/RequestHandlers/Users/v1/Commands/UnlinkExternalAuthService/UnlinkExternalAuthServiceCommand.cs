using MediatR;
using UsersService.Domain.Enums;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.UnlinkExternalAuthService;

public class UnlinkExternalAuthServiceCommand : IRequest
{
    public ExternalAuthService ExternalAuthService { get; set; }
}