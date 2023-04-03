using MediatR;

namespace UsersService.Core.RequestHandlers.Users.v1.Queries.CheckUser;

public class CheckUserQuery : IRequest<CheckUserResponse>
{
    public Guid UserId { get; set; }
}