using FluentValidation;
using SharedKernel.EntityConfigurationConstants;
using UsersService.Core.Helpers;
using UsersService.Core.Resources.Users;
using UsersService.Domain.EntityConfigurationConstants;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.RegisterUser;

public class RegisterUserCommandValidator : AbstractValidator<RegisterUserCommand>
{
    public RegisterUserCommandValidator()
    {
        RuleFor(c => c.Name).ValidateString(CommonConfigurationConstants.NameMaxLength);

        RuleFor(c => c.Email).Cascade(CascadeMode.Stop).ValidateEmail();

        RuleFor(c => c.PhoneNumber).ValidatePhoneNumber();

        RuleFor(c => c.Language).ValidateLanguage();

        RuleFor(c => c.PhoneNumberConfirmationCode).ValidateConfirmationCode();
        
        RuleFor(c => c.Password).ValidatePassword(c =>
            c.ExternalAuthService is null && c.AuthorizationCode is null);

        RuleFor(c => c.ConfirmPassword)
            .Equal(c => c.Password).WithMessage(UserResources.DataIsInvalid)
            .When(c => c.Password is not null);

        RuleFor(c => c.ExternalAuthService).ValidateExternalAuthService(c => c.AuthorizationCode is not null);

        RuleFor(c => c.AuthorizationCode).ValidateAuthorizationCode(c => c.ExternalAuthService is not null);

        RuleFor(c => c.DeviceId).ValidateId();

        RuleFor(c => c.DeviceName).ValidateString(RefreshTokenConfigurationConstants.DeviceNameMaxLength);

        RuleFor(c => c.LocationName).ValidateString(RefreshTokenConfigurationConstants.LocationNameMaxLength);

        RuleFor(c => c.IpAddress).ValidateIpAddress();
    }
}