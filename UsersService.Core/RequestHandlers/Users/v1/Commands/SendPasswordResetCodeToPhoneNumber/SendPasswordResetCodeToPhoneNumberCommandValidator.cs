using FluentValidation;
using UsersService.Core.Helpers;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.SendPasswordResetCodeToPhoneNumber;

public class SendPasswordResetCodeToPhoneNumberCommandValidator : AbstractValidator<SendPasswordResetCodeToPhoneNumberCommand>
{
    public SendPasswordResetCodeToPhoneNumberCommandValidator()
    {
        RuleFor(c => c.PhoneNumber).ValidatePhoneNumber();
    }
}