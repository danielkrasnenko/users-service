using MediatR;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.ConfirmEmail;

public class ConfirmEmailCommand : IRequest
{
    public string ConfirmationCode { get; set; } = string.Empty;
}