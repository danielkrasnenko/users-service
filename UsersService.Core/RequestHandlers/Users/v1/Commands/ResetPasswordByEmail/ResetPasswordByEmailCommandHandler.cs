using MediatR;
using UsersService.Core.Exceptions.Web;
using UsersService.Core.Helpers.ResetPasswordCommandHelper;
using UsersService.Core.Repositories;
using UsersService.Core.Resources.Users;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.ResetPasswordByEmail;

public class ResetPasswordByEmailCommandHandler : IRequestHandler<ResetPasswordByEmailCommand>
{
    private readonly IUserRepository _userRepository;
    
    private readonly IPasswordResetByEmailConfirmationRepository _passwordResetConfirmationRepository;

    private readonly IResetPasswordCommandHelper _resetPasswordCommandHelper;

    public ResetPasswordByEmailCommandHandler(IUserRepository userRepository,
        IPasswordResetByEmailConfirmationRepository passwordResetConfirmationRepository,
        IResetPasswordCommandHelper resetPasswordCommandHelper)
    {
        _passwordResetConfirmationRepository = passwordResetConfirmationRepository;
        _resetPasswordCommandHelper = resetPasswordCommandHelper;
        _userRepository = userRepository;
    }

    public async Task<Unit> Handle(ResetPasswordByEmailCommand request, CancellationToken cancellationToken)
    {
        var confirmation = await _passwordResetConfirmationRepository.GetByEmailAsync(request.Email);

        if (!ResetPasswordCommandHelper.ValidateConfirmationCode(confirmation, request.ConfirmationCode,
                out var errorMessage))
        {
            throw new BadRequestException(errorMessage);
        }

        var userId = await _userRepository.GetUserIdByConfirmedEmailAsync(request.Email);
        
        if (!userId.HasValue)
        {
            throw new BadRequestException(UserResources.EmailIsNotConfirmed);
        }

        await _resetPasswordCommandHelper.ResetPasswordAsync(userId.Value, request.NewPassword);

        return Unit.Value;
    }
}