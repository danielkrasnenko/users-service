using FluentValidation;
using UsersService.Core.Helpers;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.LoginUserByEmail;

public class LoginUserByEmailCommandValidator : AbstractValidator<LoginUserByEmailCommand>
{
    public LoginUserByEmailCommandValidator()
    {
        RuleFor(c => c.Email).ValidateEmail();

        RuleFor(c => c.Password).ValidatePassword();

        RuleFor(c => c.DeviceId).ValidateId();

        RuleFor(c => c.DeviceName).ValidateDeviceName();

        RuleFor(c => c.LocationName).ValidateLocationName();
    }
}