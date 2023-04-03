using MediatR;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.BlockUser;

public class BlockUserCommand : IRequest
{
    public Guid UserForBlockingId { get; set; }
}