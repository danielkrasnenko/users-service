using MediatR;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.AddInviter;

public class AddInviterCommand : IRequest
{
    public Guid InviterId { get; set; }
}