using MediatR;
using SharedKernel.Exceptions.Web;
using SharedKernel.Messages.User;
using SharedKernel.Services.UserAccessor;
using UsersService.Core.MessageBus.MessageDispatching;
using UsersService.Core.Repositories;
using UsersService.Core.Resources.Exceptions;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.UpdateUser;

public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand>
{
    private readonly IRepository _repository;

    private readonly IUserRepository _userRepository;

    private readonly IUserAccessor _userAccessor;

    private readonly IMessagePublisher _messagePublisher;

    public UpdateUserCommandHandler(
        IRepository repository,
        IUserRepository userRepository,
        IUserAccessor userAccessor,
        IMessagePublisher messagePublisher)
    {
        _repository = repository;
        _userRepository = userRepository;
        _userAccessor = userAccessor;
        _messagePublisher = messagePublisher;
    }

    public async Task<Unit> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        await _repository.BeginTransactionAsync();

        if (!await _userRepository.UpdateIfActiveAsync(_userAccessor.UserId, request))
        {
            await _repository.RollBackTransactionAsync();

            throw new ForbiddenException(ExceptionResources.ForbiddenExceptionMessage);
        }

        await _messagePublisher.PersistForPublishingAsync(new UserDataChangedMessage
        {
            UserId = _userAccessor.UserId,
            NewName = request.Name,
            NewAppLanguage = request.AppLanguage
        });

        await _repository.CommitTransactionAsync();

        return Unit.Value;
    }
}