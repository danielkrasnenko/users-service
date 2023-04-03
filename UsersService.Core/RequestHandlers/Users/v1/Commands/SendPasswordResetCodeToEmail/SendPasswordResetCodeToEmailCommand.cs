using MediatR;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.SendPasswordResetCodeToEmail;

public class SendPasswordResetCodeToEmailCommand : IRequest
{
    public string Email { get; set; } = string.Empty;
}