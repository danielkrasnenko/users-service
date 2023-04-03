using MediatR;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.ResetPasswordByEmail;

public class ResetPasswordByEmailCommand : IRequest
{
    public string Email { get; set; } = string.Empty;

    public string ConfirmationCode { get; set; } = string.Empty;
    
    public string NewPassword { get; set; } = string.Empty;

    public string ConfirmPassword { get; set; } = string.Empty;
}