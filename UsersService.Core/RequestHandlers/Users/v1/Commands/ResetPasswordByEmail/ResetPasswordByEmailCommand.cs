using MediatR;
using SharedKernel.Utils.Extensions;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.ResetPasswordByEmail;

public class ResetPasswordByEmailCommand : IRequest
{
    private string _email = string.Empty;
    public string Email
    {
        get => _email;
        set => _email = value.NormalizeForDb(false);
    }

    public string ConfirmationCode { get; set; } = string.Empty;
    
    public string NewPassword { get; set; } = string.Empty;

    public string ConfirmPassword { get; set; } = string.Empty;
}