using FluentValidation;
using UsersService.Core.Helpers;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.LinkExternalAuthService;

public class LinkExternalAuthServiceCommandValidator : AbstractValidator<LinkExternalAuthServiceCommand>
{
    public LinkExternalAuthServiceCommandValidator()
    {
        RuleFor(c => c.ExternalAuthService).ValidateExternalAuthService();

        RuleFor(c => c.AuthorizationCode).ValidateAuthorizationCode();
    }
}