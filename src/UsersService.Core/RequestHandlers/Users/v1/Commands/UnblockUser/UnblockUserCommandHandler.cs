using MediatR;
using SharedKernel.Exceptions.Web;
using SharedKernel.Messages.User;
using SharedKernel.Services.UserAccessor;
using UsersService.Core.Helpers.UserHelper;
using UsersService.Core.MessageBus.MessageDispatching;
using UsersService.Core.Repositories;
using UsersService.Core.Resources.Exceptions;
using UsersService.Core.Resources.Users;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.UnblockUser;

public class UnblockUserCommandHandler : IRequestHandler<UnblockUserCommand>
{
    private readonly IRepository _repository;

    private readonly IUserBlockRepository _userBlockRepository;

    private readonly IUserAccessor _userAccessor;

    private readonly IUserHelper _userHelper;

    private readonly IMessagePublisher _messagePublisher;

    public UnblockUserCommandHandler(
        IRepository repository,
        IUserBlockRepository userBlockRepository,
        IUserAccessor userAccessor,
        IUserHelper userHelper,
        IMessagePublisher messagePublisher)
    {
        _repository = repository;
        _userBlockRepository = userBlockRepository;
        _userAccessor = userAccessor;
        _userHelper = userHelper;
        _messagePublisher = messagePublisher;
    }

    public async Task<Unit> Handle(UnblockUserCommand request, CancellationToken cancellationToken)
    {
        await _userHelper.CheckCurrentUserStatusAsync();

        ValidateUserForUnblocking(request.BlockedUserId);

        await _repository.BeginTransactionAsync();

        if (!await _userBlockRepository.DeleteAsync(_userAccessor.UserId, request.BlockedUserId))
        {
            await _repository.RollBackTransactionAsync();

            return Unit.Value;
        }

        await _messagePublisher.PersistForPublishingAsync(new UserUnblockedMessage
        {
            InitiatorId = _userAccessor.UserId,
            BlockedUserId = request.BlockedUserId
        });

        await _repository.CommitTransactionAsync();

        return Unit.Value;
    }
    
    private void ValidateUserForUnblocking(Guid blockedUserId)
    {
        if (_userAccessor.UserId == blockedUserId)
        {
            throw new BadRequestException(UserResources.UserCannotUnblockThemsleves);
        }
    }
}