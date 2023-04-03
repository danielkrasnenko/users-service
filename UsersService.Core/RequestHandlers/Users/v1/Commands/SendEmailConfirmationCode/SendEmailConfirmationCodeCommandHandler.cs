using MediatR;
using UsersService.Core.Exceptions.Web;
using UsersService.Core.Helpers.CodeConfirmationHelper;
using UsersService.Core.Repositories;
using UsersService.Core.RequestHandlers.Users.v1.Common.Dtos;
using UsersService.Core.Resources.Users;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.SendEmailConfirmationCode;

public class SendEmailConfirmationCodeCommandHandler : IRequestHandler<SendEmailConfirmationCodeCommand>
{
    private readonly IUserRepository _userRepository;
    
    private readonly IEmailConfirmationRepository _emailConfirmationRepository;

    private readonly ICodeConfirmationHelper _codeConfirmationHelper;

    public SendEmailConfirmationCodeCommandHandler(IUserRepository userRepository,
        IEmailConfirmationRepository emailConfirmationRepository,
        ICodeConfirmationHelper codeConfirmationHelper)
    {
        _userRepository = userRepository;
        _emailConfirmationRepository = emailConfirmationRepository;
        _codeConfirmationHelper = codeConfirmationHelper;
    }

    public async Task<Unit> Handle(SendEmailConfirmationCodeCommand request, CancellationToken cancellationToken)
    {
        await CheckEmailIsNotTakenAsync(request.Email);

        var confirmation = await _emailConfirmationRepository.GetAsync(request.Email);

        CheckEmailIsValid(confirmation);

        if (!_codeConfirmationHelper.GenerateCode(confirmation, out var confirmationCode, out var confirmationCodeGeneratedAt, out var errorMessage))
        {
            throw new BadRequestException(errorMessage);
        }

        if (confirmation is null)
        {
            await _emailConfirmationRepository.CreateAsync(request.Email, confirmationCode, confirmationCodeGeneratedAt);
        }
        else
        {
            await _emailConfirmationRepository.UpdateAsync(request.Email, confirmationCode, confirmationCodeGeneratedAt);
        }
        
        // TODO Sending
        if (false)
        {
            await _emailConfirmationRepository.MarkEmailAsInvalid(request.Email);
        }
        
        return Unit.Value;
    }

    private async Task CheckEmailIsNotTakenAsync(string email)
    {
        if (await _userRepository.CheckIfEmailIsTakenAsync(email))
        {
            throw new BadRequestException(UserResources.EmailIsTaken);
        }
    }

    private void CheckEmailIsValid(EmailConfirmationDto? confirmation)
    {
        if (confirmation is not null && !confirmation.EmailIsValid)
        {
            throw new BadRequestException(UserResources.EmailIsInvalid);
        }
    }
}