using FluentValidation;
using UsersService.Core.Helpers;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.ChangePhoneNumber;

public class ChangePhoneNumberCommandValidator : AbstractValidator<ChangePhoneNumberCommand>
{
    public ChangePhoneNumberCommandValidator()
    {
        RuleFor(c => c.NewPhoneNumber).ValidatePhoneNumber();

        RuleFor(c => c.ConfirmationCode).ValidateConfirmationCode();
    }
}