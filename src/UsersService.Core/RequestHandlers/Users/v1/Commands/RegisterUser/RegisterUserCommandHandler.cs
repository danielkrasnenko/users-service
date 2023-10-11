using MediatR;
using SharedKernel.Enums;
using SharedKernel.Exceptions.Base;
using SharedKernel.Exceptions.Web;
using SharedKernel.Messages.Account;
using SharedKernel.Messages.User;
using SharedKernel.Services.AppClock;
using SharedKernel.Types;
using SharedKernel.Utils.Extensions;
using UsersService.Core.Helpers.CodeConfirmationHelper;
using UsersService.Core.MessageBus.MessageDispatching;
using UsersService.Core.Repositories;
using UsersService.Core.RequestHandlers.Users.v1.Commands.CreateAuthTokens;
using UsersService.Core.RequestHandlers.Users.v1.Common.Dtos;
using UsersService.Core.RequestHandlers.Users.v1.Common.Responses;
using UsersService.Core.Resources.Users;
using UsersService.Core.Utils.ExternalAuthServicesManager;
using UsersService.Domain.Enums;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.RegisterUser;

public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, AuthenticationDataResponse>
{
    private readonly IRepository _repository;

    private readonly IUserRepository _userRepository;
    
    private readonly IPhoneNumberConfirmationRepository _phoneNumberConfirmationRepository;

    private readonly ICodeConfirmationHelper _codeConfirmationHelper;

    private readonly IMediator _mediator;

    private readonly IExternalAuthServicesManager _externalAuthServicesManager;

    private readonly IAppClock _appClock;

    private readonly IMessageRequester _messageRequester;

    private readonly IMessagePublisher _messagePublisher;

    private string? _error;

    public RegisterUserCommandHandler(
        IRepository repository,
        IUserRepository userRepository,
        IPhoneNumberConfirmationRepository phoneNumberConfirmationRepository,
        ICodeConfirmationHelper codeConfirmationHelper,
        IMediator mediator,
        IExternalAuthServicesManager externalAuthServicesManager,
        IAppClock appClock,
        IMessageRequester messageRequester,
        IMessagePublisher messagePublisher)
    {
        _repository = repository;
        _userRepository = userRepository;
        _phoneNumberConfirmationRepository = phoneNumberConfirmationRepository;
        _codeConfirmationHelper = codeConfirmationHelper;
        _mediator = mediator;
        _externalAuthServicesManager = externalAuthServicesManager;
        _appClock = appClock;
        _messageRequester = messageRequester;
        _messagePublisher = messagePublisher;
    }

    public async Task<AuthenticationDataResponse> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        var confirmation = await _phoneNumberConfirmationRepository.GetAsync(request.PhoneNumber);

        if (!_codeConfirmationHelper.ValidateCodeConfirmation(confirmation, request.PhoneNumberConfirmationCode, out var errorMessage))
        {
            throw new BadRequestException(errorMessage);
        }

        await CheckPhoneNumberIsNotTakenAsync(request.PhoneNumber);

        await CheckEmailIsNotTakenAsync(request.Email);

        await PrepareCommandAsync(request);

        var now = _appClock.CurrentTimestamp;
        request.RegisteredAt = now;
        request.LastLoggedInAt = now;
        Guid? userId;
        var emailConfirmed = false;

        await _repository.BeginTransactionAsync();

        if (request.ExternalAuthService is not null && request.AuthorizationCode is not null)
        {
            (userId, emailConfirmed) = await CreateUserWithSocialLoginAsync(request, request.ExternalAuthService.Value, request.AuthorizationCode, confirmation!);
        }
        else if (request.Password is not null)
        {
            userId = await CreateUserAsync(request, request.Password, confirmation!);
        }
        else
        {
            throw new BadRequestException(UserResources.CouldNotRegister);
        }

        if (!userId.HasValue)
        {
            await _repository.RollBackTransactionAsync();
            throw new BadRequestException(UserResources.CouldNotRegister);
        }

        try
        {
            // Create Account in AccountsService and initiate Customer creation in ProfilesService
            var response = await _messageRequester.RequestAsync<CreateAccountMessage, AccountCreatedMessage>(new CreateAccountMessage
            {
                UserId = userId.Value,
                UserName = request.Name,
                UserPhoneNumber = request.PhoneNumber,
                UserEmail = request.Email,
                UserEmailConfirmed = emailConfirmed,
                UserInviterId = request.InviterId,
                UserStatus = AppUserStatus.Active
            });

            // Notify others about creates User, Account and Customer
            await _messagePublisher.PersistForPublishingAsync(new UserRegisteredMessage
            {
                UserId = userId.Value,
                PhoneNumber = request.PhoneNumber,
                Email = request.Email,
                EmailConfirmed = emailConfirmed,
                InviterId = request.InviterId,
                Status = AppUserStatus.Active,
                Language = request.Language,
                SubscriptionPlanType = response.SubscriptionPlanType,
                Customer = response.UserCustomer
            });

            await _repository.CommitTransactionAsync();
        }
        catch (Exception)
        {
            await _repository.RollBackTransactionAsync();

            throw new InvalidApplicationStateException(UserResources.CouldNotRegister);
        }

        return await _mediator.Send(new CreateAuthTokensCommand
        {
            UserId = userId.Value,
            DeviceId = request.DeviceId,
            DeviceName = request.DeviceName,
            LocationName = request.LocationName,
            IpAddress = request.IpAddress,
            ExternalAuthServiceError = _error
        }, cancellationToken);
    }

    private async Task CheckPhoneNumberIsNotTakenAsync(string phoneNumber)
    {
        if (await _userRepository.CheckIfPhoneNumberIsTaken(phoneNumber))
        {
            throw new BadRequestException(UserResources.PhoneNumberIsTaken);
        }
    }

    private async Task CheckEmailIsNotTakenAsync(string email)
    {
        if (await _userRepository.CheckIfEmailIsTakenAsync(email))
        {
            throw new BadRequestException(UserResources.EmailIsTaken);
        }
    }

    private async Task PrepareCommandAsync(RegisterUserCommand command)
    {
        if (command.InviterId.HasValue && (command.InviterId.Value == Guid.Empty ||
            !await _userRepository.ExistsAsync(command.InviterId.Value)))
        {
            command.InviterId = null;
        }
    }

    private Task<Guid?> CreateUserAsync(RegisterUserCommand command, string password, PhoneNumberConfirmationDto phoneNumberConfirmation)
    {
        return _userRepository.CreateAsync(command, phoneNumberConfirmation, new []{ AppUserRoleName.User }, password);
    }

    private async Task<(Guid? UserId, bool EmailConfirmed)> CreateUserWithSocialLoginAsync(RegisterUserCommand command, ExternalAuthService externalAuthService,
        string authCode, PhoneNumberConfirmationDto phoneNumberConfirmation)
    {
        var userInfo = await TryGetUserInfoAsync(externalAuthService, authCode);
        Guid? userId;
        var emailConfirmed = false;

        if (userInfo is null)
        {
            _error = string.Format(UserResources.CouldNotAddExternalAuthService, externalAuthService.GetEnumDescription());
            userId = await _userRepository.CreateAsync(command, phoneNumberConfirmation, new []{ AppUserRoleName.User });

            return (userId, emailConfirmed);
        }

        if (userInfo.Email is not null)
        {
            command.Email = userInfo.Email;
            emailConfirmed = true;
        }

        userId = await _userRepository.CreateAsync(command, phoneNumberConfirmation, new []{ AppUserRoleName.User },null, emailConfirmed);

        if (userId.HasValue && await CheckExternalLoginIsNotUsedAsync(externalAuthService, userInfo.Id))
        {
            await _externalAuthServicesManager.LinkAsync(userId.Value, externalAuthService, userInfo);
        }

        return (userId, emailConfirmed);
    }

    private async Task<IExternalAuthServiceUserInfo?> TryGetUserInfoAsync(ExternalAuthService externalAuthService, string authCode)
    {
        try
        {
            return await _externalAuthServicesManager.GetUserInfoAsync(externalAuthService, authCode);
        }
        catch (Exception)
        {
            return null;
        }
    }

    private async Task<bool> CheckExternalLoginIsNotUsedAsync(ExternalAuthService externalAuthService, string providerKey)
    {
        var userId = await _userRepository.GetUserIdByLoginAsync(externalAuthService, providerKey);

        if (!userId.HasValue)
        {
            return true;
        }

        _error = UserResources.ExternalAuthServiceLoginIsAlreadyUsed;
        return false;

    }
}