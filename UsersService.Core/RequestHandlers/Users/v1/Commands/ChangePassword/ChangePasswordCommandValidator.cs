using FluentValidation;
using UsersService.Core.Helpers;
using UsersService.Core.Resources.Users;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.ChangePassword;

public class ChangePasswordCommandValidator : AbstractValidator<ChangePasswordCommand>
{
    public ChangePasswordCommandValidator()
    {
        RuleFor(c => c.CurrentPassword).ValidatePassword();
        
        RuleFor(c => c.NewPassword).ValidatePassword();

        RuleFor(c => c.ConfirmPassword)
            .Equal(c => c.NewPassword).WithMessage(UserResources.DataIsInvalid);
    }
}