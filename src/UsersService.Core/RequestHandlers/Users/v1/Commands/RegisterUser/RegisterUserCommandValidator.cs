using FluentValidation;
using UsersService.Core.Helpers;
using UsersService.Core.Resources.Validators;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.RegisterUser;

public class RegisterUserCommandValidator : AbstractValidator<RegisterUserCommand>
{
    public RegisterUserCommandValidator()
    {
        RuleFor(c => c.Name).ValidateName();

        RuleFor(c => c.Email).Cascade(CascadeMode.Stop).ValidateEmail();

        RuleFor(c => c.PhoneNumber).ValidatePhoneNumber();

        RuleFor(c => c.Language).ValidateLanguage();

        RuleFor(c => c.PhoneNumberConfirmationCode).ValidateConfirmationCode();

        RuleFor(c => c.Password).ValidatePassword(c =>
            c.ExternalAuthService is null && c.AuthorizationCode is null);

        RuleFor(c => c.ConfirmPassword)
            .Equal(c => c.Password).WithMessage(ValidatorResources.PasswordsMismatch)
            .When(c => c.Password is not null);

        RuleFor(c => c.ExternalAuthService).ValidateExternalAuthService(c => c.AuthorizationCode is not null);

        RuleFor(c => c.AuthorizationCode).ValidateAuthorizationCode(c => c.ExternalAuthService is not null);

        RuleFor(c => c.DeviceId).ValidateId();

        RuleFor(c => c.DeviceName).ValidateDeviceName();

        RuleFor(c => c.LocationName).ValidateLocationName();
    }
}