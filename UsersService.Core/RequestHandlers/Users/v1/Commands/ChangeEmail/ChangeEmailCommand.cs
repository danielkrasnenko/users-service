using MediatR;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.ChangeEmail;

public class ChangeEmailCommand : IRequest
{
    public string NewEmail { get; set; } = string.Empty;

    public string ConfirmationCode { get; set; } = string.Empty;
}