using FluentValidation;
using UsersService.Core.Helpers;
using UsersService.Domain.EntityConfigurationConstants;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.LoginUserByEmail;

public class LoginUserByEmailCommandValidator : AbstractValidator<LoginUserByEmailCommand>
{
    public LoginUserByEmailCommandValidator()
    {
        RuleFor(c => c.Email).ValidateEmail();

        RuleFor(c => c.Password).ValidatePassword();

        RuleFor(c => c.DeviceId).ValidateId();

        RuleFor(c => c.DeviceName).ValidateString(RefreshTokenConfigurationConstants.DeviceNameMaxLength);

        RuleFor(c => c.LocationName).ValidateString(RefreshTokenConfigurationConstants.LocationNameMaxLength);

        RuleFor(c => c.IpAddress).ValidateIpAddress();
    }
}