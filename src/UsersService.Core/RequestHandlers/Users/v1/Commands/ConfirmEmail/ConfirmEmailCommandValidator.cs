using FluentValidation;
using UsersService.Core.Helpers;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.ConfirmEmail;

public class ConfirmEmailCommandValidator : AbstractValidator<ConfirmEmailCommand>
{
    public ConfirmEmailCommandValidator()
    {
        RuleFor(c => c.ConfirmationCode).ValidateConfirmationCode();
    }
}