using MediatR;
using SharedKernel.Utils.Extensions;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.ResetPasswordByPhoneNumber;

public class ResetPasswordByPhoneNumberCommand : IRequest
{
    private string _phoneNumber = string.Empty;
    public string PhoneNumber
    {
        get => _phoneNumber;
        set => _phoneNumber = value.FormatPhoneNumberForDb();
    }

    public string ConfirmationCode { get; set; } = string.Empty;

    public string NewPassword { get; set; } = string.Empty;

    public string ConfirmPassword { get; set; } = string.Empty;
}