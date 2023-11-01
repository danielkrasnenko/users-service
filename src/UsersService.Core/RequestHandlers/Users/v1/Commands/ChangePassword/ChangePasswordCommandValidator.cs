using FluentValidation;
using UsersService.Core.Helpers;
using UsersService.Core.Resources.Validators;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.ChangePassword;

public class ChangePasswordCommandValidator : AbstractValidator<ChangePasswordCommand>
{
    public ChangePasswordCommandValidator()
    {
        RuleFor(c => c.CurrentPassword).ValidatePassword();

        RuleFor(c => c.NewPassword).ValidatePassword();

        RuleFor(c => c.ConfirmNewPassword)
            .Equal(c => c.NewPassword).WithMessage(ValidatorResources.PasswordsMismatch);
    }
}