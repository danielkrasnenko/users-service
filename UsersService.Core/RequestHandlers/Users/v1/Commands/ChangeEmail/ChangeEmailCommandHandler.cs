using MediatR;
using SharedKernel.Exceptions.Base;
using SharedKernel.Messages.User;
using SharedKernel.Services.UserAccessor;
using UsersService.Core.Exceptions.Web;
using UsersService.Core.Helpers.CodeConfirmationHelper;
using UsersService.Core.Helpers.UserHelper;
using UsersService.Core.MessageBus.MessageDispatching;
using UsersService.Core.Repositories;
using UsersService.Core.Resources.Users;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.ChangeEmail;

public class ChangeEmailCommandHandler : IRequestHandler<ChangeEmailCommand>
{
    private readonly IRepository _repository;

    private readonly IUserRepository _userRepository;

    private readonly IEmailConfirmationRepository _emailConfirmationRepository;

    private readonly IUserAccessor _userAccessor;

    private readonly IUserHelper _userHelper;

    private readonly ICodeConfirmationHelper _codeConfirmationHelper;

    private readonly ITransactionalDispatcher _transactionalDispatcher;

    private readonly IMessagePublisher _messagePublisher;

    public ChangeEmailCommandHandler(
        IRepository repository,
        IUserRepository userRepository,
        IEmailConfirmationRepository emailConfirmationRepository,
        IUserAccessor userAccessor,
        IUserHelper userHelper,
        ICodeConfirmationHelper codeConfirmationHelper,
        ITransactionalDispatcher transactionalDispatcher,
        IMessagePublisher messagePublisher)
    {
        _repository = repository;
        _userRepository = userRepository;
        _emailConfirmationRepository = emailConfirmationRepository;
        _userAccessor = userAccessor;
        _userHelper = userHelper;
        _codeConfirmationHelper = codeConfirmationHelper;
        _transactionalDispatcher = transactionalDispatcher;
        _messagePublisher = messagePublisher;
    }

    public async Task<Unit> Handle(ChangeEmailCommand request, CancellationToken cancellationToken)
    {
        await _userHelper.CheckUserStatusAsync();

        var confirmation = await _emailConfirmationRepository.GetAsync(request.NewEmail);

        if (!_codeConfirmationHelper.ValidateCodeConfirmation(confirmation, request.ConfirmationCode,
                out var errorMessage))
        {
            throw new BadRequestException(errorMessage);
        }

        await CheckEmailIsNotTakenAsync(request.NewEmail);

        try
        {
            await _repository.BeginTransactionAsync();

            await _userRepository.ChangeEmailAsync(_userAccessor.UserId, request.NewEmail, confirmation!);

            await _transactionalDispatcher.EnqueueForPublishingAsync(new UserEmailChangedMessage
            {
                UserId = _userAccessor.UserId,
                NewEmail = request.NewEmail
            });

            // await _messagePublisher.PublishAsync(new UserEmailChangedMessage
            // {
            //     UserId = _userAccessor.UserId,
            //     NewEmail = request.NewEmail
            // });

            await _repository.CommitTransactionAsync();

            await _transactionalDispatcher.ReleaseAsync();
        }
        catch (Exception)
        {
            await _repository.RollBackTransactionAsync();

            throw new InvalidAppStateException();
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
}