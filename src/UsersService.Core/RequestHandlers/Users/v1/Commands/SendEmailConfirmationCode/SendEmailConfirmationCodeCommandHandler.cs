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

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.SendEmailConfirmationCode;

public class SendEmailConfirmationCodeCommandHandler : IRequestHandler<SendEmailConfirmationCodeCommand, string>
{
    private readonly IEmailConfirmationRepository _emailConfirmationRepository;

    private readonly ICodeConfirmationHelper _codeConfirmationHelper;

    private readonly IAppClock _appClock;

    private readonly EmailConfirmationCodeSendingSettings _emailConfirmationCodeSendingSettings;

    public SendEmailConfirmationCodeCommandHandler(
        IEmailConfirmationRepository emailConfirmationRepository,
        ICodeConfirmationHelper codeConfirmationHelper,
        IAppClock appClock,
        IOptions<EmailConfirmationCodeSendingSettings> emailConfirmationCodeSendingSettings)
    {
        _emailConfirmationRepository = emailConfirmationRepository;
        _codeConfirmationHelper = codeConfirmationHelper;
        _appClock = appClock;
        _emailConfirmationCodeSendingSettings = emailConfirmationCodeSendingSettings.Value;
    }

    public async Task<string> Handle(SendEmailConfirmationCodeCommand request, CancellationToken cancellationToken)
    {
        var confirmation = await _emailConfirmationRepository.GetAsync(request.Email);

        CheckEmailIsValid(confirmation);

        var now = _appClock.CurrentTimestamp;

        if (confirmation is not null)
        {
            if ((now - confirmation.CodeLastSentAt).TotalHours < _emailConfirmationCodeSendingSettings.LimitIntervalInHours &&
                confirmation.CodeSentCount >= _emailConfirmationCodeSendingSettings.IntervalSendingLimit)
            {
                throw new BadRequestException(string.Format(UserResources.CouldNotSentConfirmationCodeInLongInterval,
                    Rounder.RoundUp(_emailConfirmationCodeSendingSettings.LimitIntervalInHours -
                                    (now - confirmation.CodeLastSentAt).TotalHours, 0)));
            }

            if ((now - confirmation.CodeLastSentAt).TotalSeconds <
                _emailConfirmationCodeSendingSettings.ShortIntervalInSecondsForResending)
            {
                throw new BadRequestException(string.Format(UserResources.CouldNotSentConfirmationCodeInShortInterval,
                    Rounder.RoundUp(_emailConfirmationCodeSendingSettings.ShortIntervalInSecondsForResending -
                                    (now - confirmation.CodeLastSentAt).TotalSeconds, 0)));
            }
        }

        _codeConfirmationHelper.GenerateCode(confirmation, out var confirmationCode,
            out var confirmationCodeGeneratedAt);

        if (confirmation is null)
        {
            await _emailConfirmationRepository.CreateAsync(request.Email, confirmationCode, confirmationCodeGeneratedAt,
                now, now);
        }
        else
        {
            if ((now - confirmation.CodeLastSentAt).TotalHours <
                _emailConfirmationCodeSendingSettings.LimitIntervalInHours)
            {
                await _emailConfirmationRepository.UpdateAsync(request.Email, confirmationCode,
                    confirmationCodeGeneratedAt, now);
            }
            else
            {
                await _emailConfirmationRepository.UpdateAsync(request.Email, confirmationCode,
                    confirmationCodeGeneratedAt, now, 1);
            }
        }

        // TODO Sending
        if (false)
        {
            await _emailConfirmationRepository.MarkEmailAsInvalid(request.Email);
        }

        // TODO Remove it later. It's here only for easier testing.
        return confirmationCode;
    }

    private void CheckEmailIsValid(EmailConfirmationDto? confirmation)
    {
        if (confirmation is not null && !confirmation.EmailValid)
        {
            throw new BadRequestException(ValidatorResources.EmailIsInvalid);
        }
    }
}