using MediatR;
using UsersService.Core.Exceptions.Web;
using UsersService.Core.Helpers.CodeConfirmationHelper;
using UsersService.Core.Repositories;
using UsersService.Core.Resources.Users;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.SendPasswordResetCodeToEmail;

public class SendPasswordResetCodeToEmailCommandHandler : IRequestHandler<SendPasswordResetCodeToEmailCommand>
{
    private readonly IUserRepository _userRepository;
    
    private readonly IPasswordResetByEmailConfirmationRepository _passwordResetConfirmationRepository;
    
    private readonly ICodeConfirmationHelper _codeConfirmationHelper;

    public SendPasswordResetCodeToEmailCommandHandler(IUserRepository userRepository,
        IPasswordResetByEmailConfirmationRepository passwordResetConfirmationRepository,
        ICodeConfirmationHelper codeConfirmationHelper)
    {
        _userRepository = userRepository;
        _passwordResetConfirmationRepository = passwordResetConfirmationRepository;
        _codeConfirmationHelper = codeConfirmationHelper;
    }

    public async Task<Unit> Handle(SendPasswordResetCodeToEmailCommand request, CancellationToken cancellationToken)
    {
        await CheckEmailIsNotTakenAsync(request.Email);
        
        var confirmation = await _passwordResetConfirmationRepository.GetByEmailAsync(request.Email);

        if (!_codeConfirmationHelper.GenerateCode(confirmation, out var confirmationCode,
                out var confirmationCodeGeneratedAt, out var errorMessage))
        {
            throw new BadRequestException(errorMessage);
        }

        if (confirmation is null)
        {
            await _passwordResetConfirmationRepository.CreateByEmailAsync(request.Email, confirmationCode, confirmationCodeGeneratedAt);
        }
        else
        {
            await _passwordResetConfirmationRepository.UpdateByEmailAsync(request.Email, confirmationCode, confirmationCodeGeneratedAt);
        }
        
        // TODO Sending
        
        return Unit.Value;
    }

    private async Task CheckEmailIsNotTakenAsync(string email)
    {
        if (!await _userRepository.CheckIfEmailIsTakenAsync(email))
        {
            throw new BadRequestException(UserResources.EmailIsNotConfirmed);
        }
    }
}