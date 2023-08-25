using MediatR;
using SharedKernel.Messages.User;
using SharedKernel.Services.UserAccessor;
using UsersService.Core.Exceptions.Web;
using UsersService.Core.Helpers.UserHelper;
using UsersService.Core.MessageBus.MessageDispatching;
using UsersService.Core.Repositories;
using UsersService.Core.RequestHandlers.Users.v1.Common.Dtos;
using UsersService.Core.Resources.Users;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.UpdateUser;

public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, UserDto>
{
    private readonly IUserRepository _userRepository;

    private readonly IUserAccessor _userAccessor;

    private readonly IUserHelper _userHelper;

    private readonly IMessagePublisher _messagePublisher;

    public UpdateUserCommandHandler(IUserRepository userRepository,
        IUserAccessor userAccessor, IUserHelper userHelper, IMessagePublisher messagePublisher)
    {
        _userRepository = userRepository;
        _userAccessor = userAccessor;
        _userHelper = userHelper;
        _messagePublisher = messagePublisher;
    }

    public async Task<UserDto> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        await _userHelper.CheckUserStatusAsync();

        var response = await _userRepository.UpdateAsync(_userAccessor.UserId, request);

        if (response is null)
        {
            throw new BadRequestException(UserResources.UserWasNotFound);
        }

        await _messagePublisher.PublishAsync(new UserNameChangedMessage
        {
            UserId = _userAccessor.UserId,
            NewName = request.Name
        });

        return response;
    }
}