using FluentValidation;
using UsersService.Core.Helpers;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.BlockUser;

public class BlockUserCommandValidator : AbstractValidator<BlockUserCommand>
{
    public BlockUserCommandValidator()
    {
        RuleFor(c => c.UserIdForBlocking).ValidateId();
    }
}