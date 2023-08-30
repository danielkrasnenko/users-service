using MediatR;
using SharedKernel.Enums;
using SharedKernel.Exceptions.Base;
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
    private readonly IRepository _repository;

    private readonly IUserRepository _userRepository;

    private readonly IEmailConfirmationRepository _emailConfirmationRepository;

    private readonly IUserAccessor _userAccessor;

    private readonly ICodeConfirmationHelper _codeConfirmationHelper;

    private readonly ITransactionalDispatcher _transactionalDispatcher;

    public ConfirmEmailCommandHandler(
        IRepository repository,
        IUserRepository userRepository,
        IEmailConfirmationRepository emailConfirmationRepository,
        IUserAccessor userAccessor,
        ICodeConfirmationHelper codeConfirmationHelper,
        ITransactionalDispatcher transactionalDispatcher)
    {
        _repository = repository;
        _userRepository = userRepository;
        _emailConfirmationRepository = emailConfirmationRepository;
        _userAccessor = userAccessor;
        _codeConfirmationHelper = codeConfirmationHelper;
        _transactionalDispatcher = transactionalDispatcher;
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

        try
        {
            await _repository.BeginTransactionAsync();

            await _userRepository.ConfirmEmailAsync(_userAccessor.UserId, confirmation!);

            await _transactionalDispatcher.EnqueueForPublishingAsync(new UserEmailConfirmedMessage
            {
                UserId = _userAccessor.UserId,
                Email = userEmail
            });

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