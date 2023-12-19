using FluentValidation;
using UsersService.Core.Helpers;
using UsersService.Core.Resources.Validators;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.ResetPasswordByPhoneNumber;

public class ResetPasswordByPhoneNumberCommandValidator : AbstractValidator<ResetPasswordByPhoneNumberCommand>
{
    public ResetPasswordByPhoneNumberCommandValidator()
    {
        RuleFor(c => c.PhoneNumber).ValidatePhoneNumber();

        RuleFor(c => c.ConfirmationCode).ValidateConfirmationCode();
        
        RuleFor(c => c.NewPassword).ValidatePassword();

        RuleFor(c => c.ConfirmNewPassword)
            .Equal(c => c.NewPassword).WithMessage(ValidatorResources.PasswordsMismatch);

        RuleFor(c => c.DeviceId).ValidateId();

        RuleFor(c => c.DeviceName).ValidateDeviceName();
    }
}