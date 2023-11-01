using FluentValidation;
using UsersService.Core.Helpers;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.LoginUserViaExternalService;

public class LoginUserViaExternalServiceCommandValidator : AbstractValidator<LoginUserViaExternalServiceCommand>
{
    public LoginUserViaExternalServiceCommandValidator()
    {
        RuleFor(c => c.ExternalAuthService).ValidateExternalAuthService();

        RuleFor(c => c.AuthorizationCode).ValidateAuthorizationCode();

        RuleFor(c => c.DeviceId).ValidateId();

        RuleFor(c => c.DeviceName).ValidateDeviceName();

        RuleFor(c => c.LocationName).ValidateLocationName();
    }
}