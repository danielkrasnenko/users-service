using FluentValidation;
using UsersService.Core.Resources.Users;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.RefreshAccessToken;

public class RefreshAccessTokenCommandValidator : AbstractValidator<RefreshAccessTokenCommand>
{
    public RefreshAccessTokenCommandValidator()
    {
        RuleFor(c => c.AccessToken)
            .NotEmpty().WithMessage(UserResources.DataIsInvalid);

        RuleFor(c => c.RefreshTokenValue)
            .NotEmpty().WithMessage(UserResources.DataIsInvalid);
    }
}