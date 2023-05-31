using FluentValidation;
using UsersService.Core.Helpers;
using UsersService.Domain.EntityConfigurationConstants;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.LoginUserByPhoneNumber;

public class LoginUserByPhoneNumberCommandValidator : AbstractValidator<LoginUserByPhoneNumberCommand>
{
    public LoginUserByPhoneNumberCommandValidator()
    {
        RuleFor(c => c.PhoneNumber).ValidatePhoneNumber();
        
        RuleFor(c => c.Password).ValidatePassword();

        RuleFor(c => c.DeviceId).ValidateId();

        RuleFor(c => c.DeviceName).ValidateString(RefreshTokenConfigurationConstants.DeviceNameMaxLength);

        RuleFor(c => c.LocationName).ValidateString(RefreshTokenConfigurationConstants.LocationNameMaxLength);

        RuleFor(c => c.IpAddress).ValidateIpAddress();
    }
}