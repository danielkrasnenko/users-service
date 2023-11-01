using MediatR;
using SharedKernel.Exceptions.Web;
using SharedKernel.Messages.User;
using SharedKernel.Services.UserAccessor;
using UsersService.Core.Helpers.CodeConfirmationHelper;
using UsersService.Core.Helpers.UserHelper;
using UsersService.Core.MessageBus.MessageDispatching;
using UsersService.Core.Repositories;
using UsersService.Core.Resources.Users;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.ConfirmEmail;

public class ConfirmEmailCommandHandler : IRequestHandler<ConfirmEmailCommand>
{
    private readonly IRepository _repository;

    private readonly IUserRepository _userRepository;

    private readonly IEmailConfirmationRepository _emailConfirmationRepository;

    private readonly IUserAccessor _userAccessor;

    private readonly ICodeConfirmationHelper _codeConfirmationHelper;

    private readonly IMessagePublisher _messagePublisher;

    public ConfirmEmailCommandHandler(
        IRepository repository,
        IUserRepository userRepository,
        IEmailConfirmationRepository emailConfirmationRepository,
        IUserAccessor userAccessor,
        ICodeConfirmationHelper codeConfirmationHelper,
        IMessagePublisher messagePublisher)
    {
        _repository = repository;
        _userRepository = userRepository;
        _emailConfirmationRepository = emailConfirmationRepository;
        _userAccessor = userAccessor;
        _codeConfirmationHelper = codeConfirmationHelper;
        _messagePublisher = messagePublisher;
    }

    public async Task<Unit> Handle(ConfirmEmailCommand request, CancellationToken cancellationToken)
    {
        var userdata = await _userRepository.GetStateDataWithEmailAsync(_userAccessor.UserId);

        UserHelper.CheckUserState(userdata);

        var confirmation = await _emailConfirmationRepository.GetAsync(userdata.Email);

        if (!_codeConfirmationHelper.ValidateCodeConfirmation(confirmation, request.ConfirmationCode,
                out var errorMessage))
        {
            throw new BadRequestException(errorMessage);
        }

        await CheckEmailIsNotTakenAsync(userdata.Email);

        await _repository.BeginTransactionAsync();

        await _userRepository.MarkEmailAsConfirmedAsync(_userAccessor.UserId);

        await _messagePublisher.PersistForPublishingAsync(new UserEmailConfirmedMessage
        {
            UserId = _userAccessor.UserId,
            Email = userdata.Email
        });

        await _repository.CommitTransactionAsync();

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