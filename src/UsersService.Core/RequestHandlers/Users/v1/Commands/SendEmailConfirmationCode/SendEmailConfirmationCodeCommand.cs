using MediatR;
using SharedKernel.Utils.Extensions;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.SendEmailConfirmationCode;

public class SendEmailConfirmationCodeCommand : IRequest<string>
{
    private string _email = string.Empty;
    public string Email
    {
        get => _email;
        set => _email = value.NormalizeEmail();
    }
}