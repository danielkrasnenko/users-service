using MediatR;
using SharedKernel.Exceptions.Base;
using SharedKernel.Messages.User;
using SharedKernel.Services.UserAccessor;
using UsersService.Core.Exceptions.Web;
using UsersService.Core.MessageBus.MessageDispatching;
using UsersService.Core.Repositories;
using UsersService.Core.Resources.Users;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.UpdateUser;

public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand>
{
    private readonly IRepository _repository;

    private readonly IUserRepository _userRepository;

    private readonly IUserAccessor _userAccessor;

    private readonly ITransactionalDispatcher _transactionalDispatcher;

    public UpdateUserCommandHandler(
        IRepository repository,
        IUserRepository userRepository,
        IUserAccessor userAccessor,
        ITransactionalDispatcher transactionalDispatcher)
    {
        _repository = repository;
        _userRepository = userRepository;
        _userAccessor = userAccessor;
        _transactionalDispatcher = transactionalDispatcher;
    }

    public async Task<Unit> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        try
        {
            await _repository.BeginTransactionAsync();

            if (!await _userRepository.UpdateIfActiveAsync(_userAccessor.UserId, request))
            {
                throw new BadRequestException(UserResources.DataIsInvalid);
            }

            await _transactionalDispatcher.EnqueueForPublishingAsync(new UserDataChangedMessage
            {
                UserId = _userAccessor.UserId,
                NewName = request.Name,
                NewLanguage = request.Language
            });

            await _repository.CommitTransactionAsync();

            await _transactionalDispatcher.ReleaseAsync();
        }
        catch (BadRequestException)
        {
            await _repository.RollBackTransactionAsync();

            throw;
        }
        catch (Exception)
        {
            await _repository.RollBackTransactionAsync();

            throw new InvalidAppStateException();
        }

        return Unit.Value;
    }
}