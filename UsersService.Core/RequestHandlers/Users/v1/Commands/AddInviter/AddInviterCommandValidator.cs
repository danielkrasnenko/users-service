using FluentValidation;
using UsersService.Core.Helpers;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.AddInviter;

public class AddInviterCommandValidator : AbstractValidator<AddInviterCommand>
{
    public AddInviterCommandValidator()
    {
        RuleFor(c => c.InviterId).ValidateId();
    }
}