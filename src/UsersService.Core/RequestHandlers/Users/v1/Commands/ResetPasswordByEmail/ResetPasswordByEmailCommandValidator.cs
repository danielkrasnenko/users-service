using FluentValidation;
using UsersService.Core.Helpers;
using UsersService.Core.Resources.Validators;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.ResetPasswordByEmail;

public class ResetPasswordByEmailCommandValidator : AbstractValidator<ResetPasswordByEmailCommand>
{
    public ResetPasswordByEmailCommandValidator()
    {
        RuleFor(c => c.Email).ValidateEmail();
        
        RuleFor(c => c.ConfirmationCode).ValidateConfirmationCode();
        
        RuleFor(c => c.NewPassword).ValidatePassword();

        RuleFor(c => c.ConfirmNewPassword)
            .Equal(c => c.NewPassword).WithMessage(ValidatorResources.PasswordsMismatch);

        RuleFor(c => c.DeviceId).ValidateId();

        RuleFor(c => c.DeviceName).ValidateDeviceName();
    }
}