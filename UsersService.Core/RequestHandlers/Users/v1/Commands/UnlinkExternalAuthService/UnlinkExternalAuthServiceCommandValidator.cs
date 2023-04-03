using FluentValidation;
using UsersService.Core.Helpers;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.UnlinkExternalAuthService;

public class UnlinkExternalAuthServiceCommandValidator : AbstractValidator<UnlinkExternalAuthServiceCommand>
{
    public UnlinkExternalAuthServiceCommandValidator()
    {
        RuleFor(c => c.ExternalAuthService).ValidateExternalAuthService();
    }
}