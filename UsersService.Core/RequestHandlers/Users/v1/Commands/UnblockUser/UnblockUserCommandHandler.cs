using MediatR;
using SharedKernel.Exceptions.Base;
using SharedKernel.Messages.User;
using SharedKernel.Services.UserAccessor;
using UsersService.Core.Exceptions.Web;
using UsersService.Core.Helpers.UserHelper;
using UsersService.Core.MessageBus.MessageDispatching;
using UsersService.Core.Repositories;
using UsersService.Core.Resources.Users;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.UnblockUser;

public class UnblockUserCommandHandler : IRequestHandler<UnblockUserCommand>
{
    private readonly IRepository _repository;

    private readonly IUserBlockRepository _userBlockRepository;

    private readonly IUserAccessor _userAccessor;

    private readonly IUserHelper _userHelper;

    private readonly ITransactionalDispatcher _transactionalDispatcher;

    public UnblockUserCommandHandler(
        IRepository repository,
        IUserBlockRepository userBlockRepository,
        IUserAccessor userAccessor,
        IUserHelper userHelper,
        ITransactionalDispatcher transactionalDispatcher)
    {
        _repository = repository;
        _userBlockRepository = userBlockRepository;
        _userAccessor = userAccessor;
        _userHelper = userHelper;
        _transactionalDispatcher = transactionalDispatcher;
    }

    public async Task<Unit> Handle(UnblockUserCommand request, CancellationToken cancellationToken)
    {
        await _userHelper.CheckUserStatusAsync();

        ValidateUserForUnblocking(request.BlockedUserId);

        try
        {
            await _repository.BeginTransactionAsync();

            if (!await _userBlockRepository.DeleteAsync(_userAccessor.UserId, request.BlockedUserId))
            {
                await _repository.RollBackTransactionAsync();

                return Unit.Value;
            }

            await _transactionalDispatcher.EnqueueForPublishingAsync(new UserUnblockedMessage
            {
                InitiatorId = _userAccessor.UserId,
                BlockedUserId = request.BlockedUserId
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
    
    private void ValidateUserForUnblocking(Guid blockedUserId)
    {
        if (_userAccessor.UserId == blockedUserId)
        {
            throw new BadRequestException(UserResources.DataIsInvalid);
        }
    }
}