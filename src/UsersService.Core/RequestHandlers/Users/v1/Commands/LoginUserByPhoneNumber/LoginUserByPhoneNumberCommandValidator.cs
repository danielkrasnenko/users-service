using FluentValidation;
using UsersService.Core.Helpers;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.LoginUserByPhoneNumber;

public class LoginUserByPhoneNumberCommandValidator : AbstractValidator<LoginUserByPhoneNumberCommand>
{
    public LoginUserByPhoneNumberCommandValidator()
    {
        RuleFor(c => c.PhoneNumber).ValidatePhoneNumber();

        RuleFor(c => c.Password).ValidatePassword();

        RuleFor(c => c.DeviceId).ValidateId();

        RuleFor(c => c.DeviceName).ValidateDeviceName();

        RuleFor(c => c.LocationName).ValidateLocationName();
    }
}