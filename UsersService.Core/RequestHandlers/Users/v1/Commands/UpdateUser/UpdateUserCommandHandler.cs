using MediatR;
using SharedKernel.Messages.User;
using SharedKernel.Services.UserAccessor;
using UsersService.Core.Exceptions.Web;
using UsersService.Core.MessageBus.MessageDispatching;
using UsersService.Core.Repositories;
using UsersService.Core.Resources.Users;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.UpdateUser;

public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand>
{
    private readonly IUserRepository _userRepository;

    private readonly IUserAccessor _userAccessor;

    private readonly IMessagePublisher _messagePublisher;

    public UpdateUserCommandHandler(IUserRepository userRepository,
        IUserAccessor userAccessor, IMessagePublisher messagePublisher)
    {
        _userRepository = userRepository;
        _userAccessor = userAccessor;
        _messagePublisher = messagePublisher;
    }

    public async Task<Unit> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        if (!await _userRepository.UpdateIfActiveAsync(_userAccessor.UserId, request))
        {
            throw new BadRequestException(UserResources.DataIsInvalid);
        }

        await _messagePublisher.PublishAsync(new UserDataChangedMessage
        {
            UserId = _userAccessor.UserId,
            NewName = request.Name,
            NewLanguage = request.Language
        });

        return Unit.Value;
    }
}