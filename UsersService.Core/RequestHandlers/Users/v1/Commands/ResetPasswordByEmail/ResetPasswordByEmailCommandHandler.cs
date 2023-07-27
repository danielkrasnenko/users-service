using MediatR;
using UsersService.Core.Exceptions.Web;
using UsersService.Core.Helpers.ResetPasswordCommandHelper;
using UsersService.Core.Repositories;
using UsersService.Core.Resources.Users;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.ResetPasswordByEmail;

public class ResetPasswordByEmailCommandHandler : IRequestHandler<ResetPasswordByEmailCommand>
{
    private readonly IUserRepository _userRepository;

    private readonly IEmailConfirmationRepository _emailConfirmationRepository;

    private readonly IResetPasswordCommandHelper _resetPasswordCommandHelper;

    public ResetPasswordByEmailCommandHandler(
        IUserRepository userRepository,
        IEmailConfirmationRepository emailConfirmationRepository,
        IResetPasswordCommandHelper resetPasswordCommandHelper)
    {
        _userRepository = userRepository;
        _emailConfirmationRepository = emailConfirmationRepository;
        _resetPasswordCommandHelper = resetPasswordCommandHelper;
    }

    public async Task<Unit> Handle(ResetPasswordByEmailCommand request, CancellationToken cancellationToken)
    {
        var confirmation = await _emailConfirmationRepository.GetAsync(request.Email);

        if (!ResetPasswordCommandHelper.ValidateConfirmationCode(confirmation, request.ConfirmationCode,
                out var errorMessage))
        {
            throw new BadRequestException(errorMessage);
        }

        await CheckEmailIsConfirmedAsync(request.Email);

        var userId = await _userRepository.GetUserIdByConfirmedEmailAsync(request.Email);

        if (!userId.HasValue)
        {
            throw new BadRequestException(UserResources.EmailIsNotConfirmed);
        }

        await _resetPasswordCommandHelper.ResetPasswordAsync(userId.Value, request.NewPassword);

        return Unit.Value;
    }

    private async Task CheckEmailIsConfirmedAsync(string email)
    {
        if (!await _userRepository.CheckIfEmailIsTakenAsync(email))
        {
            throw new BadRequestException(UserResources.EmailIsNotConfirmed);
        }
    }
}