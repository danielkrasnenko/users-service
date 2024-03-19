using FluentValidation;
using UsersService.Core.Helpers;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.UpdateUser;

public class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
{
    public UpdateUserCommandValidator()
    {
        RuleFor(c => c.Name).ValidateName();

        RuleFor(c => c.AppLanguage).ValidateApplicationLanguage();
    }
}