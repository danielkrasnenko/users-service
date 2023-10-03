using MediatR;
using SharedKernel.Messages.User;
using SharedKernel.Services.AppClock;
using SharedKernel.Services.UserAccessor;
using UsersService.Core.Exceptions.Web;
using UsersService.Core.Helpers.UserHelper;
using UsersService.Core.MessageBus.MessageDispatching;
using UsersService.Core.Repositories;
using UsersService.Core.Resources.Users;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.BlockUser;

public class BlockUserCommandHandler : IRequestHandler<BlockUserCommand>
{
    private readonly IRepository _repository;

    private readonly IUserBlockRepository _userBlockRepository;

    private readonly IUserAccessor _userAccessor;
    
    private readonly IUserHelper _userHelper;

    private readonly IAppClock _appClock;

    private readonly IMessagePublisher _messagePublisher;

    public BlockUserCommandHandler(
        IRepository repository,
        IUserBlockRepository userBlockRepository,
        IUserAccessor userAccessor,
        IUserHelper userHelper,
        IAppClock appClock,
        IMessagePublisher messagePublisher)
    {
        _repository = repository;
        _userBlockRepository = userBlockRepository;
        _userAccessor = userAccessor;
        _userHelper = userHelper;
        _appClock = appClock;
        _messagePublisher = messagePublisher;
    }

    public async Task<Unit> Handle(BlockUserCommand request, CancellationToken cancellationToken)
    {
        await _userHelper.CheckUserStatusAsync();
 
        ValidateUserForBlocking(request.UserForBlockingId);

        if (!await _userBlockRepository.ExistsAsync(_userAccessor.UserId, request.UserForBlockingId))
        {
            await _repository.BeginTransactionAsync();

            await _userBlockRepository.CreateAsync(_userAccessor.UserId, request.UserForBlockingId,
                _appClock.CurrentTimestamp);

            await _messagePublisher.PersistForPublishingAsync(new UserBlockedMessage
            {
                InitiatorId = _userAccessor.UserId,
                BlockedUserId = request.UserForBlockingId
            });

            await _repository.CommitTransactionAsync();
        }

        return Unit.Value;
    }

    private void ValidateUserForBlocking(Guid userForBlockingId)
    {
        if (_userAccessor.UserId == userForBlockingId)
        {
            throw new BadRequestException(UserResources.DataIsInvalid);
        }
    }
}