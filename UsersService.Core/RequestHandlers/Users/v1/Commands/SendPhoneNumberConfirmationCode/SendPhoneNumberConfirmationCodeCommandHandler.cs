using MediatR;
using UsersService.Core.Exceptions.Web;
using UsersService.Core.Helpers.CodeConfirmationHelper;
using UsersService.Core.Repositories;
using UsersService.Core.RequestHandlers.Users.v1.Common.Dtos;
using UsersService.Core.Resources.Users;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.SendPhoneNumberConfirmationCode;

public class SendPhoneNumberConfirmationCodeCommandHandler : IRequestHandler<SendPhoneNumberConfirmationCodeCommand>
{
    private readonly IUserRepository _userRepository;
    
    private readonly IPhoneNumberConfirmationRepository _phoneNumberConfirmationRepository;

    private readonly ICodeConfirmationHelper _codeConfirmationHelper;

    public SendPhoneNumberConfirmationCodeCommandHandler(IUserRepository userRepository,
        IPhoneNumberConfirmationRepository phoneNumberConfirmationRepository,
        ICodeConfirmationHelper codeConfirmationHelper)
    {
        _userRepository = userRepository;
        _phoneNumberConfirmationRepository = phoneNumberConfirmationRepository;
        _codeConfirmationHelper = codeConfirmationHelper;
    }

    public async Task<Unit> Handle(SendPhoneNumberConfirmationCodeCommand request, CancellationToken cancellationToken)
    {
        await CheckPhoneNumberIsNotTakenAsync(request.PhoneNumber);
        
        var confirmation = await _phoneNumberConfirmationRepository.GetAsync(request.PhoneNumber);

        CheckPhoneNumberIsValid(confirmation);
        
        // TODO Remake the flow
        // code generated - lifetime 5min
        // code can be resent with 1 min interval (old code will be sent if not expired)
        // Limit on sending within a day (5 messages - sendCound)
        // Count has to contain number of messages per day. Reset it if new code is generated on after 24 hours from the previous one
        // If last generated at is not within 24 hours, then it is expired

        if (!_codeConfirmationHelper.GenerateCode(confirmation, out var confirmationCode,
                out var confirmationCodeGeneratedAt, out var errorMessage))
        {
            throw new BadRequestException(errorMessage);
        }

        if (confirmation is null)
        {
            await _phoneNumberConfirmationRepository.CreateAsync(request.PhoneNumber, confirmationCode, confirmationCodeGeneratedAt);
        }
        else
        {
            await _phoneNumberConfirmationRepository.UpdateAsync(request.PhoneNumber, confirmationCode, confirmationCodeGeneratedAt);
        }
        
        // TODO Sending
        if (false)
        {
            await _phoneNumberConfirmationRepository.MarkPhoneNumberAsInvalid(request.PhoneNumber);
        }
        
        return Unit.Value;
    }

    private async Task CheckPhoneNumberIsNotTakenAsync(string phoneNumber)
    {
        if (await _userRepository.CheckIfPhoneNumberIsTaken(phoneNumber))
        {
            throw new BadRequestException(UserResources.PhoneNumberIsTaken);
        }
    }

    private void CheckPhoneNumberIsValid(PhoneNumberConfirmationDto? confirmation)
    {
        if (confirmation is not null && !confirmation.PhoneNumberValid)
        {
            throw new BadRequestException(UserResources.PhoneNumberIsInvalid);
        }
    }
}