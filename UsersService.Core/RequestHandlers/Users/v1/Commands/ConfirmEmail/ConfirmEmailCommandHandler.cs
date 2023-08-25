using MediatR;
using SharedKernel.Enums;
using SharedKernel.Messages.User;
using SharedKernel.Services.UserAccessor;
using UsersService.Core.Exceptions.Web;
using UsersService.Core.Helpers.CodeConfirmationHelper;
using UsersService.Core.MessageBus.MessageDispatching;
using UsersService.Core.Repositories;
using UsersService.Core.Resources.Users;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.ConfirmEmail;

public class ConfirmEmailCommandHandler : IRequestHandler<ConfirmEmailCommand>
{
    private readonly IUserRepository _userRepository;

    private readonly IEmailConfirmationRepository _emailConfirmationRepository;

    private readonly IUserAccessor _userAccessor;

    private readonly ICodeConfirmationHelper _codeConfirmationHelper;

    private readonly IMessagePublisher _messagePublisher;

    public ConfirmEmailCommandHandler(
        IUserRepository userRepository,
        IEmailConfirmationRepository emailConfirmationRepository,
        IUserAccessor userAccessor,
        ICodeConfirmationHelper codeConfirmationHelper,
        IMessagePublisher messagePublisher)
    {
        _userRepository = userRepository;
        _emailConfirmationRepository = emailConfirmationRepository;
        _userAccessor = userAccessor;
        _codeConfirmationHelper = codeConfirmationHelper;
        _messagePublisher = messagePublisher;
    }

    public async Task<Unit> Handle(ConfirmEmailCommand request, CancellationToken cancellationToken)
    {
        var userEmail = await _userRepository.GetEmailAsync(_userAccessor.UserId, AppUserStatus.Active);

        if (userEmail is null)
        {
            throw new ForbiddenException();
        }

        var confirmation = await _emailConfirmationRepository.GetAsync(userEmail);

        if (!_codeConfirmationHelper.ValidateCodeConfirmation(confirmation, request.ConfirmationCode,
                out var errorMessage))
        {
            throw new BadRequestException(errorMessage);
        }

        await CheckEmailIsNotTakenAsync(userEmail);

        await _userRepository.ConfirmEmailAsync(_userAccessor.UserId, confirmation!);

        await _messagePublisher.PublishAsync(new UserEmailConfirmedMessage
        {
            UserId = _userAccessor.UserId,
            Email = userEmail
        });

        return Unit.Value;
    }

    private async Task CheckEmailIsNotTakenAsync(string email)
    {
        if (await _userRepository.CheckIfEmailIsTakenAsync(email))
        {
            throw new BadRequestException(UserResources.EmailIsTaken);
        }
    }
}