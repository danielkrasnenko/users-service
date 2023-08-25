using MediatR;
using SharedKernel.Utils.Extensions;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.ChangeEmail;

public class ChangeEmailCommand : IRequest
{
    private string _newEmail = string.Empty;
    public string NewEmail
    {
        get => _newEmail;
        set => _newEmail = value.NormalizeEmail();
    }

    public string ConfirmationCode { get; set; } = string.Empty;
}