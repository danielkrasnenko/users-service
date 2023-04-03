using FluentValidation;
using UsersService.Core.Helpers;
using UsersService.Core.Resources.Users;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.LoginUserViaExternalService;

public class LoginUserViaExternalServiceCommandValidator : AbstractValidator<LoginUserViaExternalServiceCommand>
{
    public LoginUserViaExternalServiceCommandValidator()
    {
        RuleFor(c => c.ExternalAuthService).ValidateExternalAuthService();

        RuleFor(c => c.AuthorizationCode)
            .NotEmpty().WithMessage(UserResources.DataIsInvalid);
    }
}