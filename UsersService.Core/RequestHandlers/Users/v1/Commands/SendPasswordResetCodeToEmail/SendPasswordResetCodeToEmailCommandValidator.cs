using FluentValidation;
using UsersService.Core.Helpers;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.SendPasswordResetCodeToEmail;

public class SendPasswordResetCodeToEmailCommandValidator : AbstractValidator<SendPasswordResetCodeToEmailCommand>
{
    public SendPasswordResetCodeToEmailCommandValidator()
    {
        RuleFor(c => c.Email).ValidateEmail();
    }
}