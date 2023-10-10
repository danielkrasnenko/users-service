using MediatR;
using SharedKernel.Utils.Extensions;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.ResetPasswordByEmail;

public class ResetPasswordByEmailCommand : IRequest
{
    private string _email = string.Empty;
    public string Email
    {
        get => _email;
        set => _email = value.NormalizeEmail();
    }

    public string ConfirmationCode { get; set; } = string.Empty;
    
    public string NewPassword { get; set; } = string.Empty;

    public string ConfirmNewPassword { get; set; } = string.Empty;
}