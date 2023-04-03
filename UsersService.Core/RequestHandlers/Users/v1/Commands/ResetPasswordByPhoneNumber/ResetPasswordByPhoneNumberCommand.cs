using MediatR;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.ResetPasswordByPhoneNumber;

public class ResetPasswordByPhoneNumberCommand : IRequest
{
    public string PhoneNumber { get; set; } = string.Empty;

    public string ConfirmationCode { get; set; } = string.Empty;

    public string NewPassword { get; set; } = string.Empty;

    public string ConfirmPassword { get; set; } = string.Empty;
}