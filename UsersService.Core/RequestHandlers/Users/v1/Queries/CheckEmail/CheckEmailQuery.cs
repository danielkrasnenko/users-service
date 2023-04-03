using MediatR;

namespace UsersService.Core.RequestHandlers.Users.v1.Queries.CheckEmail;

public class CheckEmailQuery : IRequest<CheckEmailResponse>
{
    public string Email { get; set; } = string.Empty;
}