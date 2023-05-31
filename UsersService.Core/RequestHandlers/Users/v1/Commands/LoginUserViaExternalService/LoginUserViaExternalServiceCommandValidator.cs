using FluentValidation;
using UsersService.Core.Helpers;
using UsersService.Core.Resources.Users;
using UsersService.Domain.EntityConfigurationConstants;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.LoginUserViaExternalService;

public class LoginUserViaExternalServiceCommandValidator : AbstractValidator<LoginUserViaExternalServiceCommand>
{
    public LoginUserViaExternalServiceCommandValidator()
    {
        RuleFor(c => c.ExternalAuthService).ValidateExternalAuthService();

        RuleFor(c => c.AuthorizationCode)
            .NotEmpty().WithMessage(UserResources.DataIsInvalid);

        RuleFor(c => c.DeviceId).ValidateId();

        RuleFor(c => c.DeviceName).ValidateString(RefreshTokenConfigurationConstants.DeviceNameMaxLength);

        RuleFor(c => c.LocationName).ValidateString(RefreshTokenConfigurationConstants.LocationNameMaxLength);

        RuleFor(c => c.IpAddress).ValidateIpAddress();
    }
}