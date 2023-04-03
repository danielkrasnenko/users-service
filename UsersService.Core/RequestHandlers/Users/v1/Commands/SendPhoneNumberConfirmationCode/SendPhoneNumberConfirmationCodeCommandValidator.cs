using FluentValidation;
using UsersService.Core.Helpers;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.SendPhoneNumberConfirmationCode;

public class SendPhoneNumberConfirmationCodeCommandValidator : AbstractValidator<SendPhoneNumberConfirmationCodeCommand>
{
    public SendPhoneNumberConfirmationCodeCommandValidator()
    {
        RuleFor(c => c.PhoneNumber).ValidatePhoneNumber();
    }
}