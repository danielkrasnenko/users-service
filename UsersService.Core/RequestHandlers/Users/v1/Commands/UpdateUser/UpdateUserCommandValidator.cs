using FluentValidation;
using SharedKernel.EntityConfigurationConstants;
using UsersService.Core.Helpers;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.UpdateUser;

public class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
{
    public UpdateUserCommandValidator()
    {
        RuleFor(c => c.Name).ValidateString(CommonConfigurationConstants.NameMaxLength);
        
        RuleFor(c => c.Language).ValidateLanguage();
    }
}