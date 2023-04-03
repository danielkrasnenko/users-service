using MediatR;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.UnblockUser;

public class UnblockUserCommand : IRequest
{
    public Guid BlockedUserId { get; set; }
}