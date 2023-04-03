using FluentValidation;
using UsersService.Core.Helpers;
using UsersService.Core.Resources.Users;
using UsersService.Domain.EntityConfigurationConstants;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.ReportUser;

public class ReportUserCommandValidator : AbstractValidator<ReportUserCommand>
{
    public ReportUserCommandValidator()
    {
        RuleFor(c => c.UserForReportingId).ValidateId();

        RuleFor(c => c.Reason)
            .NotEmpty().WithMessage(UserResources.DataIsInvalid)
            .MaximumLength(AppUserReportConfigurationConstants.ReasonMaxLength)
            .WithMessage(UserResources.DataIsInvalid);
    }
}