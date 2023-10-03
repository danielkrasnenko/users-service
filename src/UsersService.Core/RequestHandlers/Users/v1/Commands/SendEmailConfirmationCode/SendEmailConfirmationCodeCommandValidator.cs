using FluentValidation;
using UsersService.Core.Helpers;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.SendEmailConfirmationCode;

public class SendEmailConfirmationCodeCommandValidator : AbstractValidator<SendEmailConfirmationCodeCommand>
{
    public SendEmailConfirmationCodeCommandValidator()
    {
        RuleFor(c => c.Email).ValidateEmail();
    }
}