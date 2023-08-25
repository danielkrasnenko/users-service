using MediatR;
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
    private readonly IUserBlockRepository _userBlockRepository;

    private readonly IUserAccessor _userAccessor;

    private readonly IUserHelper _userHelper;

    private readonly IMessagePublisher _messagePublisher;

    public UnblockUserCommandHandler(IUserBlockRepository userBlockRepository,
        IUserAccessor userAccessor, IUserHelper userHelper, IMessagePublisher messagePublisher)
    {
        _userBlockRepository = userBlockRepository;
        _userAccessor = userAccessor;
        _userHelper = userHelper;
        _messagePublisher = messagePublisher;
    }

    public async Task<Unit> Handle(UnblockUserCommand request, CancellationToken cancellationToken)
    {
        await _userHelper.CheckUserStatusAsync();

        ValidateUserForUnblocking(request.BlockedUserId);

        if (await _userBlockRepository.DeleteAsync(_userAccessor.UserId, request.BlockedUserId))
        {
            await _messagePublisher.PublishAsync(new UserUnblockedMessage
            {
                InitiatorId = _userAccessor.UserId,
                BlockedUserId = request.BlockedUserId
            });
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