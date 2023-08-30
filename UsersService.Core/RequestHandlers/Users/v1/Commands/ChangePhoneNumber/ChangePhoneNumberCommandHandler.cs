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

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.ChangePhoneNumber;

public class ChangePhoneNumberCommandHandler : IRequestHandler<ChangePhoneNumberCommand>
{
    private readonly IRepository _repository;

    private readonly IUserRepository _userRepository;

    private readonly IPhoneNumberConfirmationRepository _phoneNumberConfirmationRepository;

    private readonly IUserAccessor _userAccessor;

    private readonly IUserHelper _userHelper;

    private readonly ICodeConfirmationHelper _codeConfirmationHelper;

    private readonly ITransactionalDispatcher _transactionalDispatcher;

    public ChangePhoneNumberCommandHandler(
        IRepository repository,
        IUserRepository userRepository,
        IPhoneNumberConfirmationRepository phoneNumberConfirmationRepository,
        IUserAccessor userAccessor, IUserHelper userHelper,
        ICodeConfirmationHelper codeConfirmationHelper,
        ITransactionalDispatcher transactionalDispatcher)
    {
        _repository = repository;
        _userRepository = userRepository;
        _phoneNumberConfirmationRepository = phoneNumberConfirmationRepository;
        _userAccessor = userAccessor;
        _userHelper = userHelper;
        _codeConfirmationHelper = codeConfirmationHelper;
        _transactionalDispatcher = transactionalDispatcher;
    }

    public async Task<Unit> Handle(ChangePhoneNumberCommand request, CancellationToken cancellationToken)
    {
        await _userHelper.CheckUserStatusAsync();

        var confirmation = await _phoneNumberConfirmationRepository.GetAsync(request.NewPhoneNumber);

        if (!_codeConfirmationHelper.ValidateCodeConfirmation(confirmation, request.ConfirmationCode, out var errorMessage))
        {
            throw new BadRequestException(errorMessage);
        }

        await CheckPhoneNumberIsNotTakenAsync(request.NewPhoneNumber);

        try
        {
            await _repository.BeginTransactionAsync();

            await _userRepository.ChangePhoneNumberAndUsernameAsync(_userAccessor.UserId, confirmation!);

            await _transactionalDispatcher.EnqueueForPublishingAsync(new UserPhoneNumberChangedMessage
            {
                UserId = _userAccessor.UserId,
                NewPhoneNumber = request.NewPhoneNumber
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

    private async Task CheckPhoneNumberIsNotTakenAsync(string phoneNumber)
    {
        if (await _userRepository.CheckIfPhoneNumberIsTaken(phoneNumber))
        {
            throw new BadRequestException(UserResources.PhoneNumberIsTaken);
        }
    }
}