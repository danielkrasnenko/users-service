using MediatR;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.SendEmailConfirmationCode;

public class SendEmailConfirmationCodeCommand : IRequest
{
    public string Email { get; set; } = string.Empty;
}