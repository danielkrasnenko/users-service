using MediatR;
using Microsoft.Extensions.Options;
using SharedKernel.Exceptions.Web;
using SharedKernel.Services.AppClock;
using SharedKernel.Utils.Rounder;
using UsersService.Core.AppSettings;
using UsersService.Core.Helpers.CodeConfirmationHelper;
using UsersService.Core.Repositories;
using UsersService.Core.RequestHandlers.Users.v1.Common.Dtos;
using UsersService.Core.Resources.Users;
using UsersService.Core.Resources.Validators;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.SendPhoneNumberConfirmationCode;

public class SendPhoneNumberConfirmationCodeCommandHandler : IRequestHandler<SendPhoneNumberConfirmationCodeCommand, string>
{
    private readonly IPhoneNumberConfirmationRepository _phoneNumberConfirmationRepository;

    private readonly ICodeConfirmationHelper _codeConfirmationHelper;

    private readonly IAppClock _appClock;

    private readonly PhoneNumberConfirmationCodeSendingSettings _phoneNumberConfirmationCodeSendingSettings;

    public SendPhoneNumberConfirmationCodeCommandHandler(
        IPhoneNumberConfirmationRepository phoneNumberConfirmationRepository,
        ICodeConfirmationHelper codeConfirmationHelper,
        IAppClock appClock,
        IOptions<PhoneNumberConfirmationCodeSendingSettings> phoneNumberConfirmationCodeSendingSettings)
    {
        _phoneNumberConfirmationRepository = phoneNumberConfirmationRepository;
        _codeConfirmationHelper = codeConfirmationHelper;
        _appClock = appClock;
        _phoneNumberConfirmationCodeSendingSettings = phoneNumberConfirmationCodeSendingSettings.Value;
    }

    public async Task<string> Handle(SendPhoneNumberConfirmationCodeCommand request, CancellationToken cancellationToken)
    {
        var confirmation = await _phoneNumberConfirmationRepository.GetAsync(request.PhoneNumber);

        CheckPhoneNumberIsValid(confirmation);

        var now = _appClock.CurrentTimestamp;

        if (confirmation is not null)
        {
            if ((now - confirmation.CodeLastSentAt).TotalHours < _phoneNumberConfirmationCodeSendingSettings.LimitIntervalInHours &&
                confirmation.CodeSentCount >= _phoneNumberConfirmationCodeSendingSettings.IntervalSendingLimit)
            {
                throw new BadRequestException(string.Format(UserResources.CouldNotSentConfirmationCodeInLongInterval,
                    Rounder.RoundUp(_phoneNumberConfirmationCodeSendingSettings.LimitIntervalInHours -
                                    (now - confirmation.CodeLastSentAt).TotalHours, 0)));
            }

            if ((now - confirmation.CodeLastSentAt).TotalSeconds <
                _phoneNumberConfirmationCodeSendingSettings.ShortIntervalInSecondsForResending)
            {
                throw new BadRequestException(string.Format(UserResources.CouldNotSentConfirmationCodeInShortInterval,
                    Rounder.RoundUp(_phoneNumberConfirmationCodeSendingSettings.ShortIntervalInSecondsForResending -
                                    (now - confirmation.CodeLastSentAt).TotalSeconds, 0)));
            }
        }

        _codeConfirmationHelper.GenerateCode(confirmation, out var confirmationCode,
            out var confirmationCodeGeneratedAt);

        if (confirmation is null)
        {
            await _phoneNumberConfirmationRepository.CreateAsync(request.PhoneNumber, confirmationCode,
                confirmationCodeGeneratedAt, now, now);
        }
        else
        {
            if ((now - confirmation.CodeLastSentAt).TotalHours <
                _phoneNumberConfirmationCodeSendingSettings.LimitIntervalInHours)
            {
                await _phoneNumberConfirmationRepository.UpdateAsync(request.PhoneNumber, confirmationCode,
                    confirmationCodeGeneratedAt, now);
            }
            else
            {
                await _phoneNumberConfirmationRepository.UpdateAsync(request.PhoneNumber, confirmationCode,
                    confirmationCodeGeneratedAt, now, 1);
            }
        }

        // TODO Sending
        if (false)
        {
            await _phoneNumberConfirmationRepository.MarkPhoneNumberAsInvalid(request.PhoneNumber);
        }

        // TODO Remove it later. It's here only for easier testing.
        return confirmationCode;
    }

    private void CheckPhoneNumberIsValid(PhoneNumberConfirmationDto? confirmation)
    {
        if (confirmation is not null && !confirmation.PhoneNumberValid)
        {
            throw new BadRequestException(ValidatorResources.PhoneNumberIsInvalid);
        }
    }
}