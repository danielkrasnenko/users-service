using MediatR;
using UsersService.Core.Exceptions.Web;
using UsersService.Core.Helpers.CodeConfirmationHelper;
using UsersService.Core.Repositories;
using UsersService.Core.Resources.Users;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.SendPasswordResetCodeToPhoneNumber;

public class SendPasswordResetCodeToPhoneNumberCommandHandler : IRequestHandler<SendPasswordResetCodeToPhoneNumberCommand>
{
    private readonly IUserRepository _userRepository;
    
    private readonly IPasswordResetByPhoneNumberConfirmationRepository _passwordResetConfirmationRepository;
    
    private readonly ICodeConfirmationHelper _codeConfirmationHelper;

    public SendPasswordResetCodeToPhoneNumberCommandHandler(IUserRepository userRepository,
        IPasswordResetByPhoneNumberConfirmationRepository passwordResetConfirmationRepository,
        ICodeConfirmationHelper codeConfirmationHelper)
    {
        _userRepository = userRepository;
        _passwordResetConfirmationRepository = passwordResetConfirmationRepository;
        _codeConfirmationHelper = codeConfirmationHelper;
    }

    public async Task<Unit> Handle(SendPasswordResetCodeToPhoneNumberCommand request, CancellationToken cancellationToken)
    {
        await CheckPhoneNumberIsTakenAsync(request.PhoneNumber);
        
        var confirmation = await _passwordResetConfirmationRepository.GetByPhoneNumberAsync(request.PhoneNumber);

        if (!_codeConfirmationHelper.GenerateCode(confirmation, out var confirmationCode,
                out var confirmationCodeGeneratedAt, out var errorMessage))
        {
            throw new BadRequestException(errorMessage);
        }

        if (confirmation is null)
        {
            await _passwordResetConfirmationRepository.CreateByPhoneNumberAsync(request.PhoneNumber, confirmationCode, confirmationCodeGeneratedAt);
        }
        else
        {
            await _passwordResetConfirmationRepository.UpdateByPhoneNumberAsync(request.PhoneNumber, confirmationCode, confirmationCodeGeneratedAt);
        }
        
        // TODO Sending
        
        return Unit.Value;
    }
    
    private async Task CheckPhoneNumberIsTakenAsync(string phoneNumber)
    {
        if (!await _userRepository.CheckIfPhoneNumberIsTaken(phoneNumber))
        {
            throw new BadRequestException(UserResources.PhoneNumberIsNotConfirmed);
        }
    }
}