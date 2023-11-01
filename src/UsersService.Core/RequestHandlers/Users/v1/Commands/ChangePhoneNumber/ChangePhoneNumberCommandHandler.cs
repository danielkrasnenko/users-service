using MediatR;
using SharedKernel.Exceptions.Web;
using SharedKernel.Messages.User;
using SharedKernel.Services.UserAccessor;
using UsersService.Core.Helpers.CodeConfirmationHelper;
using UsersService.Core.Helpers.UserHelper;
using UsersService.Core.MessageBus.MessageDispatching;
using UsersService.Core.Repositories;
using UsersService.Core.RequestHandlers.Users.v1.Common.Dtos;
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

    private readonly IMessagePublisher _messagePublisher;

    public ChangePhoneNumberCommandHandler(
        IRepository repository,
        IUserRepository userRepository,
        IPhoneNumberConfirmationRepository phoneNumberConfirmationRepository,
        IUserAccessor userAccessor, IUserHelper userHelper,
        ICodeConfirmationHelper codeConfirmationHelper,
        IMessagePublisher messagePublisher)
    {
        _repository = repository;
        _userRepository = userRepository;
        _phoneNumberConfirmationRepository = phoneNumberConfirmationRepository;
        _userAccessor = userAccessor;
        _userHelper = userHelper;
        _codeConfirmationHelper = codeConfirmationHelper;
        _messagePublisher = messagePublisher;
    }

    public async Task<Unit> Handle(ChangePhoneNumberCommand request, CancellationToken cancellationToken)
    {
        await _userHelper.CheckCurrentUserStatusAsync();

        var confirmation = await GetAndValidateConfirmationAsync(request);

        await CheckPhoneNumberIsNotTakenAsync(request.NewPhoneNumber);

        await _repository.BeginTransactionAsync();

        await _userRepository.ChangePhoneNumberAndUsernameAsync(_userAccessor.UserId, confirmation,
            confirmation.PhoneNumber);

        await _messagePublisher.PersistForPublishingAsync(new UserPhoneNumberChangedMessage
        {
            UserId = _userAccessor.UserId,
            NewPhoneNumber = request.NewPhoneNumber
        });

        await _repository.CommitTransactionAsync();

        return Unit.Value;
    }

    private async Task CheckPhoneNumberIsNotTakenAsync(string phoneNumber)
    {
        if (await _userRepository.CheckIfPhoneNumberIsTaken(phoneNumber))
        {
            throw new BadRequestException(UserResources.PhoneNumberIsTaken);
        }
    }

    private async Task<PhoneNumberConfirmationDto> GetAndValidateConfirmationAsync(ChangePhoneNumberCommand command)
    {
        var confirmation = await _phoneNumberConfirmationRepository.GetAsync(command.NewPhoneNumber);

        if (!_codeConfirmationHelper.ValidateCodeConfirmation(confirmation, command.ConfirmationCode, out var errorMessage))
        {
            throw new BadRequestException(errorMessage);
        }

        return confirmation!;
    }
}